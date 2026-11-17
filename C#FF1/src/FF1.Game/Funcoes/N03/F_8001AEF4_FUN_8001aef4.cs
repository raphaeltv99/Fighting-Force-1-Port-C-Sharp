// PS1 0x8001AEF4  FUN_8001aef4
// Traduzido de: referencia/GAME/8001AEF4_FUN_8001aef4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Blocos de personagem em 0x800B4318 com passo 0xF4 bytes; o C indexa 0x28(s0) com * 0x3d (palavras)
// e 0x34/0x38/0x50/0x78(s0) com * 0x7a (meias-palavras), que sao as mesmas posicoes em bytes.
// g_chars = 0x800B4318 (addiu v1,v1,17176 em 8001AF20). local_28/local_24 vivem em sp+0x10/sp+0x14 e
// sao passados por endereco a FUN_8001a4d0; por isso ficam na RAM do Quadro, como em F_8004ADA8.
// conferir-ignora: 0x7FFFFFF (o C imprime 0x7ffffff, mas o MIPS usa 0x7fffffe: lui 0x7ff + ori 0xfffe)
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001AEF4)]
    public static void FUN_8001aef4(int param_1)
    {
        using var quadro = new Quadro(56);   // local_28 em sp+0x10, local_24 em sp+0x14
        int iVar1;
        int iVar2 = 0;
        int iVar3 = 0;
        int iVar4;
        int iVar5;
        int iVar7;
        uint puVar6;
        uint p = quadro.Endereco + 0x10;

        iVar1 = param_1 * 0xF4;
        puVar6 = Enderecos.g_chars + (uint)((param_1 * 0x3D) * 4);
        if (S32(0x80093D58) == 4)
        {
            if (S32(0x800B4340 + (uint)((param_1 * 0x3D) * 4)) < -0x2D00000)
            {
                W32(0x800B4340 + (uint)((param_1 * 0x3D) * 4), 0xFD300000u);
            }
            iVar2 = S32(0x800B4340 + (uint)((param_1 * 0x3D) * 4));
            iVar3 = 0x2D00000;
        }
        else if (S32(0x80093D58) == 0x12)
        {
            if (S32(0x800B4340 + (uint)((param_1 * 0x3D) * 4)) < -0x4B00000)
            {
                W32(0x800B4340 + (uint)((param_1 * 0x3D) * 4), 0xFB500000u);
            }
            iVar2 = S32(0x800B4340 + (uint)((param_1 * 0x3D) * 4));
            iVar3 = 0x4B00000;
            goto LAB_8001af94;
        }
LAB_8001af94:
        if (iVar3 < iVar2)
        {
            W32(0x800B4340 + (uint)((param_1 * 0x3D) * 4), (uint)iVar3);
        }
        iVar2 = FUN_80016478((int)S16(0x800B4340 + 2), (int)S16(0x800B4348 + 2), (int)S16(0x800B4434 + 2), (int)S16(0x800B443C + 2));
        iVar7 = S32(0x800B432C + (uint)iVar1);
        iVar3 = S32(0x800B4330 + (uint)iVar1);
        FUN_80011a50(S32(0x80081720 + (uint)((int)S16(0x800B434C + (uint)((param_1 * 0x7A) * 2)) * 4)), puVar6,
                     (int)(0x800BA210u + (uint)(param_1 * 0x7E) * 4));
        W32(p, (uint)FUN_8002371c((int)puVar6));
        if ((((S8(0x800B4390 + (uint)iVar1) != -1) && (S32(p) != 0x8B)) && (S32(p) != 0xAC)) && (S32(p) != 0x4D))
        {
            return;
        }
        iVar4 = iVar3 >> 0xF;
        if ((~U16(0x800B39A0u + (uint)(S32(p) * 2)) & 1) == 0)
        {
            W32(0x800B4338 + (uint)((param_1 * 0x3D) * 4), (uint)(S32(0x800B4338 + (uint)((param_1 * 0x3D) * 4)) + iVar3));
            FUN_8001a4d0((int)puVar6, 0x800B4340u + (uint)((param_1 * 0x3D) * 4), 0x800B4348u + (uint)((param_1 * 0x3D) * 4));
            goto LAB_8001b298;
        }
        W32(p, (uint)(S32(0x800B4340 + (uint)((param_1 * 0x3D) * 4)) +
                      (int)S16(0x800802D0 + (uint)((int)S16(0x800B4350 + (uint)((param_1 * 0x7A) * 2)) * 2)) * iVar4 +
                      (int)S16(0x800806D0 + (uint)((int)S16(0x800B4350 + (uint)((param_1 * 0x7A) * 2)) * 2)) * (iVar7 >> 0xF)));
        W32(p + 4, (uint)((S32(0x800B4348 + (uint)((param_1 * 0x3D) * 4)) -
                           (int)S16(0x800806D0 + (uint)((int)S16(0x800B4350 + (uint)((param_1 * 0x7A) * 2)) * 2)) * iVar4) +
                          (int)S16(0x800802D0 + (uint)((int)S16(0x800B4350 + (uint)((param_1 * 0x7A) * 2)) * 2)) * (iVar7 >> 0xF)));
        FUN_8001ae7c((int)puVar6);
        if ((S32(0x800B4324 + (uint)((param_1 * 0x3D) * 4)) == 0x41) && ((iVar3 = (int)FUN_80023c80(param_1)) != 0))
        {
            W32(p, (uint)S32(0x800B4340 + (uint)((param_1 * 0x3D) * 4)));
            W32(p + 4, (uint)S32(0x800B4348 + (uint)((param_1 * 0x3D) * 4)));
        }
        if (((S16(0x800B4368 + (uint)((param_1 * 0x7A) * 2)) == 0) && (S16(0x800B434C + (uint)((param_1 * 0x7A) * 2)) != 0x33)) &&
            (S32(0x800B4324 + (uint)((param_1 * 0x3D) * 4)) != 0x82))
        {
            FUN_8001a4d0((int)puVar6, p, p + 4);
        }
        if ((S32(0x800940B0) < 2) || (1 < param_1))
        {
            // o C trata este caso com o rotulo LAB_8001b240 dentro do if; em C# o rotulo fica
            // apos o if/else e o caminho normal simplesmente cai nele.
        }
        else
        {
            iVar7 = 1 - param_1;
            iVar3 = FUN_80016478((int)S16(p + 2), (int)S16(p + 6), (int)S16(0x800B4340 + (uint)(iVar7 * 0xF4) + 2),
                                 (int)S16(0x800B4348 + (uint)(iVar7 * 0xF4) + 2));
            iVar5 = S32(p) - S32(0x800B4340 + (uint)((iVar7 * 0x3D) * 4));
            iVar4 = S32(p + 4) - S32(0x800B4348 + (uint)((iVar7 * 0x3D) * 4));
            if ((iVar3 < iVar2) || (S16(0x800B435A + (uint)((iVar7 * 0x7A) * 2)) < 1))
            {
                iVar4 = 0;
                iVar5 = 0;
            }
            if (((uint)iVar5 + 0x3FFFFFFu < 0x7FFFFFEu) && ((uint)iVar4 + 0x3FFFFFFu < 0x7FFFFFEu))
            {
                goto LAB_8001b240;
            }
        }
LAB_8001b240:
        W32(0x800B4340 + (uint)((param_1 * 0x3D) * 4), (uint)S32(p));
        W32(0x800B4348 + (uint)((param_1 * 0x3D) * 4), (uint)S32(p + 4));
        if (S8(0x800B4390 + (uint)iVar1) != -1)
        {
            return;
        }
LAB_8001b298:
        W32(0x80093D54, 0u);
        FUN_8001b2c4(param_1);
        return;
    }
}
