// PS1 0x80063870  FUN_80063870
// Traduzido de: referencia/GAME/80063870_FUN_80063870.c
// DAT_80093d6c._3_1_ é o quarto byte do dword em 0x80093D6C (0x80093D6F), lido com lbu.
// FUN_800569bc foi portada sem parâmetros e lê o argumento de Cpu.R[A0] (ver o .cs dela), então
// aqui repomos o a0 como o jal original faria (addu a0,a1,zero com a1 = lbu 0x80093D6F).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80063870)]
    public static void FUN_80063870(int param_1)
    {
        FUN_80067640(0);
        FUN_80067670(1, param_1);
        Cpu.R[Cpu.A0] = U8(0x80093D6F);
        FUN_800569bc();
        return;
    }
}
