// PS1 0x800341A0  FUN_800341a0
// Traduzido de: referencia/GAME/800341A0_FUN_800341a0.c
// Sem o bit 0x800 de 0x800B4334, toca o som 0x7B (volume 0xFF). Com o bit, incrementa a
// entrada da arma em uso (byte +2 do registro 0x800B4394+param_1*0xF4; g_weapons 0x8009A3C8)
// e chama FUN_80017e30(param_1) — o a0 ainda e param_1 no jal (MIPS 0x80034214; o C omite args).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800341A0)]
    public static void FUN_800341a0(int param_1)
    {
        if ((S32(0x800B4334u + (uint)(param_1 * 0x3D * 4)) & 0x800) == 0)
        {
            FUN_80056670(0x7B, 0xFF, 0x1800);
        }
        else
        {
            int iVar1 = S8(0x800B4394u + (uint)(param_1 * 0xF4) + 2);
            if (iVar1 != -1)
            {
                uint slot = Enderecos.g_weapons + (uint)(iVar1 * 9 * 4);
                W32(slot, U32(slot) + 1);
                FUN_80017e30(param_1);
            }
        }
        return;
    }
}
