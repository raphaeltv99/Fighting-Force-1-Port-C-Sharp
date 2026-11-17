// PS1 0x8002DBA0  FUN_8002dba0
// Traduzido de: referencia/GAME/8002DBA0_FUN_8002dba0.c
// Atualiza a animacao (FUN_8002da3c), o som do id 0x1E (volume 0x20 caindo 0x10 por quadro ate 0x1000)
// e, no passo 2 do contador 0x1C, configura a matriz de rotacao e solta 0x18 pares de particulas 0x367
// convertidas por FUN_800614f4 (resultado em local_30[0] e local_28, deslocamentos +0x10/+0x18 do quadro).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002DBA0)]
    public static void FUN_8002dba0(int param_1)
    {
        using var quadro = new Quadro(48);
        uint pv = quadro.Endereco + 0x10;   // local_30[0]; local_28 = +0x18

        FUN_8002da3c(param_1);
        if (S16((uint)(param_1 + 0x1C)) == 0)
        {
            W16((uint)(param_1 + 0x20), 0x1800);
        }
        if (0 < S16((uint)(param_1 + 0x1E)))
        {
            FUN_80056840(unchecked((uint)((int)S16((uint)(param_1 + 0x1E)) + -1)), (int)S16((uint)(param_1 + 0x20)));
            short sVar1 = unchecked((short)(S16((uint)(param_1 + 0x20)) - 0x10));
            W16((uint)(param_1 + 0x20), sVar1);
            if (sVar1 < 0x1000)
            {
                FUN_800567f8(unchecked((uint)((int)S16((uint)(param_1 + 0x1E)) + -1)));
                W16((uint)(param_1 + 0x1E), 0);
            }
        }
        if (S16((uint)(param_1 + 0x1C)) == 2)
        {
            int i = 0;
            FUN_80010040();
            FUN_80011d20();
            FUN_800101cc(0x8000);
            FUN_8001033c((int)S16((uint)(param_1 + 0x10)));
            int iVar7 = S32((uint)(param_1 + 4));
            int iVar6 = S32((uint)(param_1 + 0xC));
            W32(0x800941A8u, 8u);
            do
            {
                i = i + 1;
                uint uVar2 = (uint)rand();
                int iVar4 = (int)(uVar2 & 0x1FFu) - 0x100;
                uVar2 = (uint)rand();
                FUN_800614f4(unchecked((uint)((-0x90 - (int)(uVar2 & 0x1Fu)) * 0x10000)), 0,
                             unchecked((uint)((iVar4 + (iVar4 >> 2)) * 0x10000)), pv);
                uVar2 = (uint)rand();
                uint uVar3 = (uint)rand();
                FUN_80031b20(0x367, unchecked(iVar7 + S32(pv)),
                             unchecked((int)(uVar2 & 0x1Fu) * -0x10000),
                             unchecked(iVar6 + S32(pv + 8)), (short)(uVar3 & 3u), 0, 0);
                uVar2 = (uint)rand();
                uVar3 = (uint)rand();
                FUN_800614f4(unchecked((uint)(((uVar3 & 0x1Fu) + 0x90u) * 0x10000u)), 0,
                             unchecked((uint)(((uVar2 & 0x1FFu) - 0x100u) * 0x10000u)), pv);
                uVar2 = (uint)rand();
                uVar3 = (uint)rand();
                FUN_80031b20(0x367, unchecked(iVar7 + S32(pv)),
                             unchecked((int)(uVar2 & 0x1Fu) * -0x10000),
                             unchecked(iVar6 + S32(pv + 8)), (short)(uVar3 & 3u), 0, 0);
            } while (i < 0x18);
            FUN_80010028();
        }
        if (S16((uint)(param_1 + 0x1C)) < 4)
        {
            W16((uint)(param_1 + 0x1C), unchecked((short)(S16((uint)(param_1 + 0x1C)) + 1)));
        }
    }
}
