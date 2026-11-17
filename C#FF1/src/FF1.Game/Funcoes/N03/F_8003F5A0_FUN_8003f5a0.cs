// PS1 0x8003F5A0  FUN_8003f5a0
// Traduzido de: referencia/GAME/8003F5A0_FUN_8003f5a0.c
// Checa duas vezes a distancia entre o atacante e o alvo e, se alguma for < 0x50 e o
// estado nao for 0x93, troca a animacao pela 0x93 (tabela 0x800B3BE8 indexada pelo short +0x34)
// e arma os contadores 0x3C/1/10 em param_2.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8003F5A0)]
    public static void FUN_8003f5a0(int param_1, int param_2, int param_3, int param_4)
    {
        int iVar1 = FUN_800163f4(param_3 >> 0x10, param_4 >> 0x10, (int)S16((uint)(param_1 + 0x2A)), (int)S16((uint)(param_1 + 0x32)));
        int iVar2 = FUN_800163f4(param_3 >> 0x10, param_4 >> 0x10, (int)S16((uint)(param_1 + 0x2A)), (int)S16((uint)(param_1 + 0x32)));
        if ((iVar1 < 0x50 || iVar2 < 0x50) && S32((uint)(param_1 + 0xC)) != 0x93)
        {
            FUN_800237cc(param_1, U32((uint)(0x800B3BE8 + S16((uint)(param_1 + 0x34)) * 4)), 0x93);
            W16((uint)(param_2 + 0x16), 0x3C);
            W16((uint)(param_2 + 0x1E), 1);
            W16((uint)(param_2 + 0x18), 10);
        }
        return;
    }
}
