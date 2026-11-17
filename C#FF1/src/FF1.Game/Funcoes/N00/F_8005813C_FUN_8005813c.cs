// PS1 0x8005813C  FUN_8005813c
// Traduzido de: referencia/GAME/8005813C_FUN_8005813c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005813C)]
    public static void FUN_8005813c()
    {
        int iVar1;
        sbyte cVar2;

        iVar1 = (S16(0x8009AD44 + (uint)(S16(0x800AF428) * 2))) * 0xC;
        cVar2 = (sbyte)(((sbyte)S16(0x800945D8)) + ((sbyte)S32(0x80094674)));
        W8(0x800A876D + (uint)iVar1, cVar2);
        W8(0x800A8769 + (uint)iVar1, cVar2);
        W8(0x800A8773 + (uint)iVar1, cVar2 + 0x1F);
        W8(0x800A8771 + (uint)iVar1, cVar2 + 0x1F);
        return;
    }
}
