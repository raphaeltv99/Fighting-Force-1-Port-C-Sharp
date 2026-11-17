// PS1 0x8006BDF4  FUN_8006bdf4
// Traduzido de: referencia/GAME/8006BDF4_FUN_8006bdf4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006BDF4)]
    public static uint FUN_8006bdf4(byte param_1)
    {
        uint uVar1;
        int iVar2;
        int iVar3;

        iVar3 = 0;
        iVar2 = 0;
        if (((byte)(param_1 - 0x20)) < 0x10)
        {
            iVar2 = 1;
        }
        else if (9 < ((byte)(param_1 - 0x30)))
        {
            if (((byte)(param_1 - 0x3A)) < 7)
            {
                iVar2 = 0xB;
            }
            else if (((byte)(param_1 + 0xBF)) < 0x1A)
            {
                iVar3 = 1;
            }
            else if (((byte)(param_1 + 0xA5)) < 6)
            {
                iVar2 = 0x25;
            }
            else if (((byte)(param_1 + 0x9F)) < 0x1A)
            {
                iVar3 = 2;
            }
            else
            {
                iVar2 = 0x3F;
                if (3 < ((byte)(param_1 + 0x85)))
                {
                    return 0u;
                }
            }
        }
        if (iVar2 == 0)
        {
            // (&DAT_80093ca4)[iVar3 * 2] / (&DAT_80093ca6)[iVar3 * 2]: elemento undefined2, logo
            // iVar3*2*2 bytes; o assembly faz sll 2 sobre iVar3 e lhu.
            uVar1 = (((uint)(U16(0x80093CA4 + (uint)((iVar3 * 2) * 2)))) + ((uint)param_1)) - ((uint)(U16(0x80093CA6 + (uint)((iVar3 * 2) * 2))));
        }
        else
        {
            // &DAT_800801cc sem tipo no cabeçalho: *(ushort*) com escala 2 (sll 1 no assembly).
            uVar1 = (uint)(U16(0x800801CC + (((uint)param_1) - (uint)(iVar2 + 0x1F)) * 2u));
        }
        return ((uVar1 & 0xFFu) << 8) | ((uint)(((int)uVar1) >> 8) & 0xFFu);
    }
}
