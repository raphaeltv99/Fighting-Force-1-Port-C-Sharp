// PS1 0x80018318  FUN_80018318
// Traduzido de: referencia/GAME/80018318_FUN_80018318.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Aviso do Ghidra: Globals starting with '_' overlap smaller symbols at the same address
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80018318)]
    public static void FUN_80018318()
    {
        byte uVar1;
        int iVar2;
        uint puVar3;   // uint*
        int iVar4;

        W32(0x80093D04, 0u);
        W32(0x80093D40, 0u);
        W8(0x80093D48, (byte)0);
        iVar4 = 0;
        iVar2 = 0;
        do
        {
            W32(0x8009D1D0 + (uint)((iVar2 + iVar4) * 4), 0xFFFFFFFFu);
            iVar4 = iVar4 + 1;
            iVar2 = iVar4 * 8;
        } while (iVar4 < 0x80);
        iVar4 = 0;
        iVar2 = 0;
        do
        {
            W32(Enderecos.g_weapons + (uint)((iVar2 + iVar4) * 4), 0xFFFFFFFFu);
            iVar4 = iVar4 + 1;
            iVar2 = iVar4 * 8;
        } while (iVar4 < 0x40);
        iVar4 = 0;
        iVar2 = 0;
        do
        {
            W32((uint)((unchecked((int)0x80094018u)) + iVar2), 0u);
            iVar4 = iVar4 + 1;
            iVar2 = iVar4 * 4;
        } while (iVar4 < 5);
        W32(0x800946B8, U32(0x800A7DC8 + (uint)(S32(Enderecos.g_level) * 4)));
        W32(0x80093DC4, 0u);
        W32(0x80093DC0, 0u);
        W32(0x80093DBC, 0u);
        W32(0x800940A8, 0u);
        W32(0x800944D8, 0u);
        W32(0x80094410, 0u);
        W32(0x80093DD4, 0u);
        W32(0x80093DD0, 0u);
        W32(0x80094198, 0u);
        W16(0x8008D492, (ushort)0);
        W8(0x80093DDA, (byte)0);
        W8(0x80093DD8, (byte)0);
        W32(0x80093E04, 0u);
        W32(0x80093DDC, 0u);
        W8(0x80093E00, (byte)0);
        W32(0x80093DF0, 0u);
        W32(0x80093DF8, 0u);
        W32(0x80093DF4, 0u);
        W32(0x80094674, 0u);
        W32(0x800945D0, 0u);
        if (S32(Enderecos.g_level) == 2)
        {
            W32(0x80094674, 0x20u);
        }
        W32(0x80093DB8, 0u);
        W32(0x80093DA8, 0u);
        W32(0x80093DAC, 0u);
        W32(0x80093DB0, 0u);
        W32(0x80093DB4, 2u);
        W32(0x80093D60, 0u);
        W8(0x800941A4, (byte)0);
        W32(0x800941B8, 0u);
        W8(0x80093DD9, (byte)0);
        // O assembly grava 1 aqui antes ("ori v0, zero, 0x1; sw v0, 0x3e1c", 800183EC) e
        // sobrescreve com -1 neste ponto (80018500); o 1 não tem leitura entre as duas gravações.
        W32(0x80093E1C, 0xFFFFFFFFu);
        W32(0x80093D24, 0u);
        W32(0x80093D20, 0u);
        FUN_800526f0();
        W32(0x80094554, 0xFFFFFFFFu);
        W32(0x80094550, 0xFFFFFFFFu);
        W8(0x80094670, (S32(Enderecos.g_level) == 2 ? 1 : 0));
        if (U8(0x80094670) != 0)
        {
            W8(0x80093DD9, (byte)1);
        }
        if (((((S32(Enderecos.g_level) == 0) || (((uint)S32(Enderecos.g_level) - 8u) < 2u)) || (((uint)S32(Enderecos.g_level) - 0xAu) < 2u)) || ((((uint)S32(Enderecos.g_level) - 0xCu) < 2u) || (S32(Enderecos.g_level) == 0x10))) || ((S32(Enderecos.g_level) == 0x13) || ((((uint)S32(Enderecos.g_level) - 0x15u) < 2u) || (S32(Enderecos.g_level) == 0x18))))
        {
            W32(0x800941BC, 0xFFFFFFD0u);
        }
        else
        {
            W32(0x800941BC, 0u);
        }
        iVar2 = 0;
        puVar3 = Enderecos.g_chars;
        do
        {
            uVar1 = U8(0x800941BC);
            W8((uint)(((int)puVar3) + 0x9F), U8(0x800941BC));
            W8((uint)(((int)puVar3) + 0x9E), uVar1);
            W8((uint)(((int)puVar3) + 0x9D), uVar1);
            W16(puVar3 + 22 * 4, (ushort)0xFFFF);
            W16((uint)(((int)puVar3) + 0x8A), (ushort)0);
            if ((S16((uint)(((int)puVar3) + 0x42))) < 1)
            {
                W8((uint)(((int)puVar3) + 0x77), (byte)0x3E);
            }
            iVar2 = iVar2 + 1;
            puVar3 = puVar3 + 61 * 4;
        } while (iVar2 < 8);
        W32(0x800947C8, 0u);
        memset(0x800944B8u, 0xFF, 0x20);
        return;
    }
}
