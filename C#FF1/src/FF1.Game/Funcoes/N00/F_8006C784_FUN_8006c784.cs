// PS1 0x8006C784  FUN_8006c784
// Traduzido de: referencia/GAME/8006C784_FUN_8006c784.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006C784)]
    public static void FUN_8006c784(int param_1)
    {
        short sVar1;
        short sVar2;
        int iVar3;
        uint uVar4;
        uint uVar5;
        uint handleEvento;

        param_1 = param_1 * 4;
        W16(0x80093FA6, (ushort)(U8(0x80087267 + (uint)param_1)));
        sVar1 = S16(0x80087264 + (uint)param_1);
        W16(0x80093FA4, (ushort)(U8(0x80087266 + (uint)param_1)));
        EnterCriticalSection();
        W32(0x80093FA0, handleEvento = OpenEvent(0xF2000001u, 2, 0x2000, 0u));
        uVar5 = 0u;
        // 8006C818 addu a0, v0 (handle devolvido por OpenEvent) antes da chamada de EnableEvent:
        // o C perdeu o argumento, o assembly passa DAT_80093fa0.
        EnableEvent(handleEvento);
        SetRCnt(0xF2000001u, (ushort)0xFA00, 0x1000);
        DrawSyncCallback(0x8006C748u);
        ExitCriticalSection();
        if (0 < S16(0x80093FA6))
        {
            do
            {
                uVar4 = uVar5 & 0xFFu;
                iVar3 = (int)(uVar4 * 0x14u);
                SetPolyF3(0x80094D20 + (uint)iVar3);
                sVar2 = (short)(((short)uVar4) * sVar1);
                uVar5 = uVar5 + 1u;
                W8(0x80094D24 + (uint)iVar3, (byte)0x32);
                W8(0x80094D25 + (uint)iVar3, (byte)0x32);
                W16(0x80094D2A + (uVar4 * 0xAu) * 2, (ushort)0x14);
                W16(0x80094D2E + (uVar4 * 0xAu) * 2, (ushort)0x14);
                W16(0x80094D32 + (uVar4 * 0xAu) * 2, (ushort)0x1E);
                W8(0x80094D26 + (uint)iVar3, (byte)0x96);
                W16(0x80094D28 + (uVar4 * 0xAu) * 2, sVar2 + 0x15);
                W16(0x80094D2C + (uVar4 * 0xAu) * 2, sVar2 + 0x1D);
                W16(0x80094D30 + (uVar4 * 0xAu) * 2, sVar2 + 0x19);
                SetPolyF3(0x80094DD4 + (uint)iVar3);
                W8(0x80094DD8 + (uint)iVar3, (byte)0x32);
                W8(0x80094DD9 + (uint)iVar3, (byte)0x32);
                W8(0x80094DDA + (uint)iVar3, (byte)0x96);
                iVar3 = (int)S16(0x80093FA6);
                W16(0x80094DE6 + (uVar4 * 0xAu) * 2, (ushort)0x2D);
                W16(0x80094DDC + (uVar4 * 0xAu) * 2, sVar2 + 0x15);
                W16(0x80094DDE + (uVar4 * 0xAu) * 2, (ushort)0x37);
                W16(0x80094DE0 + (uVar4 * 0xAu) * 2, sVar2 + 0x1D);
                W16(0x80094DE2 + (uVar4 * 0xAu) * 2, (ushort)0x37);
                W16(0x80094DE4 + (uVar4 * 0xAu) * 2, sVar2 + 0x19);
            } while (((int)(uVar5 & 0xFFu)) < iVar3);
        }
        SetPolyG4(0x80094CD8u);
        W8(0x80094CDC, (byte)0);
        W8(0x80094CDD, (byte)0xC8);
        W8(0x80094CDE, (byte)0);
        W8(0x80094CE4, (byte)0xC8);
        W8(0x80094CE5, (byte)0);
        W8(0x80094CE6, (byte)0);
        W8(0x80094CEC, (byte)0);
        W8(0x80094CED, (byte)0xC8);
        W8(0x80094CEE, (byte)0);
        W8(0x80094CF4, (byte)0xC8);
        W8(0x80094CF5, (byte)0);
        W8(0x80094CF6, (byte)0);
        W16(0x80094CE0, (ushort)0x19);
        W16(0x80094CE2, (ushort)0x19);
        W16(0x80094CE8, (ushort)0x64);
        W16(0x80094CEA, (ushort)0x19);
        W16(0x80094CF0, (ushort)0x19);
        W16(0x80094CF2, (ushort)0x23);
        W16(0x80094CF8, (ushort)0x64);
        W16(0x80094CFA, (ushort)0x23);
        SetPolyG4(0x80094CFCu);
        W16(0x80094D06, (ushort)0x28);
        W16(0x80094D0E, (ushort)0x28);
        W8(0x80094D00, (byte)0);
        W8(0x80094D01, (byte)0xC8);
        W8(0x80094D02, (byte)0);
        W8(0x80094D08, (byte)0xC8);
        W8(0x80094D09, (byte)0);
        W8(0x80094D0A, (byte)0);
        W8(0x80094D10, (byte)0);
        W8(0x80094D11, (byte)0xC8);
        W8(0x80094D12, (byte)0);
        W8(0x80094D18, (byte)0xC8);
        W8(0x80094D19, (byte)0);
        W8(0x80094D1A, (byte)0);
        W16(0x80094D04, (ushort)0x19);
        W16(0x80094D0C, (ushort)0x64);
        W16(0x80094D14, (ushort)0x19);
        W16(0x80094D16, (ushort)0x32);
        W16(0x80094D1C, (ushort)0x64);
        W16(0x80094D1E, (ushort)0x32);
        return;
    }
}
