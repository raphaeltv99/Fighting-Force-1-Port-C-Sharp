// PS1 0x80055964  FUN_80055964
// Traduzido de: referencia/GAME/80055964_FUN_80055964.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80055964)]
    public static void FUN_80055964(int param_1, int param_2, int param_3)
    {
        short sVar1;
        ushort uVar2;
        int iVar3;
        uint psVar4;   // short*
        int iVar5;
        int iVar6;
        uint puVar7;   // uint*

        // As atribuições nas condições mantêm o curto-circuito e a ação anterior ao dano.
        iVar6 = 0;
        puVar7 = Enderecos.g_chars;
        psVar4 = 0x800B434Cu;
        do
        {
            if (S16(psVar4 + 14 * 2) == 0 && S8(psVar4 + 34 * 2) == -1 &&
                (sVar1 = S16(psVar4)) != -1 && sVar1 != 0x11 && sVar1 != 0x33 &&
                (iVar5 = S32(psVar4 - 0x14 * 2)) != 0x93 && iVar5 != 0xA7 && iVar5 != 0x94 &&
                S16(psVar4 + 7 * 2) > 0 &&
                FUN_800163f4(param_2 >> 0x10, param_3 >> 0x10, S16(psVar4 - 5 * 2), S16(psVar4 - 1 * 2)) < 0x40)
            {
                FUN_8001f230(-1, (uint)iVar6, -0x64);
                FUN_8001b850(param_1, iVar6);
                uVar2 = (ushort)(FUN_8001627c((int)(S16((uint)(((unchecked((int)0x800B4340u)) + (param_1 * 0xF4)) + 2))), (int)(S16((uint)(((unchecked((int)0x800B4348u)) + (param_1 * 0xF4)) + 2))), (int)S16(psVar4 - 5 * 2), (int)S16(psVar4 - 1 * 2)));
                W16(psVar4 + 2 * 2, uVar2 ^ 0x200);
                FUN_80017e30(iVar6);
                iVar3 = S8(psVar4 + 35 * 2);
                if (iVar3 != -1)
                {
                    W8(psVar4 + 35 * 2, (byte)0xFF);
                    W8(0x800B4390 + (uint)(iVar3 * 0xF4), (byte)0xFF);
                    if (iVar5 == 0xA9)
                    {
                        FUN_80019f00(Enderecos.g_chars + (uint)((iVar3 * 0x3D) * 4), (int)(U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((iVar3 * 0x7A) * 2)))) * 4))), 0x94);
                    }
                }
                FUN_80019f00(puVar7, (int)(U32(0x800B3BE8 + (uint)(S16(psVar4) * 4))), 0x93);
            }
            iVar6 = iVar6 + 1;
            psVar4 = psVar4 + 122 * 2;
            puVar7 = puVar7 + 61 * 4;
        } while (iVar6 < 8);
        return;
    }
}
