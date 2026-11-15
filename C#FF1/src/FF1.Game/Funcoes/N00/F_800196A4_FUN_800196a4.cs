// PS1 0x800196A4  FUN_800196a4
// Traduzido de: referencia/GAME/800196A4_FUN_800196a4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// (&DAT_800b434c)[i] e (&DAT_800b435a)[i] (undefined2): o assembly lê os dois com lh (com sinal):
// S16, senão "!= -1" seria sempre verdadeiro.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800196A4)]
    public static uint FUN_800196a4(int param_1)
    {
        uint uVar1 = 0;   // o C sempre atribui antes do return (operador vírgula); o 0 só satisfaz o C#

        // C: if ((((1 < param_1) || ((uVar1 = 1, A != -1) && (uVar1 = 0, B == 0))) &&
        //        (uVar1 = 1, A != -1)) && (uVar1 = 0, (short)B < 1)) { uVar1 = 1; }
        // com A = (&DAT_800b434c)[param_1 * 0x7a] e B = (&DAT_800b435a)[param_1 * 0x7a].
        // Operador vírgula (doc 03, 7.2): cada atribuição só roda se a condição anterior deixar.
        bool cond = 1 < param_1;
        if (!cond)
        {
            uVar1 = 1u;
            cond = S16(0x800B434C + (uint)((param_1 * 0x7A) * 2)) != -1;
            if (cond)
            {
                uVar1 = 0u;
                cond = S16(0x800B435A + (uint)((param_1 * 0x7A) * 2)) == 0;
            }
        }
        if (cond)
        {
            uVar1 = 1u;
            cond = S16(0x800B434C + (uint)((param_1 * 0x7A) * 2)) != -1;
            if (cond)
            {
                uVar1 = 0u;
                cond = S16(0x800B435A + (uint)((param_1 * 0x7A) * 2)) < 1;
            }
        }
        if (cond)
        {
            uVar1 = 1u;
        }
        return uVar1;
    }
}
