// PS1 0x80050CC8  FUN_80050cc8
// Traduzido de: referencia/GAME/80050CC8_FUN_80050cc8.c
// Varre os 4 personagens jogaveis (structs de 0xF4 bytes em 0x800B4318): zera o tratador
// (0x800B431C) de quem tem o objeto 0 nulo, rearma quem continua sem tratador com FUN_80019F00
// e, se o tratador existir (antes ou depois da chamada), atualiza com FUN_8001AEF4.
// O C usa operador virgula no ||; aqui o curto-circuito e mantido com a variavel chamar.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80050CC8)]
    public static void FUN_80050cc8()
    {
        int iVar1 = 0;
        int iVar2 = 0;
        do
        {
            if (S32(0x800B4318u + (uint)iVar2) == 0)
            {
                W32(0x800B431Cu + (uint)iVar2, 0xFFFFFFFFu);
            }
            bool chamar = U32(0x800B431Cu + (uint)iVar2) != 0xFFFFFFFFu;
            if (!chamar)
            {
                FUN_80019f00(0x800B4318u + (uint)iVar2,
                             (int)U32(0x800B3BE8u + (uint)(S16(0x800B434Cu + (uint)iVar2) * 4)),
                             0x45);
                chamar = U32(0x800B431Cu + (uint)iVar2) != 0xFFFFFFFFu;
            }
            if (chamar)
            {
                FUN_8001aef4(iVar1);
            }
            iVar1 = iVar1 + 1;
            iVar2 = iVar2 + 0xF4;
        } while (iVar1 < 4);
        return;
    }
}
