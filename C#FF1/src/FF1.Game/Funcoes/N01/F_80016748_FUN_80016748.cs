// PS1 0x80016748  FUN_80016748
// Traduzido de: referencia/GAME/80016748_FUN_80016748.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80016748)]
    public static int FUN_80016748(int param_1, int param_2, int param_3, int param_4, ushort param_5)
    {
        ushort uVar1;
        int iVar2;

        // O assembly repassa a0..a3 intactos no jal e copia o 5º argumento da pilha
        // (lw v0,0x38(sp); sw v0,0x10(sp)), então o C sem parâmetros perdeu a assinatura.
        // O cálculo do índice usa base 0x8009A3C8 + i*36 (sll 3, addu, sll 2) e escreve em
        // +0x18, +0x20 e +0x22; DAT_8009A3E0 é undefined2 (0x12 elementos = 36 bytes) e
        // DAT_8009A3E8/EA são undefined1 (0x24 bytes = o mesmo passo 36).
        iVar2 = FUN_800167c4(param_1, param_2, param_3, param_4, param_5);
        uVar1 = (ushort)rand();
        W16(0x8009A3E0 + (uint)(iVar2 * 0x12 * 2), (ushort)((uVar1 & 0xF) + 0x32));
        uVar1 = (ushort)rand();
        W16(0x8009A3E8 + (uint)(iVar2 * 0x24), (ushort)((uVar1 & 0xF) + 0x3C));
        W16(0x8009A3EA + (uint)(iVar2 * 0x24), 1);
        return iVar2;
    }
}
