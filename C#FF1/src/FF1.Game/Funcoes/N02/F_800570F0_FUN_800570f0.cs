// PS1 0x800570F0  FUN_800570f0
// Traduzido de: referencia/GAME/800570F0_FUN_800570f0.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Os bytes 0x800946C0/0x80094720 sao lidos com lb (char com sinal) e dobrados (assembly 80057138-80057150).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800570F0)]
    public static void FUN_800570f0()
    {
        using var quadro = new Quadro(32);   // moldura original (addiu sp,sp,-32)
        sbyte cVar1;
        int iVar2;

        iVar2 = 0;
        do
        {
            cVar1 = S8(0x80094708u + (uint)iVar2);
            if (((-1 < cVar1) && (0x01 < cVar1)) && (cVar1 == 0x02))
            {
                FUN_80056f94((uint)iVar2, (uint)((int)S8(0x800946C0u + (uint)iVar2) << 1),
                             (int)S8(0x80094720u + (uint)iVar2) << 1);
            }
            iVar2 = iVar2 + 1;
        } while (iVar2 < 0x18);
        return;
    }
}
