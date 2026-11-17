// PS1 0x8004D64C  FUN_8004d64c
// Traduzido de: referencia/GAME/8004D64C_FUN_8004d64c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// &DAT_800B43FC + param_1 * 0xF4: assembly 8004D68C-8004D6A8 monta 0x800B43FC + a0 * 0xF4 e faz lw
// (global sem tipo: a leitura e de 4 bytes, escalada pelo C). FUN_80011f74 recebe o endereco
// param_1 * 0x1F8 + 0x800BA254 (o C soma -0x7FF45DAC; assembly 8004D658-8004D6FC: base 0x800BA210 + 68).
// conferir-ignora: 2 4 5 6 9 0xA 0xc 0xd 0xe (param_3[k] em int* = deslocamentos +0x8..+0x38)
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004D64C)]
    public static void FUN_8004d64c(int param_1, int param_2, int param_3)
    {
        using var quadro = new Quadro(40);   // moldura original (addiu sp,sp,-40)
        int iVar1;

        if (param_2 == 0)
        {
            W32(0x80092390u, 0xFFF80000u);
            W32(0x80092394u, (uint)S32(0x800B43FCu + (uint)(param_1 * 0xF4)));
            W32(0x80092398u, 0xFFF40000u);
        }
        else
        {
            W32(0x80092390u, (uint)(param_2 * -8));
            W32(0x80092394u, (uint)(param_2 * 0x59));
            W32(0x80092398u, (uint)(param_2 * -0xC));
        }
        FUN_80010040();
        FUN_80011f74((uint)(param_1 * 0x1F8 + -0x7FF45DAC));
        FUN_800614f4(U32(0x80092384u), U32(0x80092388u), U32(0x8009238Cu), (uint)param_3);
        FUN_800614f4(U32(0x80092384u) + U32(0x80092390u), U32(0x80092388u) + U32(0x80092394u),
                     U32(0x8009238Cu) + U32(0x80092398u), (uint)(param_3 + 0x10));
        FUN_800614f4(0u - U32(0x80092384u), U32(0x80092388u), U32(0x8009238Cu), (uint)(param_3 + 0x20));
        FUN_800614f4(0u - (U32(0x80092384u) + U32(0x80092390u)), U32(0x80092388u) + U32(0x80092394u),
                     U32(0x8009238Cu) + U32(0x80092398u), (uint)(param_3 + 0x30));
        FUN_80011d20();
        FUN_8001033c(-(int)S16(0x8008D490u));
        FUN_800101cc(-(int)S16(0x8008D492u));
        FUN_800614f4(U32((uint)param_3), U32((uint)(param_3 + 4)), U32((uint)(param_3 + 8)), (uint)param_3);
        FUN_800614f4(U32((uint)(param_3 + 0x10)), U32((uint)(param_3 + 0x14)), U32((uint)(param_3 + 0x18)),
                     (uint)(param_3 + 0x10));
        FUN_800614f4(U32((uint)(param_3 + 0x20)), U32((uint)(param_3 + 0x24)), U32((uint)(param_3 + 0x28)),
                     (uint)(param_3 + 0x20));
        FUN_800614f4(U32((uint)(param_3 + 0x30)), U32((uint)(param_3 + 0x34)), U32((uint)(param_3 + 0x38)),
                     (uint)(param_3 + 0x30));
        FUN_80010028();
        W32((uint)(param_3 + 0x10), (uint)(S32((uint)(param_3 + 0x10)) - S32((uint)param_3)));
        W32((uint)(param_3 + 0x14), (uint)(S32((uint)(param_3 + 0x14)) - S32((uint)(param_3 + 4))));
        W32((uint)(param_3 + 0x18), (uint)(S32((uint)(param_3 + 0x18)) - S32((uint)(param_3 + 8))));
        W32((uint)param_3, (uint)(S32((uint)param_3) + S32(0x8008D4A4u)));
        W32((uint)(param_3 + 4), (uint)(S32((uint)(param_3 + 4)) + S32(0x8008D4A8u)));
        iVar1 = S32(0x8008D4ACu);
        W32((uint)(param_3 + 0x30), (uint)(S32((uint)(param_3 + 0x30)) - S32((uint)(param_3 + 0x20))));
        W32((uint)(param_3 + 0x38), (uint)(S32((uint)(param_3 + 0x38)) - S32((uint)(param_3 + 0x28))));
        W32((uint)(param_3 + 0x34), (uint)(S32((uint)(param_3 + 0x34)) - S32((uint)(param_3 + 0x24))));
        W32((uint)(param_3 + 8), (uint)(S32((uint)(param_3 + 8)) + iVar1));
        W32((uint)(param_3 + 0x20), (uint)(S32((uint)(param_3 + 0x20)) + S32(0x8008D4A4u)));
        W32((uint)(param_3 + 0x24), (uint)(S32((uint)(param_3 + 0x24)) + S32(0x8008D4A8u)));
        W32((uint)(param_3 + 0x28), (uint)(S32((uint)(param_3 + 0x28)) + S32(0x8008D4ACu)));
        return;
    }
}
