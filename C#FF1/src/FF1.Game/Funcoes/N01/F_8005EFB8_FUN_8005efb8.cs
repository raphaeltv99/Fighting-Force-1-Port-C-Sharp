// PS1 0x8005EFB8  FUN_8005efb8
// Traduzido de: referencia/GAME/8005EFB8_FUN_8005efb8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: DAT_800800d0 (tabela de larguras por caractere, char).
// O C omite o argumento de FUN_80018670; o assembly carrega a0 = (char)cVar2
// (sll/sra 24 em 8005EFE8/EFEC) antes do jal 8005F000.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005EFB8)]
    public static int FUN_8005efb8(uint param_1)   // param_1: char*
    {
        sbyte cVar1;
        sbyte cVar2;
        int iVar3;
        int iVar4;

        iVar4 = 0;
        cVar2 = S8(param_1);
        cVar1 = cVar2;
        while (cVar1 != 0)
        {
            param_1 = param_1 + 1;
            if (cVar2 == 0x20)
            {
                iVar4 = iVar4 + 6;
            }
            else
            {
                iVar3 = FUN_80018670(cVar2);
                iVar4 = iVar4 + ((sbyte)(U8(0x800800D0 + (uint)iVar3)));
            }
            cVar2 = S8(param_1);
            cVar1 = S8(param_1);
        }
        return iVar4 + 0xA;
    }
}
