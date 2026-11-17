// PS1 0x80054398  FUN_80054398
// Traduzido de: referencia/GAME/80054398_FUN_80054398.c
// Se 0x80093DD0 < 0x800B43C8 (tempo do personagem) e nao ha acao pendente, chama FUN_80019f00
// com o 3o argumento = retorno de FUN_8004c9b0: MIPS 0x80054400 (delay slot do beq) faz
// "addu a2, v0, zero"; o C do Ghidra omite o argumento.
// Senao escolhe a animacao pela animacao base (FUN_8004c9b0): 0xFD -> 0x96, caso contrario
// 0x95 | (rand() & 2).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80054398)]
    public static void FUN_80054398(int param_1)
    {
        int iVar1;
        uint uVar2;
        uint puVar3 = 0x800B4318u + (uint)(param_1 * 0xF4);
        uint uVar4 = U32(0x800B3BE8u + (uint)(S16(0x800B434Cu + (uint)(param_1 * 0x7A * 2)) * 4));
        iVar1 = FUN_8004c9b0((int)puVar3);
        if (S32(0x80093DD0u) < S32(0x800B43C8u + (uint)(param_1 * 0x3D * 4)))
        {
            if (S32(0x800B431Cu + (uint)(param_1 * 0x3D * 4)) == -1)
            {
                FUN_80019f00(puVar3, (int)uVar4, iVar1);
            }
        }
        else
        {
            if (iVar1 == 0xFD)
            {
                uVar2 = 0x96;
            }
            else
            {
                uVar2 = (uint)rand();   // o C mostra rand(puVar3); o a0 e morto (sem carga no asm)
                uVar2 = uVar2 & 2 | 0x95;
            }
            FUN_8004c4d8((int)puVar3, (int)uVar4, (int)uVar2);
        }
        return;
    }
}
