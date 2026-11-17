// PS1 0x8001A268  FUN_8001a268
// Traduzido de: referencia/GAME/8001A268_FUN_8001a268.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// O C perde o 2o argumento de FUN_80019718; na desmontagem a1 ja tem a coordenada Y
// (0x800B4348 - tabela 0x800806D0 * escala), calculada antes do if de DAT_800940b0.
// Y fica em iVar6 (fora do if) para sobreviver ao zeramento de iVar5/iVar4 (as duas
// comparacoes so testam os deltas). conferir_traducao acusa [acesso]/[aritmética] 2x2
// porque essa leitura nao existe como comando no C (ele partiu de um argumento perdido).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001A268)]
    public static uint FUN_8001a268(int param_1)
    {
        uint uVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;

        iVar2 = (int)U32(0x800B4324 + (uint)((param_1 * 0x3D) * 4));
        if (iVar2 == 0x57)
        {
            iVar5 = 0x160;
        }
        else
        {
            if ((iVar2 != 0x52) && (iVar2 != 0x45))
            {
                iVar5 = 0x118;
                if ((uint)(iVar2 - 199) < 2u)
                {
                    goto LAB_8001a2d8;
                }
                if (iVar2 != 0xC6)
                {
                    return 0;
                }
            }
            iVar5 = 0x118;
        }
    LAB_8001a2d8:
        iVar2 = (int)(U32(0x800B4340 + (uint)((param_1 * 0x3D) * 4)) +
                      (uint)(S16(0x800802D0u + (uint)(S16(0x800B4350u + (uint)((param_1 * 0x7A) * 2)) * 2)) * iVar5));
        iVar6 = (int)(U32(0x800B4348 + (uint)((param_1 * 0x3D) * 4)) -
                      (uint)(S16(0x800806D0u + (uint)(S16(0x800B4350u + (uint)((param_1 * 0x7A) * 2)) * 2)) * iVar5));
        if (U32(0x800940B0) == 2)
        {
            iVar3 = 1 - param_1;
            iVar4 = iVar2 - (int)U32(0x800B4340 + (uint)((iVar3 * 0x3D) * 4));
            iVar5 = iVar6 - (int)U32(0x800B4348 + (uint)((iVar3 * 0x3D) * 4));
            if ((S16(0x800B435Au + (uint)((param_1 * 0x7A) * 2)) < 1) ||
                (S16(0x800B435Au + (uint)((iVar3 * 0x7A) * 2)) < 1))
            {
                iVar5 = 0;
                iVar4 = 0;
            }
            if (0x8000000u < ((uint)iVar4 + 0x4000000u))
            {
                return 1;
            }
            if (0x8000000u < ((uint)iVar5 + 0x4000000u))
            {
                return 1;
            }
        }
        uVar1 = FUN_80019718(iVar2, iVar6);
        return uVar1;
    }
}
