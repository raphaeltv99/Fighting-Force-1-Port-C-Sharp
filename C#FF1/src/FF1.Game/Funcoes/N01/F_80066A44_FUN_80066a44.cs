// PS1 0x80066A44  FUN_80066a44
// Traduzido de: referencia/GAME/80066A44_FUN_80066a44.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// SetDrawMode com dfe = param_1; o pacote vai para a OT de param_2 (deslocamento *4).
// Cursor OT +0xC (DrawMode); FUN_80011e40 recebe DAT_8008D4B4 + param_2*4.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80066A44)]
    public static void FUN_80066a44(uint param_1, int param_2)
    {
        int iVar1;

        iVar1 = S32(0x8008D4B0);
        W32(0x8008D4B0, S32(0x8008D4B0) + 0xC);
        SetDrawMode((uint)iVar1, 1u, 0u, (ushort)param_1, 0u);
        FUN_80011e40((uint)((param_2 * 4) + S32(0x8008D4B4)), (uint)iVar1);
        return;
    }
}
