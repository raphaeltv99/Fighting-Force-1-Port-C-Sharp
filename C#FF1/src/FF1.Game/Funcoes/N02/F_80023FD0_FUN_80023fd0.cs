// PS1 0x80023FD0  FUN_80023fd0
// Traduzido de: referencia/GAME/80023FD0_FUN_80023fd0.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// O jal em 0x80023FD8 repassa a0/a1; as chamadas C# precisam preservar os argumentos X/Z.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80023FD0)]
    public static int FUN_80023fd0(int param_1, int param_2)
    {
        int iVar1;
        int iVar2;

        iVar1 = (int)FUN_80019718(param_1, param_2);
        iVar2 = 0;
        if (iVar1 != 0)
        {
            iVar2 = (int)(S16((uint)(S32(0x80093D04) + 0x12)));
        }
        return iVar2;
    }
}
