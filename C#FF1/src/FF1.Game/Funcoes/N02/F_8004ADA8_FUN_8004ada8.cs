// PS1 0x8004ADA8  FUN_8004ada8
// Traduzido de: referencia/GAME/8004ADA8_FUN_8004ada8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Os blocos de personagem têm 0xF4 bytes (0x3d * 4); assembly 8004ADAC-8004ADF8 monta
// 0x800B4318 + param * 0xF4, o mesmo que o * 0x3d/0x7a do C com paso 4/2.
namespace FF1.Game;

public static partial class Jogo
{
    // conferir-ignora: 3 (tamanho de local_24[3])
    [Ps1(0x8004ADA8)]
    public static void FUN_8004ada8(int param_1, int param_2)
    {
        using var quadro = new Quadro(56);   // local_28 em sp+0x10, local_24 em sp+0x14
        short sVar1;
        int iVar2;
        int iVar3;

        if (((S8(0x800B4391 + (uint)(param_2 * 0xF4)) != 0x01) && (S8(0x800B4391 + (uint)(param_1 * 0xF4)) != 0x02))
            && (S32(0x800B4324 + (uint)((param_2 * 0x3D) * 4)) != 0xAC) && (S32(0x800B4324 + (uint)((param_2 * 0x3D) * 4)) != 0x4D))
        {
            sVar1 = S16(0x800944E0 + (uint)((int)S16(0x800B434C + (uint)((param_1 * 0x7A) * 2)) * 2));
            W16(0x800B4350 + (uint)((param_2 * 0x7A) * 2), (short)(U16(0x800B4350 + (uint)((param_1 * 0x7A) * 2)) ^ 0x400));
            iVar2 = S32(0x800B4340 + (uint)((param_1 * 0x3D) * 4)) +
                    (int)sVar1 * (int)S16(0x800802D0u + (uint)((int)S16(0x800B4350 + (uint)((param_1 * 0x7A) * 2)) * 2));
            iVar3 = S32(0x800B4348 + (uint)((param_1 * 0x3D) * 4)) -
                    (int)sVar1 * (int)S16(0x800806D0u + (uint)((int)S16(0x800B4350 + (uint)((param_1 * 0x7A) * 2)) * 2));
            W32(quadro.Endereco + 0x10, (uint)iVar2);
            W32(quadro.Endereco + 0x14, (uint)iVar3);
            FUN_8001a4d0((int)(Enderecos.g_chars + (uint)((param_2 * 0x3D) * 4)), quadro.Endereco + 0x10, quadro.Endereco + 0x14);
            if ((S32(quadro.Endereco + 0x10) == iVar2) && (S32(quadro.Endereco + 0x14) == iVar3))
            {
                W32(0x800B4340 + (uint)((param_2 * 0x3D) * 4), (uint)S32(quadro.Endereco + 0x10));
                W32(0x800B4348 + (uint)((param_2 * 0x3D) * 4), (uint)S32(quadro.Endereco + 0x14));
            }
            else
            {
                W8(0x800B4390 + (uint)(param_2 * 0xF4), (byte)0xFF);
                W8(0x800B4392 + (uint)(param_1 * 0xF4), (byte)0xFF);
            }
        }
        return;
    }
}
