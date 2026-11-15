// PS1 0x8001A3F8  FUN_8001a3f8
// Traduzido de: referencia/GAME/8001A3F8_FUN_8001a3f8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// local_18, local_14 e local_10 são uma estrutura de 12 bytes na pilha (sp+0x10..0x18, a2 = sp+16 no
// assembly): os três ficam no Quadro.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001A3F8)]
    public static void FUN_8001a3f8(int param_1, int param_2)
    {
        using var quadro = new Quadro(12);   // locais com endereço: local_18 +0x0, local_14 +0x4, local_10 +0x8
        int iVar1;

        if (((U16((uint)(param_2 + 0x52))) & 0x4000) == 0)
        {
            iVar1 = S32((uint)(param_2 + 0xC));
            // C: if (((...) || ...) && (iVar1 = *(int *)(param_1 + 0x14), iVar1 != 0)): operador vírgula;
            // a leitura só acontece se a primeira parte for verdadeira (doc 03, 7.2).
            bool cond = ((((uint)iVar1 - 0xB4u) < 0xAu) || (((uint)iVar1 - 0x93u) < 2u)) || (iVar1 == 0x9A);
            if (cond)
            {
                iVar1 = S32((uint)(param_1 + 0x14));
                cond = iVar1 != 0;
            }
            if (cond)
            {
                W32(quadro.Endereco, U32((uint)(iVar1 + 4)));
                W32(quadro.Endereco + 0x4, 0x80010000u);
                W32(quadro.Endereco + 0x8, U32((uint)(iVar1 + 0xC)));
                W16((uint)(param_2 + 0x52), (U16((uint)(param_2 + 0x52))) | 0x4000);
                // O C mostra 3 argumentos, mas o assembly põe param_2 em a3 (0x8001A3FC: addu a3, a1, zero) e não
                // muda a3 até o jalr; as funções da tabela 0x80094040 leem o 4º argumento (brk_handler_car:
                // lh 0x38(a3)). Por isso o 4º argumento vai explícito.
                Despacho.Chamar(U32(0x80094040 + (uint)((S16((uint)(param_1 + 0xC))) * 4)), (uint)param_1, (uint)iVar1, quadro.Endereco, (uint)param_2);
            }
        }
        return;
    }
}
