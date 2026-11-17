// PS1 0x8005B844  FUN_8005b844
// Traduzido de: referencia/GAME/8005B844_FUN_8005b844.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: DAT_80011590, DAT_800802d0, DAT_80081720, DAT_80081de8, DAT_8008d4bc,
// DAT_80093dd0 e DAT_80094338.
// Quadro de 0x28 bytes = quadro da pilha inteiro (addiu sp,sp,-40). auStack_20[8] em
// sp+0x10 recebe param_4 de FUN_800120bc; local_18 (sp+0x18) só é escrito por ela e fica
// na mesma estrutura (05_TRADUTOR, seção 7: deslocamento = maior - N). O conferir_traducao
// acusa as leituras de local_18 sem par porque o C a vê como variável e não modela o
// alias escrito pela função chamada.
// Divisões por 0x270 (constante): divisor nunca é 0 nem -1, sem trap.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005B844)]
    public static void FUN_8005b844(uint param_1)   // param_1: int*
    {
        using var quadro = new Quadro(0x28);   // auStack_20[8] em +0x10, local_18 em +0x18
        ushort uVar1;
        int iVar2;
        int iVar3;
        int iVar4;

        uVar1 = U16(0x800802D0 + (uint)(((S32(0x80093DD0) & 0x3F) * 0x10) * 2));
        FUN_800120bc(0u, 0, 0u, quadro.Endereco + 0x10);
        iVar2 = (S32(quadro.Endereco + 0x18) - S32(0x80011590)) + 0x800;
        if ((S32(quadro.Endereco + 0x18) - S32(0x80011590)) < 1)
        {
            if (iVar2 < 0)
            {
                iVar2 = 0;
            }
            iVar2 = (0x80 - (iVar2 >> 4)) * ((((int)(((uint)uVar1) << 0x10)) >> 0x19) + 0x41);
            iVar3 = iVar2 >> 7;
            if (S32(0x80094338) < 1)
            {
                iVar4 = (S32(0x80094338) * -0x4000) / 0x270;
            }
            else
            {
                iVar4 = (S32(0x80094338) * 0x4000) / 0x270;
                FUN_80010040();
                FUN_80010f94(0x4000, iVar4, 0x4000);
                W32(0x8008D4BC, (iVar3 * 0x10101) + 0x2C000000);
                FUN_80010b18(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, -0x40);
                FUN_80010028();
            }
            FUN_800100c4(0, 0x2700000, 0);
            FUN_80010f94(0x4000, 0x4000 - iVar4, 0x4000);
            W32(0x8008D4BC, (((iVar2 >> 8) * 0x101) + (iVar3 * 0x10000)) + 0x2C000000);
            FUN_80010b18((uint)S32(0x80081DE8), 0u, -0x40);
        }
        return;
    }
}
