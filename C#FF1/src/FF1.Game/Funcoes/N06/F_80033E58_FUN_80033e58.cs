// PS1 0x80033E58  FUN_80033e58
// Traduzido de: referencia/GAME/80033E58_FUN_80033e58.c
// Com a flag 0x800 (word 0x800B4334 + param_1*0xF4) limpa: le a posicao por FUN_8001b9f4(param_1, 8, &local),
// emite a particula 0x361 em FUN_8001697c, chama FUN_8003124c 4 vezes e FUN_80031164 12 vezes com o angulo
// short do slot (+0x38 = 0x800B4350 + param_1*0xF4) e toca o som 0x3B (vol 0xFF, tom 0x1800).
// Com a flag ligada chama FUN_80032ee0(param_1) (a0 = param_1 no MIPS, omitido no C).
// Equivalencias: (&DAT_800b4334)[param_1 * 0x3d] = word 0x800B4334 + param_1*0x3D*4;
//   (&DAT_800b4350)[param_1 * 0x7a] = short 0x800B4350 + param_1*0xF4 (slot+0x38).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80033E58)]
    public static void FUN_80033e58(int param_1)
    {
        if ((S32(0x800B4334u + (uint)(param_1 * 0x3D * 4)) & 0x800) == 0)
        {
            using var quadro = new Quadro(0x28); // C: local_30, local_2c, local_28 (sp+0x18..0x20)
            FUN_8001b9f4(param_1, 8, quadro.Endereco + 0x18u);
            int local30 = unchecked((int)U32(quadro.Endereco + 0x18u));
            int local2c = unchecked((int)U32(quadro.Endereco + 0x1Cu));
            int local28 = unchecked((int)U32(quadro.Endereco + 0x20u));
            FUN_8001697c(0x361, local30, local2c, local28);

            short sVar1 = S16(0x800B4350u + (uint)(param_1 * 0xF4));
            int iVar2 = 0;
            do
            {
                FUN_8003124c(param_1, unchecked((uint)local30), unchecked((uint)local2c),
                             unchecked((uint)local28), sVar1);
                iVar2++;
            } while (iVar2 < 4);

            iVar2 = 0;
            do
            {
                FUN_80031164(param_1, unchecked((uint)local30), unchecked((uint)local2c),
                             unchecked((uint)local28), sVar1);
                iVar2++;
            } while (iVar2 < 0xC);

            FUN_80056670(0x3B, 0xFF, 0x1800);
        }
        else
        {
            FUN_80032ee0(param_1);
        }
    }
}
