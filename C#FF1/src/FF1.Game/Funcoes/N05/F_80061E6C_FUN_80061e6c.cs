// PS1 0x80061E6C  FUN_80061e6c
// Traduzido de: referencia/GAME/80061E6C_FUN_80061e6c.c
// Desenha o numero/contador do jogador param_1 (sprintf de 0x800924EC em 0x80093A5C) e, se o
// pad apertar 0x4000, decrementa 0x80093D50, posiciona o jogador no outro (0x17C), limpa flags,
// zera 0x80094030[param_1], poe 50000 em 0x800941B0[param_1], atualiza o placar e copia x/z
// do outro jogador. Retorna 0.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80061E6C)]
    public static uint FUN_80061e6c(int param_1)
    {
        using var quadro = new Quadro(0x28); // C: undefined1 auStack_40[40]
        uint buf = quadro.Endereco;

        // C: (&DAT_800b438f)[param_1 * 0xf4] (byte +0x77); (&DAT_800b435a)[(1 - param_1) * 0x7a]
        // (short em +0x42; 0x7a shorts = 0xf4 bytes de passo)
        if (S32(0x800940B0u) != 1
            && U8(0x800B438Fu + unchecked((uint)(param_1 * 0xF4))) != 0
            && S16(0x800B435Au + unchecked((uint)((1 - param_1) * 0xF4))) > 0
            && 0 < S32(0x80093D50u))
        {
            uint uVar5 = U32(0x800B4408u + unchecked((uint)(param_1 * 0xF4))); // +0xF0 do slot
            int iVar1;
            uint puVar4;
            if (param_1 == 0)
            {
                iVar1 = FUN_80061b7c(uVar5, 0x10, 0x10);
                puVar4 = 0x80094738u;
            }
            else
            {
                int iVar2 = FUN_8005efb8(uVar5);
                FUN_80061b7c(uVar5, -iVar2 + 0x13A, 0x10);
                iVar1 = FUN_8005efb8(0x80094740u);
                puVar4 = 0x80094740u;
                iVar1 = (-iVar2 + 0x130) - iVar1;
            }
            FUN_80061d0c(puVar4, iVar1, 0x10);
            sprintf(buf, 0x80093A5Cu, U32(0x800924ECu));
            iVar1 = 0x10;
            if (param_1 != 0)
            {
                iVar1 = FUN_8005efb8(buf);
                iVar1 = 0x13A - iVar1;
            }
            if ((U32(0x80093DD0u) & 8u) != 0)
            {
                FUN_80061b7c(buf, iVar1, 0x1A);
            }
            uint uVar3 = unchecked((uint)FUN_8005f5ac(S32(Enderecos.pad_ids + unchecked((uint)param_1) * 4u)));
            if ((uVar3 & 0x4000) != 0)
            {
                W32(0x80093D50u, S32(0x80093D50u) - 1);
                W16(0x800B435Au + unchecked((uint)(param_1 * 0xF4)), 0x17Cu);
                W8(0x800B438Fu + unchecked((uint)(param_1 * 0xF4)), 0);
                W32(0x80094030u + unchecked((uint)param_1) * 4u, 0u);
                W32(0x800941B0u + unchecked((uint)param_1) * 4u, 50000u);
                refresh_score(unchecked((uint)param_1));
                FUN_800149ec();
                // C: (&DAT_800b4340)[param_1 * 0x3d] (palavras, +0x28 do slot)
                W32(0x800B4340u + unchecked((uint)(param_1 * 0xF4)),
                    U32(0x800B4340u + unchecked((uint)((1 - param_1) * 0xF4))));
                W32(0x800B4348u + unchecked((uint)(param_1 * 0xF4)),
                    U32(0x800B4348u + unchecked((uint)((1 - param_1) * 0xF4))));
                W32(0x80093D54u, 0u);
                FUN_8001b2c4(param_1);
            }
        }
        return 0;
    }
}
