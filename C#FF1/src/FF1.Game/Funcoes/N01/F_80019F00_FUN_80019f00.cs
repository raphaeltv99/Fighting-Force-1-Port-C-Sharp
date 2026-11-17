// PS1 0x80019F00  FUN_80019f00
// Traduzido de: referencia/GAME/80019F00_FUN_80019f00.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80019F00)]
    public static void FUN_80019f00(uint param_1, int param_2, int param_3)   // param_1: uint*
    {
        uint uVar1;
        int iVar2;

        iVar2 = (int)U32(param_1 + 3 * 4);
        if ((iVar2 != 0x119) || (U32(param_1 + 1 * 4) == 0xFFFFFFFFu))
        {
            if (((iVar2 == 0xCD) || (iVar2 == 0xCB)) && ((((int)U32(param_1 + 11 * 4)) < 0) && (iVar2 != param_3)))
            {
                W32(0x8008E4EC, 1u);
            }
            W32(param_1 + 3 * 4, param_3);
            uVar1 = U32((uint)((param_3 * 4) + param_2));
            W32(param_1 + 1 * 4, 0u);
            W16((uint)(((int)param_1) + 0x52), 0);
            W32(param_1 + 8 * 4, 0u);
            W32(param_1 + 7 * 4, 0u);
            W16(param_1 + 21 * 4, 0);
            W32(param_1, uVar1);
            // Ghidra reduz aqui a divisao por 244 (0xC10C9715, sra 2) do deslocamento
            // (param_1 - g_chars), isto e, o indice do personagem; a multiplicacao magica
            // fica como no C e o resultado e comparado sem sinal com 2.
            int iVarIndice;
            int iVarNib;
            // O C chama FUN_80052758() sem argumentos, mas no jal (80019FD8) a0 tem o indice
            // recem-dividido (sra a0, a3, 2 em 80019FA8) e a1 o nibble (andi a1, v0, 0xf em
            // 80019FCC); os dois vao explicitos.
            if ((((uint)(iVarIndice = (((int)(param_1 + 536686394 * 4)) * -0x3EF368EB) >> 2)) < 2u) &&
                ((iVarNib = (((U16(0x800B39A0 + (uint)(param_3 * 2))) >> 3) & 0xF)) != 0))
            {
                FUN_80052758(iVarIndice, (uint)iVarNib);
            }
            if ((((~(U16(0x800B39A0 + (uint)(param_3 * 2)))) & 2) != 0) && (S16(param_1 + 13 * 4) != 0x11))
            {
                FUN_80011a04(param_1);
                FUN_8001ae7c((int)param_1);
            }
        }
        return;
    }
}
