// PS1 0x80017FE0  FUN_80017fe0
// Traduzido de: referencia/GAME/80017FE0_FUN_80017fe0.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80017FE0)]
    public static void FUN_80017fe0(int param_1, uint param_2)
    {
        sbyte cVar1;
        short sVar2;
        short sVar3;
        short sVar4;
        bool bVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        int iVar10;
        int iVar11;
        int iVar12;
        uint uVar13;
        int iVar14;
        uint piVar15;   // int*
        int iVar16;

        sVar2 = (short)(U16(0x800B434C + (uint)((param_1 * 0x7A) * 2)));
        iVar8 = (int)(U32(0x800B4340 + (uint)((param_1 * 0x3D) * 4)));
        iVar10 = iVar8 >> 0x10;
        iVar9 = (int)(U32(0x800B4348 + (uint)((param_1 * 0x3D) * 4)));
        iVar11 = iVar9 >> 0x10;
        cVar1 = S8((uint)((unchecked((int)0x800B4394u) + (param_1 * 0xF4)) + 1));
        iVar12 = (int)(S8((uint)((unchecked((int)0x800B4394u) + (param_1 * 0xF4)) + 2)));
        sVar3 = (short)(U16(0x800802D0 + (uint)(((short)(U16(0x800B4350 + (uint)((param_1 * 0x7A) * 2)))) * 2)));
        sVar4 = (short)(U16(0x800806D0 + (uint)(((short)(U16(0x800B4350 + (uint)((param_1 * 0x7A) * 2)))) * 2)));
        // DAT_800940B0 é lida em "lw v0, 0x40b0(v1)" (32 bits).
        piVar15 = Enderecos.g_weapons;
        iVar16 = 0;
        do
        {
            // O operador vírgula do C virou a flag abaixo, avaliada na mesma ordem e com o mesmo
            // curto-circuito (a atribuição a iVar6 da vírgula não existe no assembly).
            bool candidato = (iVar16 != cVar1) && (iVar16 != iVar12);
            if (candidato && (S32(0x800940B0) == 2))
            {
                candidato = (iVar16 != (int)S8((uint)((unchecked((int)0x800B4394u) + ((1 - param_1) * 0xF4)) + 1))) &&
                            (iVar16 != (int)S8((uint)((unchecked((int)0x800B4394u) + ((1 - param_1) * 0xF4)) + 2))) &&
                            ((uint)iVar16 != U32(0x80094550 + (uint)((1 - param_1) * 4)));
            }
            if (candidato)
            {
                iVar14 = S32(piVar15);
                iVar6 = iVar16;
                // A vírgula do C virou a atribuição acima e a comparação dentro deste if:
                // mesma ordem e mesmo curto-circuito.
                if ((((uint)iVar14 - 0x24Bu) < 0xAu) &&
                    ((iVar7 = FUN_800163f4(iVar10, iVar11, (int)(S16((uint)(((int)piVar15) + 6))), (int)(S16((uint)(((int)piVar15) + 0xE))))) < (int)param_2))
                {
                    break;
                }
                if ((((U32(0x800B4394 + (uint)((param_1 * 0x3D) * 4))) & 0xFFFF00u) == 0xFFFF00u) && (((-1 < (S16((uint)(((int)piVar15) + 0x16)))) && (iVar12 == -1)) && ((S32(piVar15 + 2 * 4) == 0) && (((uint)iVar14 - 0x1DDu) < 0x56u))))
                {
                    if (iVar14 < 0x209)
                    {
                        iVar14 = FUN_800163f4(iVar10, iVar11, (int)(S16((uint)(((int)piVar15) + 6))), (int)(S16((uint)(((int)piVar15) + 0xE))));
                        bVar5 = iVar14 < ((int)param_2);
                    }
                    else
                    {
                        if (((uint)iVar14 - 0x215u) < 2u)
                        {
                            uVar13 = (0u - ((uint)(sVar2 == 2 ? 1 : 0))) & 0x90u;
                        }
                        else
                        {
                            uVar13 = param_2;
                            if (((iVar14 == 0x21B) && (sVar2 != 0)) && (sVar2 != 2))
                            {
                                uVar13 = 0u;
                            }
                        }
                        iVar14 = FUN_800163f4(((sVar3 * 0xC0) + iVar8) >> 0x10, (iVar9 + (sVar4 * -0xC0)) >> 0x10, (int)(S16((uint)(((int)piVar15) + 6))), (int)(S16((uint)(((int)piVar15) + 0xE))));
                        bVar5 = iVar14 < ((int)uVar13);
                    }
                    if (bVar5)
                    {
                        break;
                    }
                }
            }
            iVar16 = iVar16 + 1;
            piVar15 = piVar15 + 9 * 4;
            // s6 recebe -1 uma única vez no assembly (80018038) e só muda no delay slot do desvio
            // de saída (800182B8, "addu s6, s3"); por isso a atribuição equivalente fica no rodapé.
            iVar6 = -1;
        } while (iVar16 < 0x40);
        W32(0x80094550 + (uint)(param_1 * 4), iVar6);
        return;
    }
}
