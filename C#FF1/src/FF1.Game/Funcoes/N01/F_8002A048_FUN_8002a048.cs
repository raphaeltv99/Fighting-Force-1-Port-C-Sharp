// PS1 0x8002A048  FUN_8002a048
// Traduzido de: referencia/GAME/8002A048_FUN_8002a048.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// O C chama FUN_8001033c() sem argumento; o desmonte (8002A074-8002A084) mostra `lh a0, 0x10(s0)`
// e o jal sem recarregar a0: o valor testado e o mesmo passado a FUN_8001033c.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002A048)]
    public static void FUN_8002a048(uint param_1)   // param_1: int*
    {
        if (((ushort)((uint)U16(0x8008D490) + 0x3FFFu)) < 0x7FFF)
        {
            if (((short)S32(param_1 + 4 * 4)) != 0)
            {
                FUN_8001033c((int)(S16(param_1 + 4 * 4)));
            }
            FUN_80010b18(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, 0);
        }
        return;
    }
}
