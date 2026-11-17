// PS1 0x800301CC  FUN_800301cc
// Traduzido de: referencia/GAME/800301CC_FUN_800301cc.c
// Cria um projetil 0x23C (ou 0x23E quando a arma do personagem param_1 e 0x1F9) na posicao devolvida
// por FUN_8001b9f4(param_1,3). O byte 0x800B4396 (=0x800B4394 + param_1*0xF4 + 2) escolhe a arma em
// g_weapons (passo 9 words). +0x10 recebe (0x800B4350[param_1]) << 5, +0x18 0x100/0x80, +0x1C param_1
// e +0x1A 0xFFFF (ou o low de 0x80094010 quando 0x80094118 == 1).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800301CC)]
    public static uint FUN_800301cc(int param_1)
    {
        using var quadro = new Quadro(32);
        uint p28 = quadro.Endereco + 0x10;

        sbyte cVar1 = S8(0x800B4394u + unchecked((uint)param_1 * 0xF4u) + 2u);
        uint piVar3 = FUN_800165ec();
        if (piVar3 != 0)
        {
            FUN_80056670(0x15, 0xFF, 0x1800);
            FUN_8001b9f4(param_1, 3, p28);
            int iVar4 = 0x23C;
            if (S32(Enderecos.g_weapons + unchecked((uint)((int)cVar1 * 9 * 4))) == 0x1F9)
            {
                iVar4 = 0x23E;
            }
            W32(piVar3, (uint)iVar4);
            W32(piVar3 + 4, (uint)S32(p28));
            W32(piVar3 + 8, (uint)S32(p28 + 4));
            W32(piVar3 + 0xC, (uint)S32(p28 + 8));
            W16(piVar3 + 0x12, 0);
            W16(piVar3 + 0x14, 0);
            W16(piVar3 + 0x10, unchecked((ushort)(S16(0x800B4350u + unchecked((uint)param_1 * 0x7Au * 2u)) << 5)));
            ushort uVar2 = 0x100;
            if (iVar4 == 0x23E)
            {
                uVar2 = 0x80;
            }
            // C: *(undefined2 *)(piVar3 + 6) = uVar2; (word 6 => +0x18)
            W16(piVar3 + 0x18, uVar2);
            W16(piVar3 + 0x1A, 0);
            W16(piVar3 + 0x20, 0);
            // C: *(short *)(piVar3 + 7) = (short)param_1; (word 7 => +0x1C)
            W16(piVar3 + 0x1C, (ushort)param_1);
            uVar2 = 0xFFFF;
            if (S32(0x80094118u) == 1)
            {
                uVar2 = unchecked((ushort)S32(0x80094010u));
            }
            W16(piVar3 + 0x1A, uVar2);
        }
        return 0;
    }
}
