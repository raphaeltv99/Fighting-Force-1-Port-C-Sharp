// PS1 0x8001A03C  FUN_8001a03c
// Traduzido de: referencia/GAME/8001A03C_FUN_8001a03c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// O C perde os argumentos de FUN_80019f00 (a1/a2); na desmontagem so a0 = param_1 e
// os demais registradores ficam como vieram do chamador: a1/a2 vivos em Cpu.R.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001A03C)]
    public static void FUN_8001a03c(int param_1)
    {
        W32((uint)(param_1 + 8), U32((uint)(param_1 + 8)) ^ 1u);
        FUN_80019f00((uint)param_1, (int)Cpu.R[Cpu.A1], (int)Cpu.R[Cpu.A2]);
        return;
    }
}
