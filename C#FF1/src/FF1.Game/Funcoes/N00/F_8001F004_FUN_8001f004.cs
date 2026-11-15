// PS1 0x8001F004  FUN_8001f004
// Traduzido de: referencia/GAME/8001F004_FUN_8001f004.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001F004)]
    public static void FUN_8001f004(int param_1, uint param_2)   // param_2: int*
    {
        using var quadro = new Quadro(12);   // locais com endereço: local_18 +0x0, local_14 +0x4, local_10 +0x8
        uint uVar1;
        int iVar2;

        iVar2 = S32(param_2);
        uVar1 = U32(0x8009EC84 + (uint)((param_1 * 6) * 4));
        if ((iVar2 != 0x11) && (iVar2 != 0x33))
        {
            if ((4u < ((uint)iVar2 - 0x1F3u)) && (iVar2 != 0x1F8))
            {
                W16(0x8009EC80 + (uint)((param_1 * 0xC) * 2), (ushort)0xFFFF);
            }
            W32(quadro.Endereco, S32(param_2 + 1 * 4));
            W32(quadro.Endereco + 0x4, S32(param_2 + 2 * 4));
            W32(quadro.Endereco + 0x8, S32(param_2 + 3 * 4));
            Despacho.Chamar(U32(0x80094040 + (uint)(((short)(U16(0x8009EC7C + (uint)((param_1 * 0xC) * 2)))) * 4)), 0x8009EC70 + (uint)((param_1 * 0xC) * 2), uVar1, quadro.Endereco, 0u);
            // &DAT_8009ec70 + param_1 * 0xc: o global não está no cabeçalho; o assembly soma param_1 * 24
            // (sll 1, addu, sll 3): elemento de 2 bytes, como os vizinhos 8009ec7c/8009ec80 (undefined2).
        }
        return;
    }
}
