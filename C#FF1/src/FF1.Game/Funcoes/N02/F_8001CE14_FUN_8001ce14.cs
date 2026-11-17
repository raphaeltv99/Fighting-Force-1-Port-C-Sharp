// PS1 0x8001CE14  FUN_8001ce14
// Traduzido de: referencia/GAME/8001CE14_FUN_8001ce14.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// g_chars: 0xF4 bytes por personagem (sll/subu/sll/addu/sll em 0x8001CE18-0x8001CE34) e &g_chars + param_1*0x3d.
// O C mostra "(ushort)X - 0x2c < 2", mas o assembly usa sltiu (intervalo 0x2C..0x2D): comparação sem sinal.
// O if externo tem vírgula (uVar2 = 0 antes do teste == 0x2e): reescrito com bool (doc 03, 7.2).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001CE14)]
    public static uint FUN_8001ce14(int param_1)
    {
        short sVar1;
        uint uVar2 = 0u;   // 0 do operador vírgula; todo caminho que retorna reatribui
        bool cond;

        cond = (uint)(U16(0x800B434C + (uint)((param_1 * 0x7A) * 2)) - 0x2C) < 2u;
        if (!cond)
        {
            // vírgula: uVar2 = 0 antes de testar o estado 0x2e
            uVar2 = 0u;
            cond = S16(0x800B434C + (uint)((param_1 * 0x7A) * 2)) == 0x2E;
        }
        if (cond)
        {
            sVar1 = S16(0x800B4370 + (uint)((param_1 * 0x7A) * 2));
            if (sVar1 == -1)
            {
                uVar2 = 0u;
            }
            else
            {
                W16(0x800B4370 + (uint)((param_1 * 0x7A) * 2), (ushort)0xFFFF);
                W16(0x800B4370 + (uint)((sVar1 * 0x7A) * 2), (ushort)0xFFFF);
                FUN_80019f00(Enderecos.g_chars + (uint)((param_1 * 0x3D) * 4),
                             (int)U32(0x800B3BE8 + (uint)(S16(0x800B434C + (uint)((param_1 * 0x7A) * 2)) * 4)), 0x119);
                uVar2 = 1u;
            }
        }
        return uVar2;
    }
}
