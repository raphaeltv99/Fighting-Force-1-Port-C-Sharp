// PS1 0x80055B68  FUN_80055b68
// Traduzido de: referencia/GAME/80055B68_FUN_80055b68.c
// puVar2 = &DAT_8009a3d4 (g_weapons + 3 words), passo de 9 words (0x24 bytes) por arma:
//   puVar2 + 3 words -> short 0x8009A3E0,  puVar2[-1] -> word 0x8009A3D0,
//   (int)puVar2 - 6 -> short 0x8009A3CE,  (int)puVar2 + 2 -> short 0x8009A3D6.
// Operador vírgula (C:28): "iVar1 = FUN_800163f4(...), 0x3f < iVar1" virou
// "0x3f < (iVar1 = FUN_800163f4(...))": a chamada continua só quando as comparações anteriores
// são falsas (curto-circuito do ||) e o resultado comparado é o mesmo.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80055B68)]
    public static int FUN_80055b68(int param_1, int param_2)
    {
        int iVar1;
        uint puVar2;
        int iVar3;
        uint piVar4;

        iVar3 = 0;
        piVar4 = Enderecos.g_weapons;
        puVar2 = 0x8009A3D4u;
        while (((S32(piVar4) < 0x20A) || (0x232 < S32(piVar4))) ||
               (S16(puVar2 + 3 * 4) != 0) ||
               ((S32(puVar2 - 1 * 4) == 1) ||
                (0x3F < (iVar1 = FUN_800163f4(param_1 >> 0x10, param_2 >> 0x10,
                                              S16(puVar2 - 6), S16(puVar2 + 2))))))
        {
            iVar3 = iVar3 + 1;
            puVar2 = puVar2 + 9 * 4;
            piVar4 = piVar4 + 9 * 4;
            if (0x3F < iVar3)
            {
                return -1;
            }
        }
        return iVar3;
    }
}
