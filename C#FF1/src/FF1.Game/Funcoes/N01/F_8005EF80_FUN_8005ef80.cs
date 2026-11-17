// PS1 0x8005EF80  FUN_8005ef80
// Traduzido de: referencia/GAME/8005EF80_FUN_8005ef80.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// local_18/local_14/local_10 (sp+0x10..sp+0x18) são um vetor de 3 words passado por
// ponteiro a FUN_800124a0; vão para o Quadro(12).
// O C# de FUN_800124a0 declara 2 parâmetros, então o terceiro (a2 = 0) não é passado.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005EF80)]
    public static void FUN_8005ef80(uint param_1, uint param_2, uint param_3)
    {
        using var quadro = new Quadro(12);   // locais com endereço: local_18 +0x0, local_14 +0x4, local_10 +0x8

        W32(quadro.Endereco + 0x8, 0x100u);
        W32(quadro.Endereco, param_1);
        W32(quadro.Endereco + 0x4, param_2);
        FUN_800124a0(quadro.Endereco, (int)param_3);
        return;
    }
}
