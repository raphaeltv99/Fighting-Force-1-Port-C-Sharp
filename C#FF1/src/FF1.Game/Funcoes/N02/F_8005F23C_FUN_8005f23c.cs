// PS1 0x8005F23C  FUN_8005f23c
// Traduzido de: referencia/GAME/8005F23C_FUN_8005f23c.c
// Estados de g_attract_mode (0x80093D08): 2 grava o par de leituras no ring buffer 0x80093D0C
// (indice em 0x80093D10, 8 bytes por entrada); 1 reproduz o buffer (indice em 0x80093D14) e
// longjmp(&DAT_80094298,0) quando acaba ou quando ha entrada, virando SaltoLongoException (T9.0).
// O modo 0 monta cada leitura como ((byte)0x80094114 << 16) | (FUN_8005f5ac(...) & 0xffff) e liga
// DAT_80093CF8 quando a tabela de entrada correspondente esta inativa (-1 / contagem < 1).
// O MIPS grava duas vezes cada leitura (valor cru e depois o composto); o C mostra so a escrita
// final, seguida aqui. DAT_80094114 e lb no assembly (com sinal): o C o declara undefined1, mas o
// sll 16 vem depois do lb, entao entra com sinal (S8); com U8 os bits altos ficavam errados.
// Globais: 0x80093A10, 0x80093A14, 0x80093C14, 0x80093CF8, 0x80093D08, 0x80093D0C, 0x80093D10,
// 0x80093D14, 0x800940B0, 0x80094114, 0x80094288, 0x8009428C, 0x80094298, 0x800B434C, 0x800B435A,
// 0x800B4440 e 0x800B444E.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005F23C)]
    public static void FUN_8005f23c()
    {
        uint uVar2;
        int iVar3;
        uint uVar4;
        int sVar1;

        if (S32(Enderecos.g_attract_mode) == 2)
        {
            uVar2 = (uint)FUN_8005f5ac(S32(Enderecos.pad_ids));
            W32(0x80093A10, (uint)(((int)S8(0x80094114) << 0x10) | (int)(uVar2 & 0xFFFF)));
            uVar2 = (uint)FUN_8005f5ac(S32(0x8009428C));
            W32(0x80093A14, (uint)(((int)S8(0x80094114) << 0x10) | (int)(uVar2 & 0xFFFF)));
            W32(U32(0x80093D0C) + (uint)(S32(0x80093D10) * 8), U32(0x80093A10));
            W32(U32(0x80093D0C) + (uint)(S32(0x80093D10) * 8) + 4, U32(0x80093A14));
            W32(0x80093D10, (uint)(S32(0x80093D10) + 1));
        }
        else
        {
            iVar3 = -1;
            if (S32(Enderecos.g_attract_mode) == 1)
            {
                if (S32(0x80093D14) < S32(0x80093D10) - 1)
                {
                    uVar4 = FUN_8005f050(U32(U32(0x80093D0C) + (uint)(S32(0x80093D14) * 8)));
                    W32(0x80093A10, FUN_8005f234(uVar4));
                    uVar4 = FUN_8005f050(U32(U32(0x80093D0C) + (uint)(S32(0x80093D14) * 8) + 4));
                    W32(0x80093A14, FUN_8005f234(uVar4));
                    W32(0x80093D14, (uint)(S32(0x80093D14) + 1));
                }
                else
                {
                    W32(0x80093A10, 0u);
                    W32(0x80093A14, 0u);
                    FUN_80056ecc();
                    W32(Enderecos.front_guidance_idx, 0xFFFFFFFFu);
                    W8(0x80093CF8, 1);
                    throw new SaltoLongoException(0x80094298, 0);
                }
                sVar1 = FUN_8005f5ac(S32(Enderecos.pad_ids));
                if (sVar1 == 0)
                {
                    sVar1 = FUN_8005f5ac(S32(0x8009428C));
                }
                if (sVar1 == 0)
                {
                    return;
                }
                FUN_80056ecc();
                W32(Enderecos.front_guidance_idx, 0xFFFFFFFFu);
                W8(0x80093CF8, 1);
                throw new SaltoLongoException(0x80094298, 0);
            }
            W8(0x80093CF8, 0);
            if (S16(0x800B434C) == iVar3 || S16(0x800B435A) < 1)
            {
                W8(0x80093CF8, 1);
            }
            uVar2 = (uint)FUN_8005f5ac(S32(Enderecos.pad_ids));
            W32(0x80093A10, (uint)(((int)S8(0x80094114) << 0x10) | (int)(uVar2 & 0xFFFF)));
            W8(0x80093CF8, 0);
            if ((S32(0x800940B0) < 2 || S16(0x800B4440) == -1) || S16(0x800B444E) < 1)
            {
                W8(0x80093CF8, 1);
            }
            uVar2 = (uint)FUN_8005f5ac(S32(0x8009428C));
            W32(0x80093A14, (uint)(((int)S8(0x80094114) << 0x10) | (int)(uVar2 & 0xFFFF)));
            W8(0x80093CF8, 0);
        }
        return;
    }
}
