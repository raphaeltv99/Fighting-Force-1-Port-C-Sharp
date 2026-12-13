// PS1 0x8003B8E4  FUN_8003b8e4
// Traduzido de: referencia/GAME/8003B8E4_FUN_8003b8e4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8003B8E4)]
    public static void FUN_8003b8e4(int param_1)
    {
        // conferir-ignora: LAB_8003ba98 LAB_8003bacc — rótulos expandidos em usarPadrao/chamarAnimacao porque os gotos C cruzam escopos ilegais em C#.
        ushort uVar1;
        int iVar2;
        int iVar3;
        uint uVar4 = 0;
        uint uVar5 = 0;
        bool usarPadrao = false;
        bool chamarAnimacao = true;

        iVar2 = param_1 * 0xF4;
        if (S32(Enderecos.g_level) != 4)
        {
            FUN_80052944(param_1);
            return;
        }
        W16(0x800B4368 + (uint)((param_1 * 0x7A) * 2), (ushort)1);
        if (S32(0x80093DD0) < 0x12D)
        {
            usarPadrao = true;
        }
        else
        {
            uVar5 = 0x12C0u;
            if (0x23A < S32(0x80093DD0))
            {
                uVar5 = 0x1450u;
            }
            iVar3 = FUN_800163f4(-0x80, (int)uVar5, (int)(S16((uint)(((unchecked((int)0x800B4340u)) + iVar2) + 2))), (int)(S16((uint)(((unchecked((int)0x800B4348u)) + iVar2) + 2))));
            if (iVar3 < 0x101)
            {
                usarPadrao = true;
            }
            else
            {
                uVar1 = U16(0x800B4350 + (uint)((param_1 * 0x7A) * 2));
                iVar2 = FUN_8001614c((int)(S16((uint)(((unchecked((int)0x800B4340u)) + iVar2) + 2))), (int)(S16((uint)(((unchecked((int)0x800B4348u)) + iVar2) + 2))), -0x80, (int)uVar5);
                iVar2 = ((int)((((uint)iVar2 + (((uint)uVar1) * 0xFFFFFFE0u)) + 2u) * 0x10000u)) >> 0x12;
                iVar3 = iVar2 << 0x10;
                if (0x200 < iVar2)
                {
                    iVar2 = 0x200;
                    iVar3 = 0x2000000;
                }
                if ((iVar3 >> 0x10) < -0x200)
                {
                    iVar2 = -0x200;
                }
                W16(0x800B4350 + (uint)((param_1 * 0x7A) * 2), (short)((((((uint)uVar1) * 0x20u) + (uint)iVar2) & 0xFFFFu) >> 5));
                if (((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) != 0xFFFFFFFFu) && ((U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4))) != 0x45u))
                {
                    chamarAnimacao = false;
                }
                else if (((uint)((U16(0x800B4350 + (uint)((param_1 * 0x7A) * 2))) - 0x3C1) < 0x7Fu) && (0x200 < S32(0x800941A0))) // sltiu (0x8003BA20): sem sinal
                {
                    uVar5 = U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((param_1 * 0x7A) * 2)))) * 4));
                    uVar4 = 0x57u;
                }
                else if (((short)(U16(0x800B4350 + (uint)((param_1 * 0x7A) * 2)))) < 0x600)
                {
                    uVar5 = U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((param_1 * 0x7A) * 2)))) * 4));
                    uVar4 = 0x52u;
                }
                else
                {
                    usarPadrao = true;
                }
            }
        }
        if (usarPadrao)
        {
            if ((U32(0x800B431C + (uint)((param_1 * 0x3D) * 4))) != 0xFFFFFFFFu)
            {
                chamarAnimacao = false;
            }
            else
            {
                uVar5 = U32(0x800B3BE8 + (uint)(((short)(U16(0x800B434C + (uint)((param_1 * 0x7A) * 2)))) * 4));
                uVar4 = 0x45u;
            }
        }
        if (chamarAnimacao)
        {
            FUN_80019f00(Enderecos.g_chars + (uint)(param_1 * 0xF4), (int)uVar5, (int)uVar4);
        }
        if (S32(0x80093DD0) == 0x276)
        {
            W16(0x800B434C + (uint)((param_1 * 0x7A) * 2), (ushort)0xFFFF);
            W32(0x80093DBC, S32(0x80093DBC) + -1);
        }
        return;
    }
}
