// PS1 0x8004277C  FUN_8004277c
// Traduzido de: referencia/GAME/8004277C_FUN_8004277c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// O cabeçalho de DAT_80093DD0 diz 4 bytes, mas o assembly acessa com "lhu a0, 0x3dd0(a0)" (800427E8),
// então é uma meia-palavra (U16), como o C: (ushort)DAT_80093dd0 << 0xc.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004277C)]
    public static void FUN_8004277c(int param_1)
    {
        if (-0x20000000 < (S32((uint)(param_1 + 8))))
        {
            FUN_80010040();
            FUN_8001033c((int)(S16((uint)(param_1 + 0x10))));
            FUN_800104a0((int)(S16((uint)(param_1 + 0x14))));
            FUN_800101cc((int)(S16((uint)(param_1 + 0x12))));
            FUN_80010b18((uint)S32(0x800821DC), 0u, 0);
            FUN_8001033c((int)(U16(0x80093DD0) << 0xC));
            FUN_80010b18((uint)S32(0x80081FF0), 0u, 0);
            FUN_80010028();
        }
        return;
    }
}
