// PS1 0x8005703C  FUN_8005703c
// Traduzido de: referencia/GAME/8005703C_FUN_8005703c.c
// Percorre as 0x18 vozes: as marcadas com 1 sao liberadas (FUN_800567f8) e as marcadas com 2
// viram voz sem loop (atributo 3) em FUN_80056640(), disparada com SpuSetVoiceAttr.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005703C)]
    public static void FUN_8005703c()
    {
        sbyte cVar1;
        uint piVar2;
        uint uVar3 = 0;
        do
        {
            cVar1 = S8(0x80094708u + uVar3);
            if (cVar1 == 1)
            {
                FUN_800567f8(uVar3);
            }
            else if (1 < cVar1 && cVar1 == 2)
            {
                piVar2 = (uint)FUN_80056640();
                W32(piVar2 + 1 * 4, 3);
                W32(piVar2, (uint)(1 << (int)(uVar3 & 0x1F)));
                W16(piVar2 + 10, 0);
                W16(piVar2 + 2 * 4, 0);
                SpuSetVoiceAttr((uint)piVar2);
            }
            uVar3 = uVar3 + 1;
        } while ((int)uVar3 < 0x18);
        return;
    }
}
