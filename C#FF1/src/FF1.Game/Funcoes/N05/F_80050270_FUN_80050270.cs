// PS1 0x80050270  FUN_80050270
// Traduzido de: referencia/GAME/80050270_FUN_80050270.c
// Tela de escolha de personagem: avanca o angulo 0x80092800 (passo 0x20, mascara 0x7FF) e enche a
// paleta de 4 colunas em 0x8007F81C..0x8007F827 com seno (tabela 0x800802D0) >> 0xB. Chama
// find_player_pads e guarda njpad em 0x800940B0. Sem pad -> FUN_8004f4f8(0x62). Com pad: desenha o
// titulo (FUN_80061c68/FUN_80061adc) e a lista de nomes de 0x80094600 (indice (njpad != 1)) com
// FUN_8005efb8/FUN_80062c0c, o aviso CHEAT_MODE piscando (0x80093D68, timer 0x80092774/0x80092778),
// le cada pad por FUN_8005f5ac e trata esquerda/direita (0x10/0x40) e confirmar/voltar
// (0x4000/0x1000 -> longjmp 0x80094298). Ao confirmar, escolhe PTR_FUN_800927ec (0x80050798 ou
// FUN_80050d98) e reinicia por FUN_8004fa10/FUN_8004f980.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80050270)]
    public static void FUN_80050270()
    {
        using var quadro = new Quadro(0x10);
        uint local_58 = quadro.Endereco;       // C: local_58
        int idx = S32(0x80092800u);
        byte b0 = unchecked((byte)(S16(0x800802D0u + unchecked((uint)(idx * 2))) >> 0xB));
        byte b1 = unchecked((byte)(S16(0x800802D0u + unchecked((uint)(((idx + 0x200) & 0x7FF) * 2))) >> 0xB));
        byte b2 = unchecked((byte)(S16(0x800802D0u + unchecked((uint)(((idx + 0x400) & 0x7FF) * 2))) >> 0xB));
        uint uVar1 = (uint)((idx + 0x600) & 0x7FF);
        byte b3 = unchecked((byte)(S16(0x800802D0u + uVar1 * 2u) >> 0xB));
        W8(0x8007F81Cu, b0); // C: DAT_8007f81c = (char)((short)(&DAT_800802d0)[DAT_80092800] >> 0xb)
        W8(0x8007F81Fu, b1); // C: DAT_8007f81f = ... [DAT_80092800 + 0x200 & 0x7ff] >> 0xb
        W8(0x8007F825u, b2); // C: DAT_8007f825 = ... [DAT_80092800 + 0x400 & 0x7ff] >> 0xb
        W8(0x8007F822u, b3); // C: DAT_8007f822 = ... [uVar1 & 0x7ff] >> 0xb
        W32(0x80092784u, 0u);
        W32(0x80092800u, unchecked((uint)((idx + 0x20) & 0x7FF)));
        W8(0x8007F81Du, b0);
        W8(0x8007F81Eu, b0);
        W8(0x8007F820u, b1);
        W8(0x8007F821u, b1);
        W8(0x8007F823u, b3);
        W8(0x8007F824u, b3);
        W8(0x8007F826u, b2);
        W8(0x8007F827u, b2);
        find_player_pads();
        W32(0x800940B0u, U32(Enderecos.njpad)); // C: DAT_800940b0 = njpad
        if (U32(Enderecos.njpad) == 0)
        {
            FUN_8004f4f8(0x62);
            return;
        }
        FUN_80061c68(0x60, 0x10);
        FUN_80061adc(U32(0x80094698u), 0xD6); // C: FUN_80061adc(txt_chooseselback,0xd6)
        uVar1 = (uint)(S32(0x800940B0u) != 1 ? 1 : 0);
        W32(0x8007F804u, U32(0x8007F80Cu)); // C: DAT_8007f804 = DAT_8007f80c
        W32(0x8007F808u, U32(0x8007F810u)); // C: DAT_8007f808 = DAT_8007f810
        int iVar4 = S32(0x8007F804u + uVar1 * 4u);
        int iVar9 = 0;
        if (0 < iVar4)
        {
            uint lista = 0x80094600u + uVar1 * 0x10u; // C: puVar7 = &DAT_80094600 + uVar1 * 4
            iVar4 = iVar4 * -10 + 0x8A;
            do
            {
                int iVar2 = FUN_8005efb8(U32(lista));
                uint a3 = S32(0x80092730u) == iVar9 ? 0x8007F81Cu : 0x80092804u; // C: &DAT_8007f81c / &DAT_80092804
                FUN_80062c0c(U32(lista), 0xA0 - (iVar2 >> 1), unchecked((uint)iVar4), a3);
                iVar9 = iVar9 + 1;
                lista = lista + 4u;
                iVar4 = iVar4 + 0x14;
            } while (iVar9 < S32(0x8007F804u + uVar1 * 4u));
        }
        if (S32(0x80092774u) + 0x3C < S32(0x80093DD0u) || S32(0x80092778u) + 0x3C < S32(0x80093DD0u))
        {
            W32(0x80092778u, U32(0x80093DD0u));
            W32(0x80092774u, U32(0x80093DD0u));
            W32(0x80093D68u, U32(0x80093D68u) ^ 2u); // C: DAT_80093d68 = DAT_80093d68 ^ 2
        }
        if ((U32(0x80093D68u) & 2u) != 0)
        {
            iVar4 = FUN_8005efb8(0x80092810u); // C: FUN_8005efb8(s_CHEAT_MODE_80092810)
            FUN_80061b7c(0x80092810u, 0xA0 - (iVar4 >> 1), 200);
        }
        iVar4 = 0;
        if (0 < S32(0x800940B0u))
        {
            iVar9 = 0;
            do
            {
                W32(0x800927A0u, unchecked((uint)FUN_8005f5ac(S32(0x80094288u + (uint)iVar9)))); // C: *(undefined4 *)((int)&pad_ids + iVar9)
                uint uVar2 = U32(0x800927A0u);
                uint bits = (uVar2 ^ U32(0x80092790u + (uint)iVar9)) & uVar2; // C: *puVar8 = (DAT_800927a0 ^ *(uint *)((int)&DAT_80092790 + iVar9)) & DAT_800927a0
                W32(0x80092798u + unchecked((uint)iVar4) * 4u, bits);       // C: *puVar8
                W32(0x80092790u + (uint)iVar9, uVar2);
                if ((bits & 0x10u) != 0)
                {
                    FUN_8004f468();
                    W32(0x80092730u, U32(0x80092730u) - 1u);
                    if (S32(0x80092730u) < 0)
                    {
                        W32(0x80092730u, U32(0x8007F804u + uVar1 * 4u) - 1u);
                    }
                }
                if ((bits & 0x40u) != 0)
                {
                    FUN_8004f468();
                    W32(0x80092730u, U32(0x80092730u) + 1u);
                    if (unchecked((int)(U32(0x8007F804u + uVar1 * 4u) - 1u)) < S32(0x80092730u))
                    {
                        W32(0x80092730u, 0u);
                    }
                }
                uint uVar3 = bits & 0x4000u;
                if ((bits & 0x1000u) != 0)
                {
                    // C: uVar3 = longjmp(&DAT_80094298, 0); (nao retorna)
                    throw new SaltoLongoException(0x80094298, 0);
                }
                if (uVar3 != 0)
                {
                    if (S32(0x80092730u) == 0 && iVar4 == 0)
                    {
                        FUN_8004f490();
                        W32(0x80092784u, 1u);
                        W32(0x80093D5Cu, 0u);
                    }
                    else if (uVar1 == 1 && S32(0x80092730u) == 1)
                    {
                        FUN_8004f490();
                        W32(0x80092784u, 2u);
                        W32(0x80093D5Cu, 1u);
                    }
                    else
                    {
                        if ((uVar1 == 0 && S32(0x80092730u) == 1) || (uVar1 == 1 && S32(0x80092730u) == 2))
                        {
                            W32(local_58, U32(0x8009281Cu));
                            W32(local_58 + 4u, U32(0x80092820u));
                            W32(local_58 + 8u, U32(0x80092824u));
                            FUN_8004f490();
                            W32(0x800927ECu, 0x80050D98u); // C: PTR_FUN_800927ec = FUN_80050d98
                            FUN_8004f980(local_58, 0, 0x4000);
                        }
                        goto LAB_80050754;
                    }
                    W32(0x800927ECu, 0x80050798u); // C: PTR_FUN_800927ec = &LAB_80050798
                    W32(0x8009272Cu, 0u);
                    FUN_8004fa10();
                }
            LAB_80050754:
                iVar4 = iVar4 + 1;
                iVar9 = iVar9 + 4;
            } while (iVar4 < S32(0x800940B0u));
        }
    }
}
