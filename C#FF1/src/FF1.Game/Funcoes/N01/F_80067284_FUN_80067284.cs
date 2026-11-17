// PS1 0x80067284  FUN_80067284
// Traduzido de: referencia/GAME/80067284_FUN_80067284.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Escalas confirmadas no assembly: 0x800B8938 + indice*0x5C (PutDrawEnv, indice =
// DAT_8008D4C4 & 1) e 0x800947A0 + indice*0x14 (PutDispEnv); 0x800947A8/0x800947AA
// recebem U16 e sao indexados a 0x14 bytes por indice (0x80093D38/3A com lhu).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80067284)]
    public static void FUN_80067284()
    {
        uint uVar1;

        DrawSync(0);
        VSync(2);
        uVar1 = (uint)(S32(0x8008D4C4) & 1);
        W16(0x800947A8 + (uVar1 * 0xAu) * 2, U16(0x80093D38));
        W16(0x800947AA + (uVar1 * 0xAu) * 2, U16(0x80093D3A));
        PutDrawEnv(0x800B8938 + uVar1 * 0x5Cu);
        PutDispEnv(0x800947A0 + (uint)((S32(0x8008D4C4) & 1) * 0x14));
        FUN_80064684();
        FUN_80011d50((uint)S32(0x8008D4B4));
        return;
    }
}
