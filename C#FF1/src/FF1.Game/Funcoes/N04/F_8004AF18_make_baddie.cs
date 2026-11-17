// PS1 0x8004AF18  make_baddie
// Traduzido de: referencia/GAME/8004AF18_make_baddie.c
// Revisado conforme docs/05_TRADUTOR.md. O laço procura o primeiro slot livre (id -1) em
// 0x800B434C + iVar4, com iVar4 = 0x1E8 e passo 0xF4 (structs de 0xF4 bytes a partir de 0x800B4318).
// O memset do C zera a struct inteira (0xF4 bytes) em 0x800B4318 + iVar4.
// Globais do cabecalho do .c nao usadas no corpo: 0x800B4500 0x800B4504 0x800B4508 0x800B450C
// 0x800B4528 0x800B452C 0x800B4530 0x800B4534 0x800B4538 0x800B4542 0x800B4544 0x800B4548
// 0x800B454C 0x800B4550 0x800B4558 0x800B4575 0x800B4577 0x800B4578 0x800B457A 0x800B457D
// 0x800B457E 0x800B4582 0x800B459D 0x800B459E 0x800B459F 0x800B45AC 0x800B45B4 0x800B45BC
// 0x800B45C8 0x800B45CC 0x800B45D8 0x800B45DC 0x800B45E0 0x800B45E8 0x800B45F0 0x800B45F4
// 0x800B4628. Tabelas: personagem 0x8007F380, 0x8007F458/0x8007F45C (passo 8), vozes e
// tratadores 0x800B6E90; filas de tratadores 0x8008720C (MISERY) e 0x80087248 com indices
// 0x80093F38 / 0x80093F3C (passo 4) e reinicio ao chegar ao terminador nulo.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004AF18)]
    public static int make_baddie(int param_1, uint param_2, uint param_3, ushort param_4, byte param_5, ushort param_6, uint param_7)
    {
        byte bVar1;
        byte uVar2;
        short sVar3;
        int iVar4;
        int iVar5;
        uint uVar6;
        int iVar8;

        iVar8 = 2;
        iVar4 = 0x1E8;
        while (S16(0x800B434Cu + (uint)iVar4) != -1)
        {
            iVar8 = iVar8 + 1;
            iVar4 = iVar4 + 0xF4;
            if (7 < iVar8)
            {
                return -1;
            }
        }
        Mem.Preencher(0x800B4318u + (uint)iVar4, 0, 0xF4); // conferir-ignora: o C usa memset, mas usamos Mem.Preencher
        W16(0x800B434Cu + (uint)iVar4, (ushort)param_1);
        sVar3 = S16(0x800B434Cu + (uint)iVar4);
        W8(0x800B4392u + (uint)iVar4, 0xFF);   // C: (&DAT_800b4392)[iVar4] = 0xff
        W8(0x800B4390u + (uint)iVar4, 0xFF);   // C: (&DAT_800b4390)[iVar4] = 0xff
        W8(0x800B4395u + (uint)iVar4, 0xFF);   // C: *(undefined1 *)((int)&DAT_800b4394 + iVar4 + 1)
        W8(0x800B4396u + (uint)iVar4, 0xFF);   // C: *(undefined1 *)((int)&DAT_800b4394 + iVar4 + 2)
        W32(0x800B4400u + (uint)iVar4, 0u);
        W32(0x800B43D4u + (uint)iVar4, 0u);
        W32(0x800B43CCu + (uint)iVar4, U32(0x8007F380u + (uint)(sVar3 * 4)));
        W32(0x800B43C4u + (uint)iVar4, 0xFFFFFFFFu);
        bVar1 = U8((uint)(S32(0x800B43CCu + (uint)iVar4) + 6));
        W8(0x800B438Du + (uint)iVar4, param_5);
        W8(0x800B438Fu + (uint)iVar4, 0);
        W16(0x800B4368u + (uint)iVar4, param_6);
        sVar3 = (short)(((ushort)bVar1) * 8);
        W32(0x800B4320u + (uint)iVar4, param_7);
        W16(0x800B435Au + (uint)iVar4, (ushort)(sVar3 + -4));
        W16(0x800B4364u + (uint)iVar4, 0);
        W16(0x800B435Cu + (uint)iVar4, (ushort)sVar3);
        W16(0x800B4360u + (uint)iVar4, (ushort)sVar3);
        uVar6 = U32(0x800B3BE8u + (uint)(param_1 * 4));
        W16(0x800B4350u + (uint)iVar4, param_4);
        W32(0x800B4340u + (uint)iVar4, param_2);
        W32(0x800B4344u + (uint)iVar4, 0u);
        W32(0x800B4348u + (uint)iVar4, param_3);
        W16(0x800B4370u + (uint)iVar4, 0xFFFF);
        if (param_1 == 0x11)
        {
            W32(0x800B4318u + (uint)iVar4, 0u);
            W32(0x800B4324u + (uint)iVar4, 0xFFFFFFFFu);
            W32(0x800B431Cu + (uint)iVar4, 0xFFFFFFFFu);
            W32(0x800B43F0u + (uint)iVar4, 0u);
            W8(0x800B439Au + (uint)iVar4, 0);
        }
        else if (param_1 == 0x33)
        {
            FUN_8004c4d8((int)(0x800B4318u + (uint)iVar4), (int)uVar6, 0x115);
            W32(0x800B43F0u + (uint)iVar4, 0u);
            W8(0x800B439Au + (uint)iVar4, 0);
            iVar5 = (int)FUN_80056670(0x8F, 0, 0x1800);
            W32(0x800B43F4u + (uint)iVar4, (uint)(iVar5 + 1));
            iVar5 = (int)FUN_80056670(0x90, 0, 0x1800);
            W32(0x800B43F8u + (uint)iVar4, (uint)(iVar5 + 1));
        }
        else
        {
            FUN_8004c4d8((int)(0x800B4318u + (uint)iVar4), (int)uVar6, 0x45);
        }
        FUN_80048964(iVar8);
        W32(0x800B43E0u + (uint)iVar4, U32(0x8007F458u + (uint)(S16(0x800B434Cu + (uint)iVar4) * 8)));
        uVar2 = U8(0x800941BCu);
        uVar6 = U32(0x8007F45Cu + (uint)(S16(0x800B434Cu + (uint)iVar4) * 8));
        W8(0x800B43B7u + (uint)iVar4, uVar2);
        W8(0x800B43B6u + (uint)iVar4, uVar2);
        W8(0x800B43B5u + (uint)iVar4, uVar2);
        W32(0x800B43E4u + (uint)iVar4, uVar6);
        FUN_80019ca4(iVar8);
        iVar5 = (int)U32(0x800B6E90u + (uint)(S16(0x800B434Cu + (uint)iVar4) * 4));
        if (iVar5 == 1)
        {
            W32(0x800B4408u + (uint)iVar4, U32(0x8008720Cu + (uint)(S32(0x80093F38) * 4)));
            if (U32(0x8008720Cu + (uint)((S32(0x80093F38) + 1) * 4)) != 0u)
            {
                W32(0x80093F38u, (uint)(S32(0x80093F38) + 1));
                return iVar8;
            }
            W32(0x80093F38u, 0u);
            return iVar8;
        }
        if (iVar5 != 2)
        {
            W32(0x800B4408u + (uint)iVar4, (uint)iVar5);
            return iVar8;
        }
        W32(0x800B4408u + (uint)iVar4, U32(0x80087248u + (uint)(S32(0x80093F3C) * 4)));
        if (U32(0x80087248u + (uint)((S32(0x80093F3C) + 1) * 4)) != 0u)
        {
            W32(0x80093F3Cu, (uint)(S32(0x80093F3C) + 1));
            return iVar8;
        }
        W32(0x80093F3Cu, 0u);
        return iVar8;
    }
}
