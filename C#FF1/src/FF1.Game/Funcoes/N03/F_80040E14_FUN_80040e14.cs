// PS1 0x80040E14  FUN_80040e14
// Traduzido de: referencia/GAME/80040E14_FUN_80040e14.c
// Como FUN_80040cf4, mas para dois personagens (fontes 0x367 e cor 0x28090F0): os dois
// bits 2 de 0x800B4400 precisam estar limpos; marca 0x800B43B4 nos dois e cria o
// efeito 0x367 na posicao do segundo. Os argumentos do quad sao locais de pilha
// preenchidos por FUN_8001b9f4; o conferidor acusa [acesso] por ler a RAM do Quadro.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80040E14)]
    public static void FUN_80040e14(int param_1, int param_2)
    {
        if ((U32(0x800B4400u + (uint)(param_1 * 0x3D * 4)) & 2) == 0 && (U32(0x800B4400u + (uint)(param_2 * 0x3D * 4)) & 2) == 0)
        {
            uint uVar1 = rand();
            int iVar2 = (int)(uVar1 & 0xF) * 0x10;
            using var quadro = new Quadro(48);
            uint p28 = quadro.Endereco + 0x10;
            uint p38 = quadro.Endereco + 0x20;
            FUN_8001b9f4(param_1, (int)U32((uint)(0x8007F114 + iVar2)), p28);
            FUN_8001b9f4(param_2, (int)U32((uint)(0x8007F118 + iVar2)), p38);
            FUN_8004150c((ushort)U32((uint)(0x8007F11C + iVar2)), (int)U32(p28), (int)U32(p28 + 4), (int)U32(p28 + 8), (int)U32(p38), (int)U32(p38 + 4), (int)U32(p38 + 8), 0x2000200u, 0x28090F0u);
            W32(0x800B43B4u + (uint)(param_1 * 0xF4), U32(0x800B43B4u + (uint)(param_1 * 0xF4)) | U32((uint)(0x8007F120 + iVar2)));
            W32(0x800B43B4u + (uint)(param_2 * 0xF4), U32(0x800B43B4u + (uint)(param_2 * 0xF4)) | U32((uint)(0x8007F120 + iVar2)));
            FUN_80031b20(0x367, (int)U32(p38), (int)U32(p38 + 4), (int)U32(p38 + 8), 0, 0, 0);
        }
        return;
    }
}
