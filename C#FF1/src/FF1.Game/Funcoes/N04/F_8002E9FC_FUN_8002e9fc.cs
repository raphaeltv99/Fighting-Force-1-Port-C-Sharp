// PS1 0x8002E9FC  FUN_8002e9fc
// Traduzido de: referencia/GAME/8002E9FC_FUN_8002e9fc.c
// Emissor de vapor/fumaca: inicializa o som 0x9A (tom 0x1800 + rand&0x3F) em +0x1E, senao atualiza o
// volume por FUN_80046884/FUN_80042820(...,-0x80)/FUN_800568c8. Em quadros pares de 0x80093DD0 solta
// uma particula 0x368 perto de param_1[1]/param_1[3] (com -0x600000 em X no estado 0x19A) e grava em
// +0x1A dela (0x7FFF - seno[(0x80093DD0&0xFF)*8]) >> 10.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002E9FC)]
    public static void FUN_8002e9fc(int param_1)
    {
        using var quadro = new Quadro(32);
        uint p20 = quadro.Endereco + 0x10;
        uint p1c = quadro.Endereco + 0x14;

        if (S16((uint)(param_1 + 0x1E)) == 0)
        {
            uint uVar2 = (uint)rand();
            short sVar1 = unchecked((short)FUN_80056670(0x9A, 0, (int)(uVar2 & 0x3Fu) + 0x1800));
            W16((uint)(param_1 + 0x1E), unchecked((short)(sVar1 + 1)));
        }
        else
        {
            FUN_80046884(param_1 + 4, p20, p1c);
            W32(p20, unchecked((uint)FUN_80042820(S32(p20), unchecked((int)0xFFFFFF80u))));
            FUN_800568c8(unchecked((uint)((int)S16((uint)(param_1 + 0x1E)) + -1)), S32(p20), S32(p1c));
        }
        if ((S32(0x80093DD0u) & 1) == 0)
        {
            int iVar4 = S32((uint)(param_1 + 4));
            if (S32((uint)param_1) == 0x19A)
            {
                iVar4 = unchecked(iVar4 - 0x600000);
            }
            uint uVar2 = (uint)rand();
            uint uVar3 = (uint)rand();
            iVar4 = unchecked((int)FUN_80031b20(0x368,
                        unchecked(iVar4 + ((int)(uVar2 & 0x1Fu) - 0x10) * 0x10000),
                        unchecked((int)0xFF100000u),
                        unchecked(((int)(uVar3 & 0x1Fu) - 0x10) * 0x10000 + S32((uint)(param_1 + 0xC))),
                        0, 0, 0));
            int seno = S16(0x800802D0u + unchecked((uint)((S32(0x80093DD0u) & 0xFF) * 8)));
            W16(unchecked((uint)(iVar4 + 0x1A)), unchecked((short)((0x7FFF - seno) >> 10)));
        }
    }
}
