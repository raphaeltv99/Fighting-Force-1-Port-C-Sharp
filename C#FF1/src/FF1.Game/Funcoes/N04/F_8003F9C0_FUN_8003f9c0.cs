// PS1 0x8003F9C0  FUN_8003f9c0
// Traduzido de: referencia/GAME/8003F9C0_FUN_8003f9c0.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8003F9C0)]
    public static void FUN_8003f9c0(int param_1)
    {
        int iVar1;
        uint uVar2;

        W32(0x80091A18, 0u);
        W32(0x80091A3C, S32(0x800B4340));
        W32(0x80091A40, S32(0x800B4348));
        iVar1 = FUN_800163f4(S32(0x800B4340) >> 0x10, S32(0x800B4348) >> 0x10, (int)(S16((uint)(param_1 + 6))), (int)(S16((uint)(param_1 + 0xE))));
        FUN_8003f6ec(param_1);
        if (0x40 < iVar1)
        {
            uVar2 = ((uint)(((int)(((uint)(U16((uint)(param_1 + 0x10)))) << 0x10)) >> 0x15) - 0x40u) & 0x7FFu;
            W32(0x80091A1C, ((short)U16(0x800802D0 + uVar2 * 2)) * 0x200);
            W32(0x80091A20, ((short)U16(0x800806D0 + uVar2 * 2)) * -0x200);
            if ((S16((uint)(param_1 + 0x1E))) == 1)
            {
                W32(0x80091A1C, ((short)U16(0x800802D0 + uVar2 * 2)) * -0x200);
                W32(0x80091A20, ((short)U16(0x800806D0 + uVar2 * 2)) * 0x200);
            }
            if (FUN_8003f670(param_1, S32(0x80091A1C), S32(0x80091A20)))
            {
                W32(0x80091A18, S32(0x80091A18) | 1);
            }
            uVar2 = ((uint)(((int)(((uint)(U16((uint)(param_1 + 0x10)))) << 0x10)) >> 0x15) + 0x40u) & 0x7FFu;
            W32(0x80091A24, ((short)U16(0x800802D0 + uVar2 * 2)) * 0x200);
            W32(0x80091A28, ((short)U16(0x800806D0 + uVar2 * 2)) * -0x200);
            if ((S16((uint)(param_1 + 0x1E))) == 1)
            {
                W32(0x80091A24, ((short)U16(0x800802D0 + uVar2 * 2)) * -0x200);
                W32(0x80091A28, ((short)U16(0x800806D0 + uVar2 * 2)) * 0x200);
            }
            if (FUN_8003f670(param_1, S32(0x80091A24), S32(0x80091A28)))
            {
                W32(0x80091A18, S32(0x80091A18) | 1);
            }
            uVar2 = ((uint)(((int)(((uint)(U16((uint)(param_1 + 0x10)))) << 0x10)) >> 0x15) - 0x70u) & 0x7FFu;
            W32(0x80091A2C, ((short)U16(0x800802D0 + uVar2 * 2)) * 0x384);
            W32(0x80091A30, ((short)U16(0x800806D0 + uVar2 * 2)) * -0x384);
            if ((S16((uint)(param_1 + 0x1E))) == 1)
            {
                W32(0x80091A2C, ((short)U16(0x800802D0 + uVar2 * 2)) * -0x384);
                W32(0x80091A30, ((short)U16(0x800806D0 + uVar2 * 2)) * 0x384);
            }
            if (FUN_8003f670(param_1, S32(0x80091A2C), S32(0x80091A30)))
            {
                W32(0x80091A18, S32(0x80091A18) | 2);
            }
            uVar2 = ((uint)(((int)(((uint)(U16((uint)(param_1 + 0x10)))) << 0x10)) >> 0x15) + 0x70u) & 0x7FFu;
            W32(0x80091A34, ((short)U16(0x800802D0 + uVar2 * 2)) * 0x384);
            W32(0x80091A38, ((short)U16(0x800806D0 + uVar2 * 2)) * -0x384);
            if ((S16((uint)(param_1 + 0x1E))) == 1)
            {
                W32(0x80091A34, ((short)U16(0x800802D0 + uVar2 * 2)) * -0x384);
                W32(0x80091A38, ((short)U16(0x800806D0 + uVar2 * 2)) * 0x384);
            }
            if (FUN_8003f670(param_1, S32(0x80091A34), S32(0x80091A38)))
            {
                W32(0x80091A18, S32(0x80091A18) | 4);
            }
        }
        FUN_8003f81c(param_1);
        if ((S16((uint)(param_1 + 0x1E))) == 0)
        {
            FUN_8003f5a0(unchecked((int)Enderecos.g_chars), param_1, (S32((uint)(param_1 + 4))) + S32(0x80091A1C), (S32((uint)(param_1 + 0xC))) + S32(0x80091A20));
            FUN_8003f5a0(unchecked((int)Enderecos.g_chars), param_1, (S32((uint)(param_1 + 4))) + S32(0x80091A24), (S32((uint)(param_1 + 0xC))) + S32(0x80091A28));
            FUN_8003f5a0(unchecked((int)Enderecos.g_chars), param_1, (S32((uint)(param_1 + 4))) + S32(0x80091A2C), (S32((uint)(param_1 + 0xC))) + S32(0x80091A30));
            FUN_8003f5a0(unchecked((int)Enderecos.g_chars), param_1, (S32((uint)(param_1 + 4))) + S32(0x80091A34), (S32((uint)(param_1 + 0xC))) + S32(0x80091A38));
        }
        // FUN_8006a0f8 e stub de 8 bytes (jr ra): os argumentos do C nao tem efeito.
        // C: FUN_8006a0f8(param[4]+DAT_80091a2c, param[8], param[0xC]+DAT_80091a30, 0xff00)
        FUN_8006a0f8();
        // C: FUN_8006a0f8(param[4]+DAT_80091a34, param[8], param[0xC]+DAT_80091a38, 0xff00)
        FUN_8006a0f8();
        // C: FUN_8006a0f8(param[4]+DAT_80091a1c, param[8], param[0xC]+DAT_80091a20, 0xffffff)
        FUN_8006a0f8();
        // C: FUN_8006a0f8(param[4]+DAT_80091a24, param[8], param[0xC]+DAT_80091a28, 0xffffff)
        FUN_8006a0f8();
        return;
    }
}
