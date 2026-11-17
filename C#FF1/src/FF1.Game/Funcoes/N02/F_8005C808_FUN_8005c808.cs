// PS1 0x8005C808  FUN_8005c808
// Traduzido de: referencia/GAME/8005C808_FUN_8005c808.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: 0x8008010C, 0x8008D4BC, 0x8009A628, 0x8009ACD6, 0x8009AD0A, 0x8009AD4C, 0x8009AD5A,
// 0x8009AD76, 0x8009AD78, 0x8009AD94, 0x8009AD9C e 0x8009ADCE.
// Moldura original de 48 bytes (addiu sp,sp,-48): local_20..local_14 ficam em sp+0x10..sp+0x1C e sao
// preenchidos por FUN_800120bc (os quatro writes em a3 = sp+0x10); as leituras de local_1c/local_18/
// local_14 saem da RAM do Quadro, porque o C as ve como variaveis.
// Terceiro argumento de FUN_80012390 (0x98) e de FUN_80012594 (0x98 ou 0): vai em a2 e as versoes
// portadas declararam 2 parametros, como no C de referencia das duas callees.
// O segundo bloco "if 0x36F" do C (dentro do ramo de 0x240) e inalcancavel: 0x36F ja casou antes;
// foi mantido para ficar 1:1 com o C (o assembly 0x8005CC94..0x8005CCD0 tem o mesmo bloco morto).
// Os goto LAB_8005ccf0/LAB_8005ccd4/LAB_8005ccfc apontam para dentro de blocos (CS0159): viraram o
// bool chamar (todos os caminhos que caem em LAB_8005ccf0 chamam FUN_80012594 com uVar2 = 0x98).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005C808)]
    public static void FUN_8005c808(uint param_1)   // param_1: int*
    {
        using var quadro = new Quadro(0x30);
        short sVar1;
        int iVar3;
        uint p = quadro.Endereco + 0x10;
        bool chamar;

        iVar3 = S32(param_1);
        FUN_80010040();
        FUN_8005c740(param_1);
        FUN_800120bc(0u, 0, 0u, p);
        if (S32(p + 0xC) == 0)
        {
            chamar = false;
            if (((uint)iVar3 - 0x35Eu) < 3u)
            {
                W32(p, S32(p) + -0xC);
                W32(p + 4, S32(p + 4) + -8);
                FUN_80012390(p, (int)S16(0x8009A628 + (uint)(iVar3 * 2)));
            }
            else if (iVar3 == 0x365)
            {
                W32(p + 0xC, 0x180);
            }
            else if (iVar3 == 0x366)
            {
                W32(p + 0xC, 0x180);
                W32(0x8008D4BC, (((S16(param_1 + 0x16) * -2) + 0x20) * 0x10101) + 0x2C000000);
                iVar3 = (int)S16(0x8009AD0A + (uint)(S16(param_1 + 0x16) * 2));
                chamar = true;
            }
            else if (iVar3 == 0x367)
            {
                W32(p + 0xC, 0x200);
                W32(0x8008D4BC, ((0x20 - S16(param_1 + 0x16)) * 0x10101) + 0x2C000000);
                iVar3 = (int)S16(0x8009AD0A + (uint)((((int)((uint)U16(param_1 + 0x16) << 0x10)) >> 0x11) * 2));
                chamar = true;
            }
            else if (iVar3 == 0x368)
            {
                W32(p + 0xC, 0x200);
                W32(0x8008D4BC, ((0x20 - S16(param_1 + 0x16)) * 0x100) + 0x2C000000);
                iVar3 = (int)S16(0x8009AD0A + (uint)((((int)((uint)U16(param_1 + 0x16) << 0x10)) >> 0x11) * 2));
                chamar = true;
            }
            else if (iVar3 == 0x36F)
            {
                W32(p + 0xC, 0x200);
                iVar3 = (int)S16(0x8009AD94 + (uint)(S16(param_1 + 0x16) * 2));
                chamar = true;
            }
            else if (iVar3 == 0x369)
            {
                W32(p + 0xC, 0x200);
                W32(0x8008D4BC, 0x2C303030);
                iVar3 = (int)S16(0x8009AD78 + (uint)((((int)((uint)U16(param_1 + 0x16) << 0x10)) >> 0x11) * 2));
                chamar = true;
            }
            else if (iVar3 == 0x36A)
            {
                W32(p + 0xC, 0x200);
                W32(0x8008D4BC, 0x2C303030);
                iVar3 = (int)S16(0x8009AD78 + (uint)((((int)((uint)U16(param_1 + 0x16) << 0x10)) >> 0x12) * 2));
                chamar = true;
            }
            else if (iVar3 == 0x36D)
            {
                W32(p + 8, S32(p + 8) + -0x10);
                W32(p + 0xC, S32(0x8008010C + (uint)(S16(param_1 + 0x16) * 4)));
                W32(0x8008D4BC, 0x2C608080);
                iVar3 = (int)S16(0x8009ADCE + (uint)(S16(param_1 + 0x16) * 2));
                chamar = true;
            }
            else if (iVar3 == 0x370)
            {
                W32(p + 0xC, 0x200);
                W32(0x8008D4BC, 0x2C303030);
                iVar3 = (int)S16(0x8009AD9C + (uint)((((int)((uint)U16(param_1 + 0x16) << 0x10)) >> 0x11) * 2));
                chamar = true;
            }
            else if (iVar3 == 0x371)
            {
                W32(p + 0xC, 0x80);
                sVar1 = (short)(S16(param_1 + 0x16) + 1);
                W16(param_1 + 0x16, sVar1);
                if (sVar1 == 7)
                {
                    W32(param_1, -1);
                }
            }
            else if (iVar3 == 0x361)
            {
                W32(p + 0xC, 0x100);
                iVar3 = (int)S16(0x8009ACD6 + (uint)(S16(param_1 + 0x16) * 2));
                chamar = true;
            }
            else if (iVar3 == 0x362)
            {
                W32(p + 0xC, 0x100);
                iVar3 = (int)S16(0x8009AD4C + (uint)(S16(param_1 + 0x16) * 2));
                chamar = true;
            }
            else if (iVar3 == 0x23F)
            {
                W32(0x8008D4BC, (((S16(param_1 + 0x16) * -4) + 0x40) * 0x4081) + 0x2C000000);
                W32(p + 0xC, (S16(param_1 + 0x16) * 0x20) + 0x100);
                iVar3 = (int)S16(0x8009AD5A);
                chamar = true;
            }
            else if (iVar3 == 0x240)
            {
                W32(0x8008D4BC, ((0x20 - ((int)((uint)U16(param_1 + 0x16) << 0x10) >> 0x11)) * 0x10101) + 0x2C000000);
                W32(p + 0xC, (S16(param_1 + 0x16) * 0x20) + 0x100);
                iVar3 = (int)S16(0x8009AD76);
                chamar = true;
            }
            else if (iVar3 == 0x36F)
            {
                // bloco morto do C (0x36F ja casou acima); mantido 1:1
                W32(p + 0xC, 0x180);
                W32(0x8008D4BC, (((S16(param_1 + 0x16) * -4) + 0x40) * 0x10101) + 0x2C000000);
                iVar3 = (int)S16(0x8009AD94 + (uint)(S16(param_1 + 0x16) * 2));
                chamar = true;
            }
            if (chamar)
            {
                // LAB_8005ccf0 / LAB_8005ccd4: uVar2 = 0x98 vai em a2 (nao lido pela callee)
                FUN_80012594(p, iVar3);
            }
        }
        FUN_80010028();
        return;
    }
}
