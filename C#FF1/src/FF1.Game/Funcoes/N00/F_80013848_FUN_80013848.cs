// PS1 0x80013848  FUN_80013848
// Traduzido de: referencia/GAME/80013848_FUN_80013848.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80013848)]
    public static void FUN_80013848()
    {
        // local_28 e local_10 são o 5º elemento de local_38 e local_20 na pilha (só escritas no C): o Quadro
        // copia a disposição da pilha (lote 5; 05_TRADUTOR, seção 7). Um índice 4 lê o mesmo que no PS1.
        using var quadro = new Quadro(44);   // locais com endereço: local_38 +0x0, local_28 +0x10, local_20 +0x18, local_10 +0x28
        uint pbVar1;   // byte*
        int iVar2;
        uint puVar3;   // uint*

        W32(quadro.Endereco, S32(0x8008D4E0));
        W32(quadro.Endereco + 1 * 4, S32(0x8008D4E4));
        W32(quadro.Endereco + 2 * 4, S32(0x8008D4E8));
        W32(quadro.Endereco + 3 * 4, S32(0x8008D4EC));
        W32(quadro.Endereco + 0x10, S32(0x8008D4F0));
        W32(quadro.Endereco + 0x18, S32(0x8008D4F4));
        W32(quadro.Endereco + 0x18 + 1 * 4, S32(0x8008D4F8));
        W32(quadro.Endereco + 0x18 + 2 * 4, S32(0x8008D4FC));
        W32(quadro.Endereco + 0x18 + 3 * 4, S32(0x8008D500));
        W32(quadro.Endereco + 0x28, S32(0x8008D504));
        iVar2 = 0;
        puVar3 = Enderecos.g_chars;
        pbVar1 = 0x800B438Fu;
        do
        {
            W8(pbVar1 + 0x71, (byte)0);
            W8(pbVar1 + 0x72, (byte)0);
            W8(pbVar1 + 0x73, (byte)0);
            W8(pbVar1 + 0x74, (byte)0);
            W32(puVar3, 0u);
            W8(pbVar1 - 0x73, (byte)0xFF);
            W8(pbVar1 - 0x72, (byte)0xFF);
            W8(pbVar1 - 0x71, (byte)0xFF);
            W8(pbVar1 - 0x70, (byte)0xFF);
            W8(pbVar1 - 0x6F, (byte)0);
            W8(pbVar1 - 0x6E, (byte)0);
            W8(pbVar1 - 0x6D, (byte)0);
            W8(pbVar1 - 0x6C, (byte)0);
            W8(pbVar1 - 0x6B, (byte)0x45);
            W8(pbVar1 - 0x6A, (byte)0);
            W8(pbVar1 - 0x69, (byte)0);
            W8(pbVar1 - 0x68, (byte)0);
            W8(pbVar1 - 0x2D, (byte)0);
            W8(pbVar1 - 0x2C, (byte)0);
            W8(pbVar1 - 1, (byte)0);
            W8(pbVar1 - 3, (byte)0xFF);
            W8(pbVar1 + 1, (byte)0xFF);
            W8(pbVar1 + 6, (byte)0xFF);
            W8(pbVar1 + 7, (byte)0xFF);
            W8(pbVar1 - 0x41, (byte)0);
            W8(pbVar1 - 0x40, (byte)0);
            W8(pbVar1 - 0x3F, (byte)0);
            W8(pbVar1 - 0x3E, (byte)0);
            W8(pbVar1 - 0x3D, (byte)0);
            W8(pbVar1 - 0x3C, (byte)0);
            W8(pbVar1 - 0x3B, (byte)0);
            W8(pbVar1 - 0x3A, (byte)0);
            if (1 < iVar2)
            {
                W8(pbVar1 - 0x43, (byte)0xFF);
                W8(pbVar1 - 0x42, (byte)0xFF);
            }
            iVar2 = iVar2 + 1;
            puVar3 = puVar3 + 61 * 4;
            W8(pbVar1, (-(S16(pbVar1 - 0x35) < 1 ? 1 : 0)) & 0x3E);
            pbVar1 = pbVar1 + 0xF4;
        } while (iVar2 < 8);
        memset(0x800BA210u, 0, 0xFC0);
        iVar2 = (int)S16(0x800B434C);
        if (iVar2 != -1)
        {
            W32(0x800B43CC, 0x800A8588u);
            W32(0x800B43D0, 0u);
            W8(0x800A858D, (byte)(U32(quadro.Endereco + (uint)(iVar2 * 4))));
            W8(0x800A858F, (byte)(U32(quadro.Endereco + 0x18 + (uint)(iVar2 * 4))));
            W32(0x800B4408, U32(0x800B6E90 + (uint)(iVar2 * 4)));
        }
        // C: if ((DAT_800940b0 == 2) && (iVar2 = (int)DAT_800b4440, iVar2 != -1)) — operador vírgula:
        // a atribuição só roda se a primeira condição for verdadeira (doc 03, 7.2).
        bool cond = S32(0x800940B0) == 2;
        if (cond)
        {
            iVar2 = (int)S16(0x800B4440);   // lh no assembly (0x800139C4)
            cond = iVar2 != -1;
        }
        if (cond)
        {
            W32(0x800B44C0, 0x800A85B0u);
            W32(0x800B44C4, 0u);
            W8(0x800A85B5, (byte)(U32(quadro.Endereco + (uint)(iVar2 * 4))));
            W8(0x800A85B7, (byte)(U32(quadro.Endereco + 0x18 + (uint)(iVar2 * 4))));
            W32(0x800B44FC, U32(0x800B6E90 + (uint)(iVar2 * 4)));
        }
        return;
    }
}
