// PS1 0x8002EFDC  FUN_8002efdc
// Traduzido de: referencia/GAME/8002EFDC_FUN_8002efdc.c
// Espalhador de queda: no primeiro quadro toca o som 6 (tom 0x1800) em +0x1E; depois atualiza volume por
// FUN_80046884/FUN_800568c8/FUN_80056840. Mira FUN_8001614c limitada a +-0x2000, gravidade 0x800941A0
// (clamp -0xA80000), giro pelas tabelas de seno/cosseno. Com gravidade < 0x300 gera o inimigo 0x2F
// (som 199), grava o indice em +0x22, incrementa 0x80093DBC e zera 0x80093DD9.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002EFDC)]
    public static void FUN_8002efdc(int param_1)
    {
        using var quadro = new Quadro(0x28);
        uint p20 = quadro.Endereco + 0x20;
        uint p24 = quadro.Endereco + 0x24;

        ushort uVar1 = U16((uint)(param_1 + 0x10));
        ushort uVar2 = U16((uint)(param_1 + 0x12));
        ushort uVar3 = U16((uint)(param_1 + 0x14));
        if (S16((uint)(param_1 + 0x1E)) == 0)
        {
            short som = unchecked((short)FUN_80056670(6, 0xFF, 0x1800));
            W16((uint)(param_1 + 0x1E), unchecked((ushort)(som + 1)));
        }
        else
        {
            FUN_80046884(param_1 + 4, p20, p24);
            FUN_800568c8(unchecked((uint)((int)S16((uint)(param_1 + 0x1E)) + -1)), S32(p20), S32(p24));
            FUN_80056840(unchecked((uint)((int)S16((uint)(param_1 + 0x1E)) + -1)),
                         0x1800 - (S32(0x800941A0u) >> 2));
        }
        int iVar5 = FUN_8001614c(S16((uint)(param_1 + 6)), S16((uint)(param_1 + 0xE)),
                                 S16((uint)(param_1 + 0x16)), S16((uint)(param_1 + 0x18))) - (int)uVar1;
        short sVar4 = unchecked((short)iVar5);
        int iVar6 = unchecked(iVar5 * 0x10000);
        if (0x2000 < (iVar6 >> 0x10))
        {
            sVar4 = 0x2000;
            iVar6 = 0x20000000;
        }
        if ((iVar6 >> 0x10) < -0x2000)
        {
            sVar4 = -0x2000;
        }
        iVar5 = (int)uVar3 - (((short)uVar3 + sVar4) >> 4);
        uint uVar10 = unchecked(uVar1 - (uint)unchecked((iVar5 * 0x10000) >> 0x14));
        int alt = S32(0x800941A0u);
        int idx = unchecked((((short)S32((uint)(param_1 + 0x20)) + S32(0x80093DD0u)) * 0x20) & 0xFE0);
        iVar6 = unchecked(alt * -0x4400 + ((S16(0x800802D0u + (uint)idx) * alt) >> 4));
        W32((uint)(param_1 + 8), unchecked((uint)iVar6));
        if (-0xa80000 < iVar6)
        {
            W32((uint)(param_1 + 8), 0xFF580000u); // C: param_1[2] = -0xa80000;
        }
        iVar6 = unchecked((alt + -0x400) * 2);
        if (0x400 < unchecked(alt + -0x400))
        {
            iVar6 = 0x800;
        }
        uint uVar8 = unchecked((uint)(uVar2 + ((iVar6 - (short)uVar2) >> 5)));
        iVar6 = unchecked((int)((uint)U16(0x800802D0u + unchecked(((uVar8 >> 1) & 0xFFEu))) << 0x10) >> 0x18);
        uint uVar9 = unchecked((uVar10 >> 4) & 0xFFEu);
        int seno = S16(0x800802D0u + uVar9);
        int coss = S16(0x800806D0u + uVar9);
        W32((uint)(param_1 + 4), unchecked((uint)(S32((uint)(param_1 + 4)) + iVar6 * seno)));
        W32((uint)(param_1 + 0xC), unchecked((uint)(S32((uint)(param_1 + 0xC)) - iVar6 * coss))); // C: param_1[3] = param_1[3] - iVar6 * ...;
        W16((uint)(param_1 + 0x10), (ushort)uVar10);
        W16((uint)(param_1 + 0x12), (ushort)uVar8);
        W16((uint)(param_1 + 0x14), unchecked((ushort)iVar5));
        if (alt < 0x300)
        {
            W32((uint)param_1, unchecked((uint)(S32((uint)param_1) + 1)));
            FUN_80056670(199, 0xFF, 0x1800);
            ushort angulo = unchecked((ushort)(((((uint)U16((uint)(param_1 + 0x10)) << 0x10) >> 0x15) - 0x200u) & 0x7FFu));
            int uVar7 = make_baddie(0x2F, unchecked((uint)S32((uint)(param_1 + 4))),
                                    unchecked((uint)S32((uint)(param_1 + 0xC))), angulo, 0, 0, 0);
            FUN_80049db0(uVar7, 1);
            FUN_8001aef4(uVar7);
            W16((uint)(param_1 + 0x22), unchecked((ushort)uVar7));
            W32(0x80093DBCu, unchecked((uint)(S32(0x80093DBCu) + 1)));
            W8(0x80093DD9u, 0);
        }
    }
}
