// PS1 0x80011D9C  FUN_80011d9c
// Traduzido de: referencia/GAME/80011D9C_FUN_80011d9c.c
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80011D9C)]
    public static void FUN_80011d9c()
    {
        uint puVar1;   // uint*
        uint uVar2;
        uint puVar3;   // uint*
        uint puVar4;   // uint*

        puVar1 = U32(0x8008D4B4);
        do
        {
            do
            {
                puVar3 = puVar1;
                uVar2 = U32(puVar3);
                if ((uVar2 & 0xFFFFFF) == 0x10018)
                {
                    return;
                }
                puVar1 = uVar2 & 0xFFFFFF;
            } while ((uVar2 & 0xFF000000) != 0);
            do
            {
                puVar4 = puVar1;
                uVar2 = U32(puVar4);
                if ((uVar2 & 0xFFFFFF) == 0x10018)
                {
                    W32(puVar3, puVar4);
                    return;
                }
                puVar1 = uVar2 & 0xFFFFFF;
            } while ((uVar2 & 0xFF000000) == 0);
            W32(puVar3, U32(puVar3) & 0xFF000000 | puVar4);
        } while ((uVar2 & 0xFFFFFF) != 0x10018);
        return;
    }
}
