// PS1 0x80040CF4  FUN_80040cf4
// Traduzido de: referencia/GAME/80040CF4_FUN_80040cf4.c
// Se o bit 2 de 0x800B4400 (passo 0xF4) estiver limpo, sorteia uma das 16 entradas das
// tabelas 0x8007F014..0x8007F020, junta as duas caixas de 3 palavras de FUN_8001b9f4
// num quad de FUN_8004150c (0x2000200, 0xC0C0C0) e marca 0x800B43B4 com OR.
// Os argumentos do quad sao locais de pilha preenchidos por FUN_8001b9f4; o conferidor
// acusa [acesso] porque o C# le a RAM do Quadro onde o C nomeia variaveis.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80040CF4)]
    public static void FUN_80040cf4(int param_1)
    {
        if ((U32(0x800B4400u + (uint)(param_1 * 0x3D * 4)) & 2) == 0)
        {
            uint uVar1 = rand();
            int iVar2 = (int)(uVar1 & 0xF) * 0x10;
            using var quadro = new Quadro(48);
            uint p28 = quadro.Endereco + 0x10;
            uint p38 = quadro.Endereco + 0x20;
            FUN_8001b9f4(param_1, (int)U32((uint)(0x8007F014 + iVar2)), p28);
            FUN_8001b9f4(param_1, (int)U32((uint)(0x8007F018 + iVar2)), p38);
            FUN_8004150c((ushort)U32((uint)(0x8007F01C + iVar2)), (int)U32(p28), (int)U32(p28 + 4), (int)U32(p28 + 8), (int)U32(p38), (int)U32(p38 + 4), (int)U32(p38 + 8), 0x2000200u, 0xC0C0C0u);
            W32(0x800B43B4u + (uint)(param_1 * 0xF4), U32(0x800B43B4u + (uint)(param_1 * 0xF4)) | U32((uint)(0x8007F020 + iVar2)));
        }
        return;
    }
}
