// PS1 0x8005BA28  FUN_8005ba28
// Traduzido de: referencia/GAME/8005BA28_FUN_8005ba28.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: DAT_80011590, DAT_800802d0, DAT_8008d4a4, DAT_8008d4a8, DAT_8008d4ac,
// DAT_80093dd0.
// Quadro de 0x30 bytes = quadro da pilha inteiro (addiu sp,sp,-48). local_20 (sp+0x10),
// local_1c (sp+0x14), local_18 (sp+0x18) e local_14 (sp+0x1C) formam a estrutura que
// FUN_800120bc preenche via param_4[0..3] (05_TRADUTOR, seção 7).
// O C omite os argumentos a2/a3 de FUN_800122e0/800121a8/80012240; o assembly carrega
// a2 = local_18 (lw 0x18(sp) em 8005BB38) e a3 = (0x10 - iVar2) * 0x421 (8005BB2C..BB48)
// antes dos jal; as três callees C# declaram os 4 parâmetros.
// O conferir_traducao acusa as leituras de local_18/local_14 sem par porque o C as vê como
// variáveis e não modela o alias escrito pela função chamada.
// O operador vírgula de C:29 virou um if aninhado logo após checar local_14 == 0, o que
// mantém a ordem (iVar1 só é atribuído quando local_14 == 0) e o curto-circuito.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005BA28)]
    public static void FUN_8005ba28(int param_1)
    {
        using var quadro = new Quadro(0x30);   // local_20 em +0x10, local_1c +0x14, local_18 +0x18, local_14 +0x1C
        int iVar1;
        int iVar2;

        FUN_80010040();
        iVar1 = S16((uint)(param_1 + 0x1A)) + S32(0x80093DD0);
        FUN_800100c4(
            (S16(0x800802D0 + (uint)((iVar1 * 0x40) & 0xFC0)) * 0x20 + S32((uint)(param_1 + 4))) - S32(0x8008D4A4),
            S32((uint)(param_1 + 8)) - S32(0x8008D4A8),
            (S16(0x800802D0 + (uint)((iVar1 * 0x20) & 0xFE0)) * 0x20 + S32((uint)(param_1 + 0xC))) - S32(0x8008D4AC));
        FUN_800120bc(0u, 0, 0u, quadro.Endereco + 0x10);
        FUN_80010028();
        if (S32(quadro.Endereco + 0x1C) == 0)
        {
            iVar1 = (S32(quadro.Endereco + 0x18) - S32(0x80011590)) + 0x800;
            if ((S32(quadro.Endereco + 0x18) - S32(0x80011590)) < 1)
            {
                iVar2 = iVar1 >> 7;
                if (iVar1 < 0)
                {
                    iVar2 = 0;
                }
                if (S32(quadro.Endereco + 0x18) < 0xA01)
                {
                    if (S32(quadro.Endereco + 0x18) < 0x600)
                    {
                        FUN_800122e0(U32(quadro.Endereco + 0x10), S32(quadro.Endereco + 0x14), S32(quadro.Endereco + 0x18), (uint)((0x10 - iVar2) * 0x421));
                    }
                    else
                    {
                        FUN_80012240(U32(quadro.Endereco + 0x10), S32(quadro.Endereco + 0x14), S32(quadro.Endereco + 0x18), (uint)((0x10 - iVar2) * 0x421));
                    }
                }
                else
                {
                    FUN_800121a8(U32(quadro.Endereco + 0x10), S32(quadro.Endereco + 0x14), S32(quadro.Endereco + 0x18), (uint)((0x10 - iVar2) * 0x421));
                }
            }
        }
        return;
    }
}
