// PS1 0x8002BC1C  FUN_8002bc1c
// Traduzido de: referencia/GAME/8002BC1C_FUN_8002bc1c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002BC1C)]
    public static void FUN_8002bc1c(uint param_1)   // param_1: uint*
    {
        ushort uVar1;
        uint uVar2;
        int iVar3;
        uint puVar4;   // uint*
        int iVar5;

        // O a1=0 do chamador é sobrescrito por lh a1,0x18(s1) em 0x8002B318.
        FUN_8002b2e4(param_1);
        bool expirou = false;
        if (0 < S16(param_1 + 0x16))
        {
            uVar2 = (uint)(S16(param_1 + 0x16) - 1);
            W16(param_1 + 0x16, (short)uVar2);
            expirou = (uVar2 & 0xFFFFu) == 0;
        }
        if (expirou)
        {
            FUN_80056670(0x13, 0xFF, 0x1800);
            FUN_80031c50(0x37Cu, U32(param_1 + 1 * 4), U32(param_1 + 2 * 4), U32(param_1 + 3 * 4));
            FUN_80031c50(0x25Bu, U32(param_1 + 1 * 4), 0u, U32(param_1 + 3 * 4));
            W32(0x800941A8, 0x10u);
            W32(0x80094190, 4u);
            FUN_8002ba88((int)param_1, 0x400);
            iVar5 = 0;
            puVar4 = Enderecos.g_chars;
            do
            {
                if ((((S16(puVar4 + 13 * 4) != -1) && (S16(puVar4 + 20 * 4) == 0)) && (S16(puVar4 + 13 * 4) != 0x11)) && (((U32(puVar4 + 3 * 4) != 0xCDu) && (U32(puVar4 + 3 * 4) != 0xCBu)) && (0 < (S16((uint)(((int)puVar4) + 0x42))))))
                {
                    iVar3 = FUN_800163f4((int)(S16((uint)(((int)param_1) + 6))), (int)(S16((uint)(((int)param_1) + 0xE))), (int)(S16((uint)(((int)puVar4) + 0x2A))), (int)(S16((uint)(((int)puVar4) + 0x32))));
                    if (iVar3 < 0x400)
                    {
                        W16((uint)(((int)puVar4) + 0x42), ((S16((uint)(((int)puVar4) + 0x42))) + -0x80) + ((short)(iVar3 >> 4)));
                        uVar1 = (ushort)(FUN_8001627c((int)(S16((uint)(((int)param_1) + 6))), (int)(S16((uint)(((int)param_1) + 0xE))), (int)(S16((uint)(((int)puVar4) + 0x2A))), (int)(S16((uint)(((int)puVar4) + 0x32)))));
                        W16(puVar4 + 14 * 4, uVar1 ^ 0x400);
                        FUN_80017e30(iVar5);
                        FUN_80019f00(puVar4, (int)(U32(0x800B3BE8 + (uint)(S16(puVar4 + 13 * 4) * 4))), 0x93);
                    }
                }
                iVar5 = iVar5 + 1;
                puVar4 = puVar4 + 61 * 4;
            } while (iVar5 < 8);
            W32(param_1, 0xFFFFFFFFu);
        }
        return;
    }
}
