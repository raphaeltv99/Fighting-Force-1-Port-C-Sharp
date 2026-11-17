// PS1 0x80014808  FUN_80014808
// Traduzido de: referencia/GAME/80014808_FUN_80014808.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80014808)]
    public static void FUN_80014808()
    {
        short sVar1;
        int iVar2;
        uint puVar3;   // ushort*
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;

        iVar4 = 0;
        sVar1 = (short)(U16(0x800942E8 + (uint)(S32(Enderecos.g_level) * 2)));
        iVar5 = (int)sVar1;
        iVar6 = ((short)(U16(0x80094378 + (uint)(S32(Enderecos.g_level) * 2)))) * 0x10000;
        iVar7 = ((short)(U16(0x800943C0 + (uint)(S32(Enderecos.g_level) * 2)))) * 0x10000;
        if (0 < S32(0x800940B0))
        {
            puVar3 = 0x800B4354u;
            do
            {
                FUN_8005fb00(iVar4);
                W8(puVar3 + 31 * 2, (byte)0xFF);
                iVar2 = S32(0x800940B0);
                iVar4 = iVar4 + 1;
                W16(puVar3 - 2 * 2, sVar1);
                W16(puVar3 + 1 * 2, (short)(iVar5 << 5));
                W16(puVar3 - 1 * 2, (ushort)0);
                W16(puVar3, (ushort)0);
                puVar3 = puVar3 + 122 * 2;
            } while (iVar4 < iVar2);
        }
        if (S32(0x800940B0) == 1)
        {
            W32(0x800B4344, 0u);
            W32(0x800B4340, iVar6);
            W32(0x800B4348, iVar7);
        }
        else
        {
            W32(0x800B4340, iVar6 + (((short)(U16(0x800806D0 + (uint)(iVar5 * 2)))) * 0xC0));
            W32(0x800B4348, iVar7 + (((short)(U16(0x800802D0 + (uint)(iVar5 * 2)))) * 0xC0));
            W32(0x800B4434, iVar6 + (((short)(U16(0x800806D0 + (uint)(iVar5 * 2)))) * -0xC0));
            W32(0x800B443C, iVar7 + (((short)(U16(0x800802D0 + (uint)(iVar5 * 2)))) * -0xC0));
        }
        W16(0x8008D490, (sVar1 * 0x20) + -0x8000);
        W32(0x8008D4A8, 0xFE800000u);
        W32(0x800942D8, 0u);
        W32(0x800942D0, 0u);
        W32(0x800942C8, 0u);
        W32(0x8009447C, 0u);
        W32(0x80094478, 0u);
        W32(0x80094474, 0u);
        W32(0x8008D4A4, S32(0x800B4340));
        W32(0x8008D4AC, S32(0x800B4348));
        return;
    }
}
