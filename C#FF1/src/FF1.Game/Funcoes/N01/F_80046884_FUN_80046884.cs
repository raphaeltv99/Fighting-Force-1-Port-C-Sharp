// PS1 0x80046884  FUN_80046884
// Traduzido de: referencia/GAME/80046884_FUN_80046884.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Acesso parcial do Ghidra (DAT_8008d4a4._2_2_ e DAT_8008d4ac._2_2_) virou leitura S16 nos endereços
// reais 0x8008D4A6 e 0x8008D4AE, conforme "lh a0, -0x2b5a(a0)" e "lh a1, -0x2b52(a1)" (800468AC/B4).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80046884)]
    public static void FUN_80046884(int param_1, uint param_2, uint param_3)   // param_2: uint*, param_3: int*
    {
        int iVar1;
        int iVar2;
        uint uVar3;

        iVar1 = FUN_8001614c((int)(S16(0x8008D4A6)), (int)(S16(0x8008D4AE)), (int)(S16((uint)(param_1 + 2))), (int)(S16((uint)(param_1 + 0xA))));
        uVar3 = (uint)U16(0x8008D490);
        iVar2 = FUN_800163f4((int)(S16(0x8008D4A6)), (int)(S16(0x8008D4AE)), (int)(S16((uint)(param_1 + 2))), (int)(S16((uint)(param_1 + 0xA))));
        iVar2 = iVar2 >> 5;
        if (0x1FF < iVar2)
        {
            iVar2 = 0x1FF;
        }
        iVar1 = 0x7F - (((int)(((uint)(U16(0x800802D0u + ((((uint)iVar1 - uVar3) >> 4) & 0xFFEu)))) << 0x10)) >> 0x19);
        if (iVar1 < 0)
        {
            iVar1 = 0;
        }
        else if (0xFF < ((short)iVar1))
        {
            iVar1 = 0xFF;
        }
        W32(param_3, (int)((short)iVar1));
        W32(param_2, ((U16(0x800802D0 + (uint)((0x1FF - iVar2) * 2))) >> 7) & 0xFF);
        return;
    }
}
