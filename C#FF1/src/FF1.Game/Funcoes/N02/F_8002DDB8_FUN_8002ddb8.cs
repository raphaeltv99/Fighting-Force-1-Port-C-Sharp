// PS1 0x8002DDB8  FUN_8002ddb8
// Traduzido de: referencia/GAME/8002DDB8_FUN_8002ddb8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002DDB8)]
    public static void FUN_8002ddb8(uint param_1)   // param_1: int*
    {
        // conferir-ignora: 1 3 4 2 (param_1[k] em int* = +0x4/+0xC/+0x10; 2 = tamanho de local_18[2])
        using var quadro = new Quadro(40);   // local_18 em sp+0x10 (a3 = sp+16), local_10 em sp+0x18
        int iVar1;
        uint uVar2;

        iVar1 = U16((uint)(param_1 + 0x16)) + 0x100;
        W16((uint)(param_1 + 0x16), (short)iVar1);
        iVar1 = (int)((uint)U16((uint)(param_1 + 0x12)) - (uint)iVar1);
        W16((uint)(param_1 + 0x12), (short)iVar1);
        if (iVar1 * 0x10000 < 0)
        {
            W16((uint)(param_1 + 0x12), 0);
            iVar1 = -(((int)((uint)U16((uint)(param_1 + 0x16)) << 0x10)) >> 0x11);
            W16((uint)(param_1 + 0x16), (short)iVar1);
            if ((((uint)iVar1 + 0xFFu) & 0xFFFFu) < 0x1FFu)
            {
                if (S32(param_1) == 0x2D4)
                {
                    iVar1 = 0x212;
                }
                else
                {
                    iVar1 = 0x210;
                    if (S32(param_1) == 0x45)
                    {
                        iVar1 = 0x211;
                    }
                }
                W32(param_1, (uint)iVar1);
                W16((uint)(param_1 + 0x16), S8(0x8009439C + U32(param_1)));
                FUN_80010040();
                FUN_80011d20();
                FUN_800101cc(0x8000);
                FUN_8001033c((int)S16((uint)(param_1 + 0x10)));
                if (S32(param_1) == 0x211)
                {
                    uVar2 = 0xFFC40000u;
                }
                else
                {
                    uVar2 = 0xFFD00000u;
                    if (S32(param_1) == 0x212)
                    {
                        uVar2 = 0xFFC80000u;
                    }
                }
                FUN_800614f4(0u, 0u, uVar2, quadro.Endereco + 0x10);
                W32((uint)(param_1 + 4), S32((uint)(param_1 + 4)) + S32(quadro.Endereco + 0x10));
                W32((uint)(param_1 + 0xC), S32((uint)(param_1 + 0xC)) + S32(quadro.Endereco + 0x18));
                FUN_80010028();
            }
        }
        return;
    }
}
