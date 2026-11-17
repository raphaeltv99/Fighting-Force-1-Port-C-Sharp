// PS1 0x8002BDD0  FUN_8002bdd0
// Traduzido de: referencia/GAME/8002BDD0_FUN_8002bdd0.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// O C nomeia o buffer passado em a3 como auStack_18 e le local_10/local_c como variaveis soltas;
// o desmonte (8002BE68-8002BE88) mostra a3 = sp+0x10 e as leituras em +0x18 e +0x1c, que sao os
// ints [2] e [3] que FUN_800120bc grava (buffer de 16 bytes). As leituras usam o Quadro.
// O terceiro argumento dado a FUN_80012390 no C e descartado: o destino recarrega a2
// (800123A0 `lui a2`) antes de qualquer leitura, e a assinatura portada tem dois parametros.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002BDD0)]
    public static void FUN_8002bdd0(int param_1)
    {
        using var quadro = new Quadro(16);   // buffer em a3: ints em +0x0..+0xc, lidos em +0x8 e +0xc
        int iVar1;

        iVar1 = ((S16((uint)(param_1 + 0x16))) + 0x1D) / 0x1E;
        if (((1 < iVar1) || ((iVar1 == 1) && ((S32(0x80093DD0) & 2) != 0))) || ((iVar1 == 2) && ((S32(0x80093DD0) & 3) != 0)))
        {
            FUN_800120bc(0u, 0, 0u, quadro.Endereco);
            if (0x40 < S32(quadro.Endereco + 2 * 4))
            {
                W32(quadro.Endereco + 2 * 4, (uint)(S32(quadro.Endereco + 2 * 4) + -0x40));
            }
            if (S32(quadro.Endereco + 3 * 4) == 0)
            {
                FUN_80012390(quadro.Endereco, (int)(S16(0x8009ADBA + (uint)(iVar1 * 2))));
            }
        }
        return;
    }
}
