// PS1 0x8002A8FC  FUN_8002a8fc
// Traduzido de: referencia/GAME/8002A8FC_FUN_8002a8fc.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002A8FC)]
    public static void FUN_8002a8fc(int param_1)
    {
        int iVar1;

        FUN_800100c4(0, 0x2800000, 0);
        iVar1 = S32(0x80093DD0);
        if (0 < (S32((uint)(param_1 + 4))))
        {
            iVar1 = -S32(0x80093DD0);
        }
        FUN_800104a0(iVar1 << 0xC);
        FUN_80010b18((uint)S32(0x80081D60), 0u, 0);
        return;
    }
}
