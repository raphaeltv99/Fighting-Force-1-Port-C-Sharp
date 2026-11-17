// PS1 0x8006A50C  FUN_8006a50c
// Traduzido de: referencia/GAME/8006A50C_FUN_8006a50c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006A50C)]
    public static void FUN_8006a50c()
    {
        short sVar1;
        uint uVar2;
        uint psVar3;   // short*
        int iVar4;
        uint uVar5;

        // Vetor de shorts em PTR_DAT_8008d4d8 (ponteiro em 0x8008D4D8); assembly soma
        // (iVar4 << 1) ao ponteiro (stride de 2 bytes por short).
        iVar4 = 0;
        uVar5 = 0x3F800000u;
        do
        {
            psVar3 = U32(0x8008D4D8) + (uint)(iVar4 * 2);
            uVar2 = __divsf3(0x44FFE000u, uVar5);
            sVar1 = (short)__fixsfsi(uVar2);
            W16(psVar3, sVar1 << 2);
            uVar2 = __floatsisf(iVar4);
            uVar2 = __divsf3(uVar2, 0x46000000u);
            uVar5 = __addsf3(uVar5, uVar2);
            iVar4 = iVar4 + 1;
        } while (iVar4 < 0x2000);
        W16(U32(0x8008D4D8), (ushort)0x1FFC);
        return;
    }
}
