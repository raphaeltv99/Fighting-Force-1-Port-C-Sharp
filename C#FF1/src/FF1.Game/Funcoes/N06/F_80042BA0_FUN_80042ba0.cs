// PS1 0x80042BA0  FUN_80042ba0
// Traduzido de: referencia/GAME/80042BA0_FUN_80042ba0.c
// Efeito de explosao/tomada de dano do objeto param_1 (words +0x04 x, +0x08 y, +0x0C z, +0x1A short contador):
//   DAT_80093dd0 == 1: toca os sons 0x93/0x84 (vol 0, tons 0x1800/0x1900) e ajusta o volume pelos valores
//   derivados de FUN_80046884 sobre (x, y, 0x1000000) em 0x80091bf4/0x80091bf0 (0xffffffb0 e 0xffffff80);
//   99 < valor < 0x82: nos quadros impares (valor & 1) solta dois estilhacos 0x367 em x +- 0x8007f31c com
//   desvio (rand & 0x3f) << 16; no quadro 0x6e toca o som 0x92 (tom 0x1200) e de 0x6e < valor atualiza o volume.
//   valor < 200: atualiza o volume, nos pares (valor & 2) solta os estilhacos com 0x8007f324, desce z em
//   short(contador)*0x30000 e incrementa o contador. Senao: para o som, converte em 0x2ed, z = 0x1000000,
//   FUN_8003b77c na entrada da tabela e decrementa 0x8009479c. Termina sempre em FUN_80029afc.
// Globais com os nomes do C: DAT_8007f31c, DAT_8007f320, DAT_8007f324, DAT_80091bf0, DAT_80091bf4,
//   DAT_80093dd0, DAT_800944b8, DAT_800944bc, DAT_800944c0, DAT_8009479c,
//   DAT_8009ec70, DAT_8009ec84 (registro+0x14), DAT_8009ec88 (passo 0x18), DAT_8009ec9c.
//   puVar3 + 10 (0xA shorts) = registro + 0x14; passo de 0xc shorts = 0x18 bytes.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80042BA0)]
    public static void FUN_80042ba0(int param_1)
    {
        uint p = unchecked((uint)param_1);
        uint puVar3 = 0x8009ec70u;
        int iVar2 = 0;
        int limite = S32(0x8009479cu);
        if (0 < limite)
        {
            do
            {
                iVar2++;
                if (S32(puVar3 + 0x14u) == param_1) break;
                puVar3 += 0x18u;
            } while (iVar2 < limite);
        }

        using var quadro = new Quadro(0x40); // C: local_30 (sp+0x20), local_20 (sp+0x30), local_1c (sp+0x34)
        int d = S32(0x80093dd0u);

        if (d == 1)
        {
            W32(0x800944b8u, FUN_80056670(0x93, 0, 0x1800));
            W32(0x800944c0u, FUN_80056670(0x84, 0, 0x1900));
            W32(quadro.Endereco + 0x20u, U32(p + 4u));
            W32(quadro.Endereco + 0x24u, U32(p + 8u));
            W32(quadro.Endereco + 0x28u, 0x1000000u);
            FUN_80046884(unchecked((int)(quadro.Endereco + 0x20u)), 0x80091bf4u, 0x80091bf0u);
            W32(0x80091bf4u, unchecked((uint)FUN_80042820(S32(0x80091bf4u), unchecked((int)0xffffffb0u))));
            W32(quadro.Endereco + 0x30u, unchecked((uint)FUN_80042820(S32(0x80091bf4u), unchecked((int)0xffffff80u))));
            FUN_800568c8(U32(0x800944b8u), S32(0x80091bf4u), S32(0x80091bf0u));
            FUN_800568c8(U32(0x800944c0u), unchecked((int)U32(quadro.Endereco + 0x30u)), S32(0x80091bf0u));
        }
        else if (99 < d)
        {
            if (d < 0x82)
            {
                if ((d & 1) != 0)
                {
                    uint uVar1 = rand();
                    FUN_80031b20(0x367,
                                 unchecked(S32(p + 4u) - S32(0x8007f31cu) + unchecked((int)(uVar1 & 0x3fu) * -0x10000)),
                                 S32(p + 8u),
                                 unchecked(S32(p + 0xcu) + S32(0x8007f320u)), 0, 0, 0);
                    uVar1 = rand();
                    FUN_80031b20(0x367,
                                 unchecked(S32(p + 4u) + S32(0x8007f31cu) + unchecked((int)(uVar1 & 0x3fu) * 0x10000)),
                                 S32(p + 8u),
                                 unchecked(S32(p + 0xcu) + S32(0x8007f320u)), 0, 0, 0);
                }
                if (d == 0x6e)
                {
                    W32(0x800944bcu, FUN_80056670(0x92, 0, 0x1200));
                }
                if (0x6e < d)
                {
                    FUN_80046884(unchecked((int)(p + 4u)), quadro.Endereco + 0x30u, quadro.Endereco + 0x34u);
                    FUN_800568c8(U32(0x800944bcu), unchecked((int)U32(quadro.Endereco + 0x30u)),
                                 unchecked((int)U32(quadro.Endereco + 0x34u)));
                }
            }
            else if (d < 200)
            {
                FUN_80046884(unchecked((int)(p + 4u)), quadro.Endereco + 0x30u, quadro.Endereco + 0x34u);
                FUN_800568c8(U32(0x800944bcu), unchecked((int)U32(quadro.Endereco + 0x30u)),
                             unchecked((int)U32(quadro.Endereco + 0x34u)));
                if ((d & 2) != 0)
                {
                    uint uVar1 = rand();
                    FUN_80031b20(0x367,
                                 unchecked(S32(p + 4u) - S32(0x8007f324u) + unchecked((int)(uVar1 & 0x3fu) * -0x10000)),
                                 S32(p + 8u),
                                 unchecked(S32(p + 0xcu) + S32(0x8007f320u)), 0, 0, 0);
                    uVar1 = rand();
                    FUN_80031b20(0x367,
                                 unchecked(S32(p + 4u) + S32(0x8007f324u) + unchecked((int)(uVar1 & 0x3fu) * 0x10000)),
                                 S32(p + 8u),
                                 unchecked(S32(p + 0xcu) + S32(0x8007f320u)), 0, 0, 0);
                }
                int queda = unchecked(unchecked(S16(p + 0x1au) * 3) << 16);
                W32(p + 0xcu, unchecked((uint)unchecked(S32(p + 0xcu) - queda)));
                W16(p + 0x1au, unchecked((ushort)(U16(p + 0x1au) + 1u)));
            }
            else
            {
                FUN_800567f8(U32(0x800944bcu));
                W32(p, 0x2edu);
                W32(p + 0xcu, 0x1000000u);
                FUN_8003b77c(unchecked((int)puVar3), 0x2ed);
                W32(0x8009479cu, unchecked(U32(0x8009479cu) - 1u));
            }
        }

        FUN_80029afc(puVar3, param_1);
    }
}
