// PS1 0x80049DB0  FUN_80049db0
// Traduzido de: referencia/GAME/80049DB0_FUN_80049db0.c
// Reinicia o estado de ataque do personagem param_1: animacao 0x10D, contador 0x19,
// ponteiro de dados 0x800AEE90, zera 0xB8/0xBC, copia 0x800942E0 para 0xA8 e grava a
// fase 1/2 em 0xA4 conforme param_2. Chamado por 0x80049Fxx e pelo despacho de dano.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80049DB0)]
    public static void FUN_80049db0(int param_1, int param_2)
    {
        int iVar1 = param_1 * 0xF4;
        uint uVar2;
        FUN_8004c4d8((int)(0x800B4318u + (uint)(param_1 * 0x3D * 4)),
                     (int)U32(0x800B3BE8u + (uint)(S16(0x800B434Cu + (uint)(param_1 * 0x7A * 2)) * 4)), 0x10D);
        W16(0x800B4368u + (uint)(param_1 * 0x7A * 2), 0x19);
        W32(0x800B43B8u + (uint)iVar1, 0x800AEE90u);
        W32(0x800B43D0u + (uint)iVar1, 0);
        W32(0x800B43D4u + (uint)iVar1, 0);
        FUN_80049b78(param_1);
        W32(0x800B43C0u + (uint)iVar1, U32(0x800942E0u));
        if (param_2 == 0)
        {
            uVar2 = 2;
        }
        else
        {
            uVar2 = 1;
        }
        W32(0x800B43BCu + (uint)iVar1, uVar2);
        return;
    }
}
