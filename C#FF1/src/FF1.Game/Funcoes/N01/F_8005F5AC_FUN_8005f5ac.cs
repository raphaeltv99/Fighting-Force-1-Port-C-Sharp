// PS1 0x8005F5AC  FUN_8005f5ac
// Traduzido de: referencia/GAME/8005F5AC_FUN_8005f5ac.c
// O que parece fazer: lê o controle da porta param_1 e devolve os botões (1 = apertado); SELECT+START
// seguros por 31 chamadas fazem longjmp para a main (volta ao título).   // ?
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005F5AC)]
    public static int FUN_8005f5ac(int param_1)
    {
        short sVar1;
        uint uVar2;
        uint uVar3;
        int iVar4;
        ushort uVar5;
        uint pcVar6;   // char*
        ushort uVar7;
        bool zerar;    // substitui os goto para dentro de bloco (LAB_8005f734, LAB_8005f788)

        pcVar6 = Enderecos.pad2;
        if (param_1 == 0)
        {
            pcVar6 = Enderecos.pad1;
        }
        W8(0x80094114, (byte)(U8(pcVar6 + 1) >> 4));               // (byte)pcVar6[1] >> 4
        uVar7 = (ushort)~U16(pcVar6 + 2);                          // ~*(ushort *)(pcVar6 + 2)
        if (uVar7 == 0xFFFF)
        {
            uVar7 = 0;
        }
        if (S8(pcVar6) == -1)                                      // *pcVar6 == -1 (char)
        {
            W8(0x80094114, 0xFF);
            if (S8(0x80093A1C + (uint)param_1) < 0)                // (char)(&DAT_80093a1c)[param_1] < '\0'
            {
                W8(0x80093A1C + (uint)param_1, (byte)(U8(0x80093A1C + (uint)param_1) + 1));
                W8(0x80094114, 4);
            }
            uVar7 = 0;
        }
        else
        {
            W8(0x80093A1C + (uint)param_1, 0);
        }
        if (U8(0x80094114) == 4)
        {
            W8(0x80093A20 + (uint)param_1, 0);
            uVar5 = (ushort)(uVar7 & 9);
        }
        else if ((U8(0x80094114) == 7) || (U8(0x80094114) == 5))
        {
            W8(0x80093A20 + (uint)param_1, 0);
            W8(0x80094114, 0x16);
            uVar2 = U8(pcVar6 + 6);                                // (uint)(byte)pcVar6[6]
            uVar3 = U8(pcVar6 + 7);                                // (uint)(byte)pcVar6[7]
            W32(Enderecos.analog_x, uVar2 - 0xA0);
            if ((int)(uVar2 - 0x80) < 1)
            {
                W32(Enderecos.analog_x, uVar2 - 0x60);
                zerar = 0 < S32(Enderecos.analog_x);               // if (0 < analog_x) goto LAB_8005f734;
            }
            else
            {
                zerar = S32(Enderecos.analog_x) < 0;               // else if (analog_x < 0)
            }
            if (zerar)
            {
                // LAB_8005f734:
                W32(Enderecos.analog_x, 0);
            }
            W32(Enderecos.analog_y, uVar3 - 0xA0);
            if ((int)(uVar3 - 0x80) < 1)
            {
                W32(Enderecos.analog_y, uVar3 - 0x60);
                zerar = 0 < S32(Enderecos.analog_y);               // if (0 < analog_y) goto LAB_8005f788;
            }
            else
            {
                zerar = S32(Enderecos.analog_y) < 0;               // else if (analog_y < 0)
            }
            if (zerar)
            {
                // LAB_8005f788:
                W32(Enderecos.analog_y, 0);
            }
            W32(Enderecos.analog_x, S32(Enderecos.analog_x) * 0x155 >> 8);
            W32(Enderecos.analog_y, S32(Enderecos.analog_y) * 0x155 >> 8);
            uVar5 = (ushort)(uVar7 & 9);
        }
        else
        {
            W8(0x80094114, 0xFF);
            if (S8(0x80093A20 + (uint)param_1) < 0x0F)             // (char)(&DAT_80093a20)[param_1] < '\x0f'
            {
                W8(0x80093A20 + (uint)param_1, (byte)(U8(0x80093A20 + (uint)param_1) + 1));
                W8(0x80094114, 4);
            }
            uVar7 = 0;
            uVar5 = 0;
        }
        iVar4 = param_1 << 1;
        // C: (uVar5 == 9) && (iVar4 = param_1 << 1, DAT_80093cf8 == '\0'): a atribuição do operador
        // vírgula repete o mesmo valor de iVar4, então só a comparação fica.
        if ((uVar5 == 9) && (U8(0x80093CF8) == 0))                // DAT_80093cf8 == '\0'
        {
            sVar1 = (short)(S16(0x80093A18 + (uint)(param_1 * 2)) + 1);   // (&DAT_80093a18)[param_1]: 2 bytes
            W16(0x80093A18 + (uint)(param_1 * 2), sVar1);
            if (sVar1 < 0x1F) goto LAB_8005f8dc;
            W16(0x80093A1A, 0);
            W16(0x80093A18, 0);
            FUN_80056ecc();
            W32(Enderecos.front_guidance_idx, 0xFFFFFFFF);
            W8(0x80093CF8, 1);
            throw new SaltoLongoException(0x80094298, 0);          // iVar4 = longjmp(&DAT_80094298, 0);
        }
        W16((uint)(0x80093A18 + iVar4), 0);                        // *(undefined2 *)((int)&DAT_80093a18 + iVar4) = 0
    LAB_8005f8dc:
        return (int)(short)uVar7;
    }
}
