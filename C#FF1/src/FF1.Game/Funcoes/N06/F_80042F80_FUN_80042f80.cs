// PS1 0x80042F80  FUN_80042f80
// Traduzido de: referencia/GAME/80042F80_FUN_80042f80.c
// Atualizacao do som/altura de uma explosao: procura a entrada da tabela 0x8009EC70, chama FUN_80029afc,
// desce z (+0x0C) em 0x800000 e, ao cruzar -0x39000000, ajusta o tom do som 0x800944b8 para 0x17F0 e o de
// 0x800944c0 para 0x18C0 (ou, em -0x21000000, 0x17E0/0x1880). Recalcula o volume por FUN_80046884 e
// FUN_80042820 (0xffffffb0 e 0xffffffd0), atualiza os dois canais com FUN_800568c8, repete a busca na
// tabela e chama FUN_80029afc; se z < -0x45000000 vira tipo 0x37 e para os dois sons.
// Globais com os nomes do C: DAT_800944b8, DAT_800944c0, DAT_8009479c,
//   DAT_8009ec70, DAT_8009ec84 (registro+0x14), DAT_8009ec88 (passo 0x18), DAT_8009ec9c, DAT_8009eca0.
//   puVar2 + 10 (0xA shorts) = registro + 0x14; passo de 0xc shorts = 0x18 bytes;
//   param_1[3] (indice 0x3) = +0x0C e local_1c[5] (0x5 words) = sp+0x14.
//   // C: goto LAB_80043044 (0x80043044) quando z nao esta em -0x21000000.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80042F80)]
    public static void FUN_80042f80(int param_1)
    {
        uint p = unchecked((uint)param_1);
        uint puVar2 = 0x8009ec70u;
        int iVar1 = 0;
        int limite = S32(0x8009479cu);
        if (0 < limite)
        {
            do
            {
                iVar1++;
                if (S32(puVar2 + 0x14u) == param_1) break;
                puVar2 += 0x18u;
            } while (iVar1 < limite);
        }
        FUN_80029afc(puVar2, param_1);

        iVar1 = S32(p + 0xcu);
        W32(p + 0xcu, unchecked((uint)unchecked(iVar1 + -0x800000)));
        int uVar3;
        if (unchecked(iVar1 + -0x800000) == unchecked((int)0xc7000000u))
        {
            FUN_80056840(U32(0x800944b8u), 0x17f0);
            uVar3 = 0x18c0;
        }
        else
        {
            if (S32(p + 0xcu) != unchecked((int)0xdf000000u))
            {
                goto lab43044;
            }
            FUN_80056840(U32(0x800944b8u), 0x17e0);
            uVar3 = 0x1880;
        }
        FUN_80056840(U32(0x800944c0u), uVar3);

    lab43044:
        using var quadro = new Quadro(0x30); // C: local_20 (sp+0x10) e local_1c[0] (sp+0x14)
        FUN_80046884(unchecked((int)(p + 4u)), quadro.Endereco + 0x10u, quadro.Endereco + 0x14u);
        int local20 = unchecked((int)U32(quadro.Endereco + 0x10u));
        local20 = FUN_80042820(local20, unchecked((int)0xffffffb0u));
        W32(quadro.Endereco + 0x10u, unchecked((uint)local20));
        FUN_800568c8(U32(0x800944b8u), local20, unchecked((int)U32(quadro.Endereco + 0x14u)));
        local20 = FUN_80042820(local20, unchecked((int)0xffffffd0u));
        W32(quadro.Endereco + 0x10u, unchecked((uint)local20));
        FUN_800568c8(U32(0x800944c0u), local20, unchecked((int)U32(quadro.Endereco + 0x14u)));

        puVar2 = 0x8009ec70u;
        iVar1 = 0;
        limite = S32(0x8009479cu);
        if (0 < limite)
        {
            do
            {
                iVar1++;
                if (S32(puVar2 + 0x14u) == param_1) break;
                puVar2 += 0x18u;
            } while (iVar1 < limite);
        }
        FUN_80029afc(puVar2, param_1);

        if (S32(p + 0xcu) < unchecked((int)0xbb000000u))
        {
            W32(p, 0x37u);
            FUN_800567f8(U32(0x800944b8u));
            FUN_800567f8(U32(0x800944c0u));
        }
    }
}
