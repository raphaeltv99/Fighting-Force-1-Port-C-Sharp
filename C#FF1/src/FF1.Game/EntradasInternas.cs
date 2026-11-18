// Entradas no meio de funções que o jogo armazena como ponteiros de callback.
// Não pertencem à fila das 931 funções: cada endereço precisa de prova direta no MIPS.
namespace FF1.Game;

public static partial class Jogo
{
    // FUN_8005748c registra este rótulo em VSyncCallback.
    // 8006467C: jr ra; 80064680: addu v0,zero,zero.
    [Ps1(0x8006467C)]
    public static uint LAB_8006467c() => 0;
}
