// PS1 0x8004BE84  FUN_8004be84
// Traduzido de: referencia/GAME/8004BE84_FUN_8004be84.c
// Guarda param_1 em 0x800947EC (DAT_800947ec) e despacha o tratador do slot. Se o byte +0x77
// (DAT_800b438f) e zero: com HP (+0x42) <= 0 chama FUN_8001b8dc(param_1) e retorna (o C omite o
// argumento, mas o MIPS chega ao jal com a0 = param_1, intocado desde a entrada). Senao incrementa o
// byte e, quando ele passa de 0x3C (ampliado por sll 24/sra 24), libera o slot:
// g_chars[param_1*0x3d] = 0 e +0x34 (DAT_800b434c) = 0xFFFF. Caso contrario chama
// *(S32(slot+0xA0) + S32(slot+0xC) * 4) via Despacho.Chamar, com a0 = param_1 (jalr sem preparo de
// argumentos; a0 continua param_1).
// Globais: 0x800947EC; 0x800B4318 (g_chars); 0x800B4324 (+0xC); 0x800B434C (+0x34);
//   0x800B435A (+0x42); 0x800B438F (+0x77, byte S8); 0x800B43B8 (+0xA0, tabela de tratadores).
// Constantes: 0xf4, 0x3d, 0x7a, 1, 0x3c, 0x1000000, 0x18, 0xffff, 4, 0x3d (limite 61).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004BE84)]
    public static void FUN_8004be84(int param_1)
    {
        uint slot = 0x800B4318u + unchecked((uint)param_1) * 0xF4u; // C: iVar1 = param_1 * 0xf4
        W32(0x800947ECu, unchecked((uint)param_1));
        if (S8(slot + 0x77u) == 0)
        {
            if (S16(slot + 0x42u) < 1)
            {
                FUN_8001b8dc(param_1);
                return;
            }
        }
        else
        {
            int iVar2 = S8(slot + 0x77u) + 1;
            W8(slot + 0x77u, unchecked((byte)iVar2));
            if (unchecked((sbyte)iVar2) > 0x3C) // C: 0x3c < iVar2 * 0x1000000 >> 0x18
            {
                W32(slot, 0u);
                W16(slot + 0x34u, 0xFFFF);
                return;
            }
        }
        Despacho.Chamar(U32(unchecked((uint)S32(slot + 0xA0u)) + unchecked((uint)(S32(slot + 0xCu) * 4))), unchecked((uint)param_1));
    }
}
