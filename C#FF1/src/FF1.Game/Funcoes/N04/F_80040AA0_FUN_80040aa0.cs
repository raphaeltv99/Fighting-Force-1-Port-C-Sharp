// PS1 0x80040AA0  FUN_80040aa0
// Traduzido de: referencia/GAME/80040AA0_FUN_80040aa0.c
// Conjunto do estagio: area 0x42 e registro dos modelos/texturas do nivel.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80040AA0)]
    public static void FUN_80040aa0()
    {
        FUN_80061448(0x42, U32(0x80094844u));
        W32(0x80094844u, U32(0x80094844u) + U32(0x800947D0u));
        FUN_8005ff2c(0x80091A48u, 0x377, 0);   // s_TARGET_MOD_80091a48
        FUN_8005ff2c(0x80091A54u, 0x378, 0);   // s_TARGETG_MOD_80091a54
        FUN_8005ff2c(0x80091A60u, 0x35C, 0);   // s_SHADOW_MOD_80091a60
        FUN_8005ff2c(0x80091A6Cu, 0x1C6, 0x22);   // s_FRONTB01_MOD_80091a6c
        FUN_8005ff2c(0x80091A7Cu, 0x1C7, 0x22);   // s_FRONTB02_MOD_80091a7c
        FUN_8005ff2c(0x80091A8Cu, 0x1C8, 0x22);   // s_FRONTB04_MOD_80091a8c
        FUN_8005ff2c(0x80091A9Cu, 0x1C9, 0x22);   // s_LAMPL01_MOD_80091a9c
        FUN_8005ff2c(0x80091AA8u, 0x1CA, 0x22);   // s_LAMPL02_MOD_80091aa8
        FUN_8005ff2c(0x80091AB4u, 0x1CB, 0x22);   // s_LAMPR01_MOD_80091ab4
        FUN_8005ff2c(0x80091AC0u, 0x340, 0x46);   // s_AIRLINER_MOD_80091ac0
        FUN_8005ff2c(0x80091AD0u, 0x341, 0x46);   // s_HELCOP_MOD_80091ad0
        FUN_8005ff2c(0x80091ADCu, 0x234, 0x46);   // s_ROTOR_MOD_80091adc
        FUN_800600f0(0x80091AE8u, 0x342, 0x46);   // s_HELISHAD_MOD_80091ae8
        FUN_8005ff2c(0x80091AF8u, 0x343, 0x46);   // s_POLICAR1_MOD_80091af8
        FUN_8005ff2c(0x80091B08u, 0x344, 0x46);   // s_POLICAR2_MOD_80091b08
        FUN_800600f0(0x80091B18u, 0x345, 0x46);   // s_CARSHAD1_MOD_80091b18
        FUN_8005ff2c(0x80091B28u, 0x346, 0x46);   // s_LIGHT1_MOD_80091b28
        FUN_8005ff2c(0x80091B34u, 0x347, 0x46);   // s_LIGHT2_MOD_80091b34
        FUN_8005ff2c(0x80091B40u, 0x348, 0x46);   // s_LIGHT3_MOD_80091b40
        FUN_8001721c(0x80091B4Cu, 0);   // s_HAWK_ADT_80091b4c
        FUN_8001721c(0x80091B58u, 1);   // s_MACE_ADT_80091b58
        FUN_8001721c(0x80091B64u, 2);   // s_SMASHER_ADT_80091b64
        FUN_8001721c(0x80091B70u, 3);   // s_ALANA_ADT_80091b70
        FUN_80060110(0x80091B7Cu, 0, 0x24);   // s_HAWK_ACH_80091b7c
        FUN_80060110(0x80091B88u, 1, 0x25);   // s_MACE_ACH_80091b88
        FUN_80060110(0x80091B94u, 2, 0x26);   // s_SMASHER_ACH_80091b94
        FUN_80060110(0x80091BA0u, 3, 0x27);   // s_ALANA_ACH_80091ba0
        return;
    }
}
