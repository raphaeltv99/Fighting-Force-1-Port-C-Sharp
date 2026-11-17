// PS1 0x8005F8F0  FUN_8005f8f0
// Traduzido de: referencia/GAME/8005F8F0_FUN_8005f8f0.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005F8F0)]
    public static void FUN_8005f8f0(int param_1, uint param_2)
    {
        uint pcVar1;   // char*
        int iVar2;
        uint pcVar3;   // char*

        pcVar3 = 0x80094100 + (uint)(param_1 * 6);
        iVar2 = 0;
        pcVar1 = pcVar3;
        do
        {
            if (S8(pcVar1) != 0)
            {
                W8(pcVar1, S8(pcVar1) + -1);
            }
            iVar2 = iVar2 + 1;
            pcVar1 = pcVar1 + 1;
        } while (iVar2 < 6);
        if ((param_2 & 0x8000u) != 0u)
        {
            W8(pcVar3 + (uint)((sbyte)(U8(0x80093D7A + (uint)(((sbyte)(U8(0x80094480 + (uint)param_1))) * 6)))), (byte)0x0C);
        }
        if ((param_2 & 0x4000u) != 0u)
        {
            W8(pcVar3 + (uint)((sbyte)(U8(0x80093D78 + (uint)(((sbyte)(U8(0x80094480 + (uint)param_1))) * 6)))), (byte)0x0C);
        }
        if ((param_2 & 0x2000u) != 0u)
        {
            W8(pcVar3 + (uint)((sbyte)(U8(0x80093D79 + (uint)(((sbyte)(U8(0x80094480 + (uint)param_1))) * 6)))), (byte)0x0C);
        }
        if ((param_2 & 0x1000u) != 0u)
        {
            W8(pcVar3 + (uint)((sbyte)(U8(0x80093D7B + (uint)(((sbyte)(U8(0x80094480 + (uint)param_1))) * 6)))), (byte)0x0C);
        }
        return;
    }
}
