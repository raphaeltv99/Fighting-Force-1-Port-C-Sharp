// Entradas no meio de funções que o jogo armazena como ponteiros de callback.
// Não pertencem à fila das 931 funções: cada endereço precisa de prova direta no MIPS.
namespace FF1.Game;

public static partial class Jogo
{
    // FUN_8005748c registra este rótulo em VSyncCallback.
    // 8006467C: jr ra; 80064680: addu v0,zero,zero.
    [Ps1(0x8006467C)]
    public static uint LAB_8006467c() => 0;

    // Entrada gravada por FUN_8003bb1c nas tabelas 0x800BC090/0x800BC0A0..A8.
    // O bloco independente vai de 8002CDE0 a 8002CE68 e recebe a estrutura em a0.
    [Ps1(0x8002CDE0)]
    public static uint LAB_8002cde0(uint param_1)
    {
        short contador = S16(param_1 + 0x16);
        if (contador == 0)
        {
            W16(param_1 + 0x1C, U16(param_1 + 6));
            W16(param_1 + 0x1A, U16(param_1 + 0x0E));
        }
        if (contador > 0)
            W16(param_1 + 0x16, unchecked((ushort)(contador - 1)));

        uint alternancia = (uint)(U16(param_1 + 0x16) & 1);
        W32(param_1 + 4, unchecked((uint)((S16(param_1 + 0x1C) + (alternancia << 4)) << 16)));
        uint retorno = alternancia << 3;
        W32(param_1 + 0x0C, unchecked((uint)((S16(param_1 + 0x1A) + retorno) << 16)));
        return retorno;
    }

    // Entrada gravada por FUN_8003bb1c nas tabelas 0x800BE5E0/E4/F8/FC.
    // Bloco independente 8002BEC0–8002BFA4, com a estrutura em a0.
    [Ps1(0x8002BEC0)]
    public static uint LAB_8002bec0(uint param_1)
    {
        int amplitude = S16(param_1 + 0x18);
        int indice = S16(param_1 + 0x10);
        int deltaX = unchecked(amplitude * S16(0x800802D0u + (uint)(indice * 2))) >> 1;
        W32(param_1 + 4, unchecked(U32(param_1 + 4) + (uint)deltaX));
        int deltaZ = unchecked(amplitude * S16(0x800806D0u + (uint)(indice * 2))) >> 1;
        W32(param_1 + 0x0C, unchecked(U32(param_1 + 0x0C) - (uint)deltaZ));

        short velocidadeY = S16(param_1 + 0x20);
        if (velocidadeY >= -255)
        {
            velocidadeY = unchecked((short)(velocidadeY - 2));
            W16(param_1 + 0x20, unchecked((ushort)velocidadeY));
        }
        int y = unchecked(S32(param_1 + 8) - (velocidadeY << 15));
        W32(param_1 + 8, unchecked((uint)y));
        if (y > 0)
            W32(param_1, 0xFFFFFFFF);

        short contador = S16(param_1 + 0x1A);
        uint retorno = unchecked((uint)(contador + 1));
        if (contador < 63)
            W16(param_1 + 0x1A, unchecked((ushort)(contador + 1)));
        return retorno;
    }

    // Entrada gravada por FUN_8003bb1c em 0x800BCCFC/0x800BCD00.
    // Bloco independente 8002B28C–8002B2B0.
    [Ps1(0x8002B28C)]
    public static uint LAB_8002b28c(uint param_1)
    {
        if (S16(param_1 + 0x16) == 6)
            W32(param_1, 0xFFFFFFFF);
        uint retorno = (uint)U16(param_1 + 0x16) + 1;
        W16(param_1 + 0x16, unchecked((ushort)retorno));
        return retorno;
    }

    // Entrada gravada por FUN_8003bb1c em 0x800BEF58/0x800BEF5C.
    // Bloco independente 8002B120–8002B14C.
    [Ps1(0x8002B120)]
    public static uint LAB_8002b120(uint param_1)
    {
        ushort contador = unchecked((ushort)(U16(param_1 + 0x16) + 1));
        W16(param_1 + 0x16, contador);
        if (unchecked((short)contador) >= 8)
            W32(param_1, 0xFFFFFFFF);
        return 0xFFFFFFFF;
    }

    // Entrada gravada por FUN_8003bb1c nas tabelas 0x800BCCF0..F8 e 0x800BCD3C..4C.
    // Bloco independente 8002AC8C–8002ACE4.
    [Ps1(0x8002AC8C)]
    public static uint LAB_8002ac8c(uint param_1)
    {
        W16(param_1 + 0x10, U16(0x8008D490));
        int y = unchecked(S32(param_1 + 8) - (S16(param_1 + 0x20) << 16));
        W32(param_1 + 8, unchecked((uint)y));
        W16(param_1 + 0x20, unchecked((ushort)(U16(param_1 + 0x20) + 1)));
        if (y < unchecked((int)0xE0000000))
            W32(param_1, 0xFFFFFFFF);
        return 0xFFFFFFFF;
    }

    // Entrada gravada por FUN_8003bb1c em 0x800BF378.
    // Bloco independente 8002AE10–8002AE60.
    [Ps1(0x8002AE10)]
    public static uint LAB_8002ae10(uint param_1)
    {
        ushort idade = unchecked((ushort)(U16(param_1 + 0x16) + 1));
        W16(param_1 + 0x16, idade);
        if (unchecked((short)idade) >= 14)
            W32(param_1, 0xFFFFFFFF);

        ushort contador = unchecked((ushort)(U16(param_1 + 0x1A) + 1));
        W16(param_1 + 0x1A, contador);
        int delta = unchecked((int)((uint)contador << 16)) >> 1;
        W32(param_1 + 8, unchecked(U32(param_1 + 8) - (uint)delta));
        return unchecked((uint)delta);
    }
}
