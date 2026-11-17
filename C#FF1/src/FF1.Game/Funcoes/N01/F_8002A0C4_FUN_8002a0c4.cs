// PS1 0x8002A0C4  FUN_8002a0c4
// Traduzido de: referencia/GAME/8002A0C4_FUN_8002a0c4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// O C chama FUN_8001033c/FUN_800104a0/FUN_800101cc sem argumento; o desmonte mostra os `lh a0`
// (0x10, 0x14 e 0x12 de s0) seguidos de jal sem recarregar a0: o valor testado e o mesmo passado
// as tres funcoes.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002A0C4)]
    public static void FUN_8002a0c4(uint param_1)   // param_1: int*
    {
        if (((short)S32(param_1 + 4 * 4)) != 0)
        {
            FUN_8001033c((int)(S16(param_1 + 4 * 4)));
        }
        if (((short)S32(param_1 + 5 * 4)) != 0)
        {
            FUN_800104a0((int)(S16(param_1 + 5 * 4)));
        }
        if ((S16((uint)(((int)param_1) + 0x12))) != 0)
        {
            FUN_800101cc((int)(S16((uint)(((int)param_1) + 0x12))));
        }
        FUN_80010b18(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, 0);
        return;
    }
}
