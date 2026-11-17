// PS1 0x800452AC  FUN_800452ac
// Traduzido de: referencia/GAME/800452AC_FUN_800452ac.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// As condicoes com virgula do C (uVar1 = DAT_.., teste) viraram bool: o C# nao tem operador virgula
// (05_TRADUTOR tolera +1 if por virgula; aqui +2 no total, com uma unica chamada preservada).
namespace FF1.Game;

public static partial class Jogo
{
    // conferir-ignora: 2 4 5 (param_1[k] em int* = +0x8/+0x10/+0x14)
    [Ps1(0x800452AC)]
    public static void FUN_800452ac(int param_1)
    {
        using var quadro = new Quadro(40);   // moldura original (addiu sp,sp,-40)
        uint uVar1;
        uint uVar2;
        uint uVar3;
        uint uVar4;

        FUN_80010040();
        FUN_8001033c((int)S16((uint)(param_1 + 0x10)));
        if (S16((uint)(param_1 + 0x14)) != 0)
        {
            // o C perdeu o argumento; o asm carrega a0 = lh 0x14(s2) em 0x800452D8
            FUN_800104a0((int)S16((uint)(param_1 + 0x14)));
        }
        if (S16((uint)(param_1 + 0x12)) != 0)
        {
            FUN_800101cc(0x1000);
        }
        FUN_80010b18(U32(0x80081720 + (uint)(S32((uint)param_1) * 4)), 0u, 0);
        uVar2 = U32(0x80093DD0) & 0x1Fu;
        if (S32((uint)param_1) == 0x344)
        {
            uVar2 = uVar2 + 0x13u & 0x1Fu;
        }
        uVar3 = uVar2 + 8u & 0x1Fu;
        uVar4 = uVar2 + 0x10u & 0x1Fu;
        FUN_800100c4(-0x400000, 0xF80000, 0);
        uVar1 = U32(0x80082440);
        bool bVar1 = uVar2 < 2;
        if (!bVar1)
        {
            uVar1 = U32(0x8008243C);
            bVar1 = uVar2 < 4;
        }
        if (!bVar1)
        {
            uVar1 = U32(0x80082438);
            bVar1 = uVar2 < 6;
        }
        if (bVar1)
        {
            FUN_80010b18(uVar1, 0u, -0x100);
        }
        FUN_800100c4(0x400000, 0, 0);
        uVar1 = U32(0x80082440);
        bVar1 = uVar3 < 2;
        if (!bVar1)
        {
            uVar1 = U32(0x8008243C);
            bVar1 = uVar3 < 4;
        }
        if (!bVar1)
        {
            uVar1 = U32(0x80082438);
            bVar1 = uVar3 < 6;
        }
        if (bVar1)
        {
            FUN_80010b18(uVar1, 0u, -0x100);
        }
        FUN_800100c4(0x400000, 0, 0);
        uVar1 = U32(0x80082440);
        bVar1 = uVar4 < 2;
        if (!bVar1)
        {
            uVar1 = U32(0x8008243C);
            bVar1 = uVar4 < 4;
        }
        if (!bVar1)
        {
            uVar1 = U32(0x80082438);
            bVar1 = uVar4 < 6;
        }
        if (bVar1)
        {
            FUN_80010b18(uVar1, 0u, -0x100);
        }
        FUN_80010028();
        FUN_80010040();
        FUN_800100c4(0, S32((uint)(param_1 + 8)), 0);
        FUN_8001033c((int)S16((uint)(param_1 + 0x10)));
        FUN_80067b8c(U32(0x80082434), 0u, 0);
        FUN_80010028();
        return;
    }
}
