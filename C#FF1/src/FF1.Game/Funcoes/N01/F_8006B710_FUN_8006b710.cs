// PS1 0x8006B710  FUN_8006b710
// Traduzido de: referencia/GAME/8006B710_FUN_8006b710.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// FUN_8006b1c8() aparece sem argumentos no C, mas no jal (8006B724) a0/a1 continuam com
// param_1/param_2 (salvos em s0/s1); a callee os declara como byte/uint.
// return booleano vira 1/0 para manter o teste "iVar1 == 0" do C.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006B710)]
    public static uint FUN_8006b710(byte param_1, uint param_2)
    {
        int iVar1;
        uint uVar2;

        iVar1 = FUN_8006b1c8(param_1, param_2) ? 1 : 0;
        if (iVar1 == 0)
        {
            uVar2 = 1;
        }
        else
        {
            sprintf(0x80093F60u, 0x80093CD0u, param_1, param_2);
            uVar2 = (uint)erase(0x80093F60u);
        }
        return uVar2;
    }
}
