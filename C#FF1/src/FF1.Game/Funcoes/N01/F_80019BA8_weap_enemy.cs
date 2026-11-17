// PS1 0x80019BA8  weap_enemy
// Traduzido de: referencia/GAME/80019BA8_weap_enemy.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80019BA8)]
    public static int weap_enemy(int param_1, int param_2, int param_3)
    {
        int iVar1;
        uint puVar2;   // uint*
        int iVar3;

        iVar3 = 0;
        puVar2 = 0x800B4348u;
        // A virgula do C faz "iVar1 = FUN_800163f4(...)" e depois testa "0x3f < iVar1".
        // iVar1 e reescrito no topo da proxima volta, entao o valor nao sobrevive; a
        // chamada e o teste ficam direto na condicao, na mesma ordem e curto-circuito.
        while ((((iVar1 = (int)FUN_80048cfc(S32(puVar2 - 9 * 4))) != 0) || (S16((uint)(param_3 + 0x1c)) == iVar3)) ||
               (((int)(U32(puVar2 - 1 * 4) + U32(puVar2 - 8 * 4))) < -0x1000000) ||
               (((S8(puVar2 + 18 * 4) != -1) || (S8((uint)(((int)puVar2) + 0x4A))) != -1)) ||
               ((S16((uint)(((int)puVar2) + 0x12))) < 1) ||
               (0x3F < FUN_800163f4(param_1 >> 0x10, param_2 >> 0x10, (int)S16((uint)(((int)puVar2) - 6)), (int)S16((uint)(((int)puVar2) + 2)))))
        {
            iVar3 = iVar3 + 1;
            puVar2 = puVar2 + 61 * 4;
            if (7 < iVar3)
            {
                return -1;
            }
        }
        return iVar3;
    }
}
