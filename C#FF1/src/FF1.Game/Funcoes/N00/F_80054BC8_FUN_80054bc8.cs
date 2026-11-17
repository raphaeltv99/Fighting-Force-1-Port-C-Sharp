// PS1 0x80054BC8  FUN_80054bc8
// Traduzido de: referencia/GAME/80054BC8_FUN_80054bc8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80054BC8)]
    public static byte FUN_80054bc8(int param_1)
    {
        if (param_1 != 0)
        {
            if (param_1 == 1)
            {
                return (byte)1;
            }
            if (((((((param_1 != 2) && (param_1 != 3)) && (param_1 != 4)) && ((param_1 != 5) && (param_1 != 0x20))) && ((param_1 != 0x23) && ((param_1 != 0x24) && (param_1 != 0x25)))) && (param_1 != 0x26)) && ((param_1 != 0x27) && (param_1 != 0x42)))
            {
                if ((param_1 == 0x18) || (param_1 == 0x19))
                {
                    return (byte)2;
                }
                if (param_1 == 0xA6)
                {
                    return (byte)3;
                }
                if ((param_1 != 0x1A) && (param_1 != 0x1B))
                {
                    return (byte)((-(param_1 == 0x43 ? 1 : 0)) & 5);
                }
                return (byte)4;
            }
        }
        return (byte)1;
    }
}
