// PS1 0x800450F8  FUN_800450f8
// Traduzido de: referencia/GAME/800450F8_FUN_800450f8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// FUN_80044d88 (0x80044D88) é vazia ("void FUN_80044d88(void) { return; }"): o original lhe passa
// (0x800B9F40 + i*8, buffer da pilha), mas o porte não tem parâmetros, então só o laço de 32
// chamadas é preservado (asm 80045158-8004517C).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800450F8)]
    public static void FUN_800450f8(int param_1)
    {
        using var quadro = new Quadro(16);   // locais com endereço: auStack_38 +0x0
        uint puVar1;   // ushort*
        int iVar2;
        int local_28;

        FUN_80010040();
        local_28 = (int)(S16((uint)(param_1 + 0xE)));
        FUN_800100c4(-S32(0x8008D4A4), -S32(0x8008D4A8), -S32(0x8008D4AC));
        FUN_800120bc((uint)((int)(S16((uint)(param_1 + 6)))), (int)(S16((uint)(param_1 + 0xA))), (uint)local_28, quadro.Endereco);
        iVar2 = 0;
        puVar1 = 0x800B9F40u;
        do
        {
            FUN_80044d88();
            iVar2 = iVar2 + 1;
            puVar1 = puVar1 + 4 * 2;
        } while (iVar2 < 0x20);
        FUN_80010028();
        return;
    }
}
