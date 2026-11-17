// PS1 0x8005AC08  FUN_8005ac08
// Traduzido de: referencia/GAME/8005AC08_FUN_8005ac08.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: 0x80081720, 0x80081884, 0x800818C8, 0x8008D4BC.
// Quadro com a disposicao do tradutor: o buffer que FUN_800614f4 recebe em a3 (sp+0x10) fica em
// quadro.Endereco + 0x0 (12 bytes) e o short que o C chama de local_1e e lido em sp+0x1A, isto e,
// quadro.Endereco + 0x0A: FUN_800614f4 escreve ali pelo ponteiro (a4) e o C nao mostra essa escrita,
// por isso a leitura sai da RAM do Quadro logo apos a chamada (mesmo caso documentado em FUN_80057788).
// 0xFE800000/0xFF800000/0xFF000000 sao os literais do C como int (-0x1800000/-0x800000/-0x1000000).
// conferir_traducao: a unica "leitura de memoria do C# sem par no C" e esse S16 em +0x0A (largura 2),
// falso positivo do modelo: o C le local_1e como variavel porque a escrita veio pelo ponteiro.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005AC08)]
    public static void FUN_8005ac08(uint param_1)   // param_1: int*
    {
        using var quadro = new Quadro(12);
        int iVar1;
        uint uVar2;
        int iVar3;
        short local_1e;

        iVar3 = S32(param_1);
        iVar1 = (int)FUN_80011e5c();
        if (iVar1 != 0)
        {
            FUN_800614f4(0u, 0u, 0u, quadro.Endereco);
            local_1e = S16(quadro.Endereco + 0x0A);
            FUN_8001033c((int)((short)S32(param_1 + 4 * 4)));
            if (0x2000 < local_1e)
            {
                iVar1 = (local_1e + -0x2000) >> 7;
                if (0x60 < iVar1)
                {
                    iVar1 = 0x60;
                }
                W32(0x8008D4BC, ((0x80 - iVar1) * 0x10101) + 0x2C000000);
            }
            FUN_80010b18(U32(0x80081720 + (uint)(iVar3 * 4)), 0u, 0);
            uVar2 = (uint)S32(0x800818C8);
            if (iVar3 == 0x50)
            {
                uVar2 = (uint)S32(0x80081884);
            }
            FUN_80010b18(uVar2, 0u, 0x2000);
            FUN_8001033c(-0x4000);
            FUN_800100c4(-0x1800000, 0, 0);
            if (iVar3 == 0x4E)
            {
                FUN_800100c4(-0x800000, 0, 0);
            }
            if (iVar3 == 0x50)
            {
                FUN_800100c4(-0x1000000, 0, 0);
            }
            FUN_80059394();
        }
        return;
    }
}
