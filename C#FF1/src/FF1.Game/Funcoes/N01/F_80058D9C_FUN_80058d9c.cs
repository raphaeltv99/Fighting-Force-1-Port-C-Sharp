// PS1 0x80058D9C  FUN_80058d9c
// Traduzido de: referencia/GAME/80058D9C_FUN_80058d9c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// O C omite os argumentos de FUN_800104a0/8001033c/800101cc, mas o assembly carrega
// a0 com o short correspondente antes de cada jal (80058DAC/80058DC4/80058DDC).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80058D9C)]
    public static void FUN_80058d9c(uint param_1)   // param_1: short*
    {
        short sVar1;
        short sVar2;
        short sVar3;
        if ((sVar1 = S16(param_1 + 1 * 2)) != 0)
        {
            FUN_800104a0(sVar1);
        }
        if ((sVar2 = S16(param_1 + 2 * 2)) != 0)
        {
            FUN_8001033c(sVar2);
        }
        if ((sVar3 = S16(param_1)) != 0)
        {
            FUN_800101cc(sVar3);
        }
        FUN_800100c4(((int)S16(param_1 + 3 * 2)) << 0x10, ((int)S16(param_1 + 4 * 2)) << 0x10, ((int)S16(param_1 + 5 * 2)) << 0x10);
        return;
    }
}
