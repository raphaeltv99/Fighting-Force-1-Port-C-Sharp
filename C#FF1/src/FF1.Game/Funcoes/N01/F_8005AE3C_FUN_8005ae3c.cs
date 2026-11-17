// PS1 0x8005AE3C  FUN_8005ae3c
// Traduzido de: referencia/GAME/8005AE3C_FUN_8005ae3c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// auStack_20[8] em sp+0x10, local_18 (sp+0x18) + local_14 (sp+0x1C) formam a estrutura que
// FUN_800120bc preenche via param_4[0..3]; vai inteira para o Quadro(0x20) (05_TRADUTOR, seção 7).
// O conferir_traducao acusa leitura/escrita do C# sem par nessas 3 posições porque o C as vê como
// variáveis (local_18/local_14) e não modela o alias escrito pela função chamada; o acesso é fiel
// ao assembly (sw em sp+0x18/sp+0x1C dentro de FUN_800120bc).
// o C# de FUN_80012594 declara 2 parâmetros, então o terceiro (a2 = 0x88) não é passado.
// O C omite os argumentos de FUN_8001033c/800104a0/800101cc; o assembly carrega a0
// com o short correspondente antes de cada jal (8005AE54/8005AE90/8005AEA8).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005AE3C)]
    public static void FUN_8005ae3c(uint param_1)   // param_1: int*
    {
        using var quadro = new Quadro(0x20);
        uint buf = quadro.Endereco;
        uint uVar1;
        int iVar2;
        int iVar3;
        short sVar4;

        iVar3 = S32(param_1);
        if ((sVar4 = S16(param_1 + 4 * 4)) != 0)
        {
            FUN_8001033c(sVar4);
        }
        FUN_80010b18((uint)S32(0x800818C8), 0u, 0x2000);
        FUN_800100c4(0, 0x280000, 0);
        if ((sVar4 = S16(param_1 + 5 * 4)) != 0)
        {
            FUN_800104a0(sVar4);
        }
        if ((sVar4 = S16((uint)(((int)param_1) + 0x12))) != 0)
        {
            FUN_800101cc(sVar4);
        }
        FUN_80010b18(U32(0x80081720 + (uint)(S32(param_1) * 4)), 0u, 0);
        if ((S16((uint)(((int)param_1) + 0x1E))) != 0)
        {
            uVar1 = (uint)(S32(0x80093DD0) & 0xF);
            if (uVar1 < 4u)
            {
                iVar2 = 0x80;
            }
            else if (uVar1 < 0xCu)
            {
                iVar2 = (int)(((uVar1 - 4u) * 0xFFFFFFF0u) + 0x80u);
            }
            else
            {
                iVar2 = 0;
            }
            iVar2 = (iVar2 * 0x10101) + 0x2C000000;
            if (iVar3 == 0x5E)
            {
                FUN_800120bc(0x50u, 0x24, 0xFFFFFE88u, quadro.Endereco + 0x10);
                if (S32(quadro.Endereco + 0x1C) == 0)
                {
                    W32(quadro.Endereco + 0x18, S32(quadro.Endereco + 0x18) + -0x20);
                    W32(quadro.Endereco + 0x1C, 0x280);
                    W32(0x8008D4BC, (uint)iVar2);
                    FUN_80012594(quadro.Endereco + 0x10, (int)S16(0x8009AD4C));
                }
                FUN_800120bc(0xFFFFFFB0u, 0x24, 0xFFFFFE88u, quadro.Endereco + 0x10);
                if (S32(quadro.Endereco + 0x1C) == 0)
                {
                    W32(quadro.Endereco + 0x18, S32(quadro.Endereco + 0x18) + -0x20);
                    W32(quadro.Endereco + 0x1C, 0x280);
                    W32(0x8008D4BC, (uint)iVar2);
                    FUN_80012594(quadro.Endereco + 0x10, (int)S16(0x8009AD4C));
                }
                FUN_800120bc(0x80u, 0x24, 0x180u, quadro.Endereco + 0x10);
                if (S32(quadro.Endereco + 0x1C) == 0)
                {
                    W32(quadro.Endereco + 0x18, S32(quadro.Endereco + 0x18) + -0x20);
                    W32(quadro.Endereco + 0x1C, 0x280);
                    W32(0x8008D4BC, (uint)iVar2);
                    FUN_80012594(quadro.Endereco + 0x10, (int)S16(0x8009AD4C));
                }
                FUN_800120bc(0xFFFFFF80u, 0x24, 0x180u, quadro.Endereco + 0x10);
                if (S32(quadro.Endereco + 0x1C) == 0)
                {
                    W32(quadro.Endereco + 0x18, S32(quadro.Endereco + 0x18) + -0x20);
                    W32(quadro.Endereco + 0x1C, 0x280);
                    W32(0x8008D4BC, (uint)iVar2);
                    FUN_80012594(quadro.Endereco + 0x10, (int)S16(0x8009AD4C));
                }
            }
            FUN_800120bc(0x8Cu, 0x44, 0xFFFFFF50u, quadro.Endereco + 0x10);
            if (S32(quadro.Endereco + 0x1C) == 0)
            {
                W32(quadro.Endereco + 0x18, S32(quadro.Endereco + 0x18) + -0x30);
                W32(quadro.Endereco + 0x1C, 0x280);
                W32(0x8008D4BC, (uint)iVar2);
                FUN_80012594(quadro.Endereco + 0x10, (int)S16(0x8009AD4C));
            }
            FUN_800120bc(0xFFFFFF74u, 0x44, 0xFFFFFF50u, quadro.Endereco + 0x10);
            if (S32(quadro.Endereco + 0x1C) == 0)
            {
                W32(quadro.Endereco + 0x18, S32(quadro.Endereco + 0x18) + -0x30);
                W32(quadro.Endereco + 0x1C, 0x280);
                W32(0x8008D4BC, (uint)iVar2);
                FUN_80012594(quadro.Endereco + 0x10, (int)S16(0x8009AD4C));
            }
        }
        return;
    }
}
