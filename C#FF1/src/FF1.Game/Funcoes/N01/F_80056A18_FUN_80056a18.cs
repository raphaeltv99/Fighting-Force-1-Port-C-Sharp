// PS1 0x80056A18  FUN_80056a18
// Traduzido de: referencia/GAME/80056A18_FUN_80056a18.c
// local_20..local_10 viram um quadro de 0x14 bytes na pilha emulada (endereços passados a
// SpuSetReverbModeParam): local_20 +0x0, local_1c +0x4, local_18 +0x8, local_16 +0xA,
// local_14 +0xC, local_10 +0x10.
// puVar1 aponta para uma das tabelas em 0x8007FFD0/0x8007FFE8/0x80080000/0x80080018 e os campos
// puVar1[1]..[5] são os words +4..+20 dessa tabela.
// g_level é comparado como unsigned (g_level - 1U < 2), por isso U32 -> as subtrações ficam em uint.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80056A18)]
    public static void FUN_80056a18()
    {
        using var quadro = new Quadro(0x14);   // local_20
        uint puVar1;

        W32(0x80093558, 1);
        if ((((U32(Enderecos.g_level) - 1u < 2u) || (U32(Enderecos.g_level) == 3u)) ||
             (U32(Enderecos.g_level) == 7u)) ||
            ((U32(Enderecos.g_level) - 10u < 2u) || (U32(Enderecos.g_level) == 0x11u)))
        {
            puVar1 = 0x8007FFE8u;
        }
        else if ((U32(Enderecos.g_level) == 0x10u) ||
                 ((U32(Enderecos.g_level) == 0x15u || (U32(Enderecos.g_level) == 0x18u))))
        {
            puVar1 = 0x80080000u;
        }
        else if ((U32(Enderecos.g_level) - 0xCu < 2u) || (U32(Enderecos.g_level) - 0x16u < 2u))
        {
            puVar1 = 0x80080018u;
        }
        else
        {
            puVar1 = 0x8007FFD0u;
        }
        W32(quadro.Endereco, 0x19);
        W32(quadro.Endereco + 0x4, (uint)S32(puVar1 + 3 * 4));
        W32(quadro.Endereco + 0xC, (uint)S32(puVar1 + 4 * 4));
        W32(quadro.Endereco + 0x10, (uint)S32(puVar1 + 5 * 4));
        SpuSetReverbModeParam(quadro.Endereco);
        W32(quadro.Endereco, 6);
        W16(quadro.Endereco + 0x8, (ushort)S32(puVar1 + 1 * 4));
        W16(quadro.Endereco + 0xA, (ushort)S32(puVar1 + 2 * 4));
        SpuSetReverbModeParam(quadro.Endereco);
        SpuReserveReverbWorkArea(S32(puVar1));
        SpuSetReverb(S32(puVar1));
        SpuSetReverbVoice((uint)S32(puVar1), 0xFFFFFFu);
        if (U32(Enderecos.g_level) == 0x11u)
        {
            FUN_80056ba0();
        }
        return;
    }
}
