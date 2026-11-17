// PS1 0x80066EF4  FUN_80066ef4
// Traduzido de: referencia/GAME/80066EF4_FUN_80066ef4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80066EF4)]
    public static void FUN_80066ef4()
    {
        int iVar1;
        int iVar2;

        memset(0xE1140u, 0, 0x4000);
        memset(0x80094208u, 0, 0x80);
        iVar2 = 0;
        iVar1 = 0;
        do
        {
            memset((uint)(iVar1 + 0xE1140), 1, 0xA0);
            memset((uint)(iVar1 + 0xE1220), 1, 0x20);
            memset((uint)(iVar1 + 0xE1200), 1, 0x20);
            W16(0x80094208 + (uint)(iVar2 * 2), (ushort)0xE0);
            iVar2 = iVar2 + 1;
            iVar1 = iVar2 * 0x100;
        } while (iVar2 < 0x20);
        iVar2 = 0;
        iVar1 = 0;
        do
        {
            memset((uint)(iVar1 + 0xE11E0), 1, 0x18);
            W16(0x80094208 + (uint)(iVar2 * 2), (U16(0x80094208 + (uint)(iVar2 * 2))) + 0x18);
            iVar2 = iVar2 + 1;
            iVar1 = iVar2 * 0x100;
        } while (iVar2 < 8);
        iVar2 = 8;
        iVar1 = 0x800;
        do
        {
            memset((uint)(iVar1 + 0xE11E0), 1, 0x10);
            W16(0x80094208 + (uint)(iVar2 * 2), (U16(0x80094208 + (uint)(iVar2 * 2))) + 0x10);
            iVar2 = iVar2 + 1;
            iVar1 = iVar2 * 0x100;
        } while (iVar2 < 0x10);
        iVar2 = 0x3C;
        iVar1 = 0x3C00;
        do
        {
            memset((uint)(iVar1 + 0xE1140), 1, 0x28);
            W16(0x80094208 + (uint)(iVar2 * 2), (U16(0x80094208 + (uint)(iVar2 * 2))) + 0x28);
            iVar2 = iVar2 + 1;
            iVar1 = iVar2 * 0x100;
        } while (iVar2 < 0x3E);
        iVar2 = 0x3E;
        iVar1 = 0x3E00;
        do
        {
            memset((uint)(iVar1 + 0xE1140), 1, 0x40);
            W16(0x80094208 + (uint)(iVar2 * 2), (ushort)0x40);
            iVar2 = iVar2 + 1;
            iVar1 = iVar2 * 0x100;
        } while (iVar2 < 0x40);
        return;
    }
}
