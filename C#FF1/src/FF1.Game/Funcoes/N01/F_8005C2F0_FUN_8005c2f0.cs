// PS1 0x8005C2F0  FUN_8005c2f0
// Traduzido de: referencia/GAME/8005C2F0_FUN_8005c2f0.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: DAT_80080030, DAT_80080050, DAT_80080070, DAT_8008d4a4, DAT_8008d4a8,
// DAT_8008d4ac e DAT_80093d70.
// Quadro de 0x28 bytes = quadro da pilha inteiro (addiu sp,sp,-40). local_18 (sp+0x10),
// local_14 (sp+0x14), local_10 (sp+0x18) e local_c (sp+0x1C) formam a estrutura que
// FUN_800120bc preenche via param_4[0..3] (05_TRADUTOR, seção 7).
// O C omite a3 nas três chamadas de FUN_800122e0/80012240/800121a8; o assembly mantém
// a3 = iVar1 (lh em 8005C388/C3C4/C3EC) até os jal, e as callees C# declaram os 4
// parâmetros. O conferir_traducao acusa as leituras sem par porque o C as vê como
// variáveis e não modela o alias escrito pela função chamada.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005C2F0)]
    public static void FUN_8005c2f0(uint param_1)   // param_1: int*
    {
        using var quadro = new Quadro(0x28);   // local_18 +0x10, local_14 +0x14, local_10 +0x18, local_c +0x1C
        int iVar1;

        FUN_80010040();
        FUN_800100c4(S32(param_1 + 1 * 4) - S32(0x8008D4A4), S32(param_1 + 2 * 4) - S32(0x8008D4A8), S32(param_1 + 3 * 4) - S32(0x8008D4AC));
        FUN_800120bc(0u, 0, 0u, quadro.Endereco + 0x10);
        if (S32(quadro.Endereco + 0x1C) == 0)
        {
            if (S32(param_1) == 1)
            {
                iVar1 = S16(0x80080050 + (uint)((((int)((uint)U16((uint)(((int)param_1) + 0x1A)) << 0x10)) >> 0x12) * 2));
            }
            else if (S32(0x80093D70) == 2)
            {
                iVar1 = S16(0x80080070 + (uint)((((int)((uint)U16((uint)(((int)param_1) + 0x1A)) << 0x10)) >> 0x12) * 2));
            }
            else
            {
                iVar1 = S16(0x80080030 + (uint)((((int)((uint)U16((uint)(((int)param_1) + 0x1A)) << 0x10)) >> 0x12) * 2));
            }
            if (S16((uint)(((int)param_1) + 0x1A)) < 0x11)
            {
                if (S16((uint)(((int)param_1) + 0x1A)) < 9)
                {
                    FUN_800122e0(U32(quadro.Endereco + 0x10), S32(quadro.Endereco + 0x14), S32(quadro.Endereco + 0x18), (uint)iVar1);
                }
                else
                {
                    FUN_80012240(U32(quadro.Endereco + 0x10), S32(quadro.Endereco + 0x14), S32(quadro.Endereco + 0x18), (uint)iVar1);
                }
            }
            else
            {
                FUN_800121a8(U32(quadro.Endereco + 0x10), S32(quadro.Endereco + 0x14), S32(quadro.Endereco + 0x18), (uint)iVar1);
            }
        }
        FUN_80010028();
        return;
    }
}
