// PS1 0x8002A97C  FUN_8002a97c
// Traduzido de: referencia/GAME/8002A97C_FUN_8002a97c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// O cabecalho do .c diz 4 bytes para DAT_80093dd0, mas o desmonte (8002A9F4-8002A9FC) usa
// `lhu a0, 0x3dd0` seguido de `sll a0, a0, 12`: leitura de 16 bits.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002A97C)]
    public static void FUN_8002a97c(int param_1)
    {
        FUN_80010040();
        FUN_800100c4(0, 0x800000, 0);
        FUN_8001033c((int)(S16((uint)(param_1 + 0x10))));
        FUN_800104a0(-((int)(S16((uint)(param_1 + 0x14)))));
        FUN_800101cc((int)(S16((uint)(param_1 + 0x12))));
        FUN_80010b18((uint)S32(0x800818F8), 0u, 0);
        FUN_800100c4(0, 0x400000, 0);
        FUN_8001033c((int)((uint)U16(0x80093DD0) << 0xC));
        FUN_80010b18((uint)S32(0x80081FF0), 0u, 0);
        FUN_80010028();
        FUN_80010040();
        FUN_800100c4(0, (int)(U32((uint)(param_1 + 8))), 0);
        FUN_8001033c((int)(S16((uint)(param_1 + 0x10))));
        FUN_80010b18((uint)S32(0x80082428), 0u, 0);
        FUN_80010028();
        return;
    }
}
