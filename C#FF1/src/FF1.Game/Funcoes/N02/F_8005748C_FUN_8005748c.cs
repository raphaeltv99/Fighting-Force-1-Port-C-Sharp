// PS1 0x8005748C  FUN_8005748c
// Traduzido de: referencia/GAME/8005748C_FUN_8005748c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// auStack_18 fica em sp+0x18 (addiu a0,sp,24 em 80057558); os campos preenchidos vao de sp+0x1C a sp+0x26.
// O 5o argumento de SetDefDrawEnv/SetDefDispEnv (0x100) viaja na pilha (sw s0,0x10(sp) antes de cada jal).
// conferir-ignora: 4 (tamanho de auStack_18[4]; os campos seguem no Quadro)
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005748C)]
    public static void FUN_8005748c()
    {
        using var quadro = new Quadro(48);   // moldura original (addiu sp,sp,-48)

        FUN_8005717c();
        VSyncCallback(0x8006467Cu);
        FUN_800675fc();
        SetDefDrawEnv(0x800B8938u, 0, 0, 0x140, 0x100);
        SetDefDrawEnv(0x800B8994u, 0x140, 0, 0x140, 0x100);
        SetDefDispEnv(0x800947A0u, 0x140, 0, 0x140, 0x100);
        SetDefDispEnv(0x800947B4u, 0, 0, 0x140, 0x100);
        W16(0x800947A8u, U16(0x80093D38u));
        W16(0x800947BCu, U16(0x80093D38u));
        W16(0x800947AAu, U16(0x80093D3Au));
        W16(0x800947BEu, U16(0x80093D3Au));
        SetBlockFill(quadro.Endereco + 0x18);
        W8(quadro.Endereco + 0x1C, (byte)0);
        W8(quadro.Endereco + 0x1D, (byte)0);
        W8(quadro.Endereco + 0x1E, (byte)0);
        W16(quadro.Endereco + 0x20, (ushort)0);
        W16(quadro.Endereco + 0x22, (ushort)0);
        W16(quadro.Endereco + 0x24, (ushort)0x280);
        W16(quadro.Endereco + 0x26, (ushort)0x100);
        SetDispMask(1);
        DrawPrim(quadro.Endereco + 0x18);
        FUN_80011d50(0xE7140u);
        FUN_80011d50(0xE5140u);
        VSync(0);
        W32(0x8008D4C4u, 0u);
        InitGeom();
        SetGeomScreen(0x100u);
        SetGeomOffset(0xA0, 0x78);
        FUN_80011c60();
        return;
    }
}
