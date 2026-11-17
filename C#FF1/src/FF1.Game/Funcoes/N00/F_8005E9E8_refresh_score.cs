// PS1 0x8005E9E8  refresh_score
// Traduzido de: referencia/GAME/8005E9E8_refresh_score.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005E9E8)]
    public static void refresh_score(uint param_1)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        byte uVar4;
        int iVar5;

        iVar3 = (int)(param_1 * 8u);
        if (param_1 < 2u)
        {
            iVar5 = (int)U32(0x80094030 + param_1 * 4);
            iVar2 = (iVar5 / 0x186A0) + 0x30;
            uVar4 = (byte)iVar2;
            bVar1 = ((iVar2 * 0x1000000) >> 0x18) != 0x30;
            if (!(bVar1))
            {
                uVar4 = (byte)0x20;
            }
            W8(0x80094738 + (uint)iVar3, uVar4);
            iVar5 = iVar5 % 0x186A0;
            iVar2 = (iVar5 / 0x2710) + 0x30;
            uVar4 = (byte)iVar2;
            if ((bVar1) || (((iVar2 * 0x1000000) >> 0x18) != 0x30))
            {
                bVar1 = true;
            }
            else
            {
                uVar4 = (byte)0x20;
                bVar1 = false;
            }
            W8(0x80094739 + (uint)iVar3, uVar4);
            iVar5 = iVar5 % 0x2710;
            iVar2 = (iVar5 / 0x3E8) + 0x30;
            uVar4 = (byte)iVar2;
            if ((bVar1) || (((iVar2 * 0x1000000) >> 0x18) != 0x30))
            {
                bVar1 = true;
            }
            else
            {
                uVar4 = (byte)0x20;
                bVar1 = false;
            }
            W8(0x8009473A + (uint)iVar3, uVar4);
            iVar5 = iVar5 % 0x3E8;
            iVar2 = (iVar5 / 0x64) + 0x30;
            uVar4 = (byte)iVar2;
            if ((bVar1) || (((iVar2 * 0x1000000) >> 0x18) != 0x30))
            {
                bVar1 = true;
            }
            else
            {
                uVar4 = (byte)0x20;
                bVar1 = false;
            }
            W8(0x8009473B + (uint)iVar3, uVar4);
            iVar2 = ((iVar5 % 0x64) / 0xA) + 0x30;
            uVar4 = (byte)iVar2;
            if ((!(bVar1)) && (((iVar2 * 0x1000000) >> 0x18) == 0x30))
            {
                uVar4 = (byte)0x20;
            }
            W8(0x8009473C + (uint)iVar3, uVar4);
            W8(0x8009473D + (uint)iVar3, (byte)0x30);
            W8(0x8009473E + (uint)iVar3, (byte)0);
        }
        return;
    }
}
