// PS1 0x8006AA70  FUN_8006aa70
// Traduzido de: referencia/GAME/8006AA70_FUN_8006aa70.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006AA70)]
    public static int FUN_8006aa70(uint param_1)
    {
        int iVar1;
        int iVar2;
        uint uVar3;
        uint uVar4;
        int iVar5;

        // Tabela de estruturas de 3 words (12 bytes) em DAT_80093e28; a chave fica em DAT_80093e28,
        // os outros campos em DAT_80093e2c e DAT_80093e30, e o bloco anterior fica em DAT_80093e1c.
        iVar5 = 0;
        iVar1 = 0;
        do
        {
            if (U32(0x80093E28 + (uint)((iVar1 + iVar5) * 4)) < param_1)
            {
                break;
            }
            iVar5 = iVar5 + 1;
            iVar1 = iVar5 * 2;
        } while (iVar5 < 0xA);
        if (iVar5 == 0xA)
        {
            iVar5 = -1;
        }
        else
        {
            iVar1 = 9;
            if (iVar5 < 9)
            {
                iVar2 = 0x12;
                do
                {
                    iVar2 = iVar2 + iVar1;
                    uVar3 = U32(0x80093E20 + (uint)(iVar2 * 4));
                    uVar4 = U32(0x80093E24 + (uint)(iVar2 * 4));
                    W32(0x80093E28 + (uint)(iVar2 * 4), U32(0x80093E1C + (uint)(iVar2 * 4)));
                    W32(0x80093E2C + (uint)(iVar2 * 4), uVar3);
                    W32(0x80093E30 + (uint)(iVar2 * 4), uVar4);
                    iVar1 = iVar1 + -1;
                    iVar2 = iVar1 * 2;
                } while (iVar5 < iVar1);
            }
            W32(0x80093E28 + (uint)((iVar5 * 3) * 4), param_1);
            W32(0x80093E30 + (uint)((iVar5 * 3) * 4), (U32(0x80093D68) != 0) ? 1u : 0u);
            W32(0x80093E2C + (uint)((iVar5 * 3) * 4), U32(0x80093C6C));
        }
        return iVar5;
    }
}
