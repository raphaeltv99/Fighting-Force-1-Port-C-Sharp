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

    // ===== T11.4: demais entradas que FUN_8003bb1c grava como callbacks (blocos folha, sem jal). =====
    // Seno/cosseno em 0x800802D0/0x800806D0, indexados por halfword (lh com índice com sinal).
    private static short TabelaSeno(int indiceBytes) => S16(unchecked(0x800802D0u + (uint)indiceBytes));
    private static short TabelaCosseno(int indiceBytes) => S16(unchecked(0x800806D0u + (uint)indiceBytes));

    // Contador em +0x16; ao atingir o limite marca o objeto (+0) com -1. O addiu v0,zero,-1 está no
    // delay slot do bne, então o retorno é sempre -1.
    private static uint ContarAteLimite(uint objeto, int limite)
    {
        ushort contador = unchecked((ushort)(U16(objeto + 0x16) + 1));
        W16(objeto + 0x16, contador);
        if (unchecked((short)contador) >= limite)
            W32(objeto, 0xFFFFFFFF);
        return 0xFFFFFFFF;
    }

    // 8002A974: jr ra; nop. Não altera v0.
    [Ps1(0x8002A974)]
    public static void LAB_8002a974(uint param_1)
    {
    }

    // Bloco 8002AE64–8002AEB4: igual a 8002AE10 com limite 28.
    [Ps1(0x8002AE64)]
    public static uint LAB_8002ae64(uint param_1)
    {
        ushort idade = unchecked((ushort)(U16(param_1 + 0x16) + 1));
        W16(param_1 + 0x16, idade);
        if (unchecked((short)idade) >= 28)
            W32(param_1, 0xFFFFFFFF);

        ushort contador = unchecked((ushort)(U16(param_1 + 0x1A) + 1));
        W16(param_1 + 0x1A, contador);
        int delta = unchecked((int)((uint)contador << 16)) >> 1;
        W32(param_1 + 8, unchecked(U32(param_1 + 8) - (uint)delta));
        return unchecked((uint)delta);
    }

    [Ps1(0x8002AEB8)] public static uint LAB_8002aeb8(uint param_1) => ContarAteLimite(param_1, 36);
    [Ps1(0x8002AEE8)] public static uint LAB_8002aee8(uint param_1) => ContarAteLimite(param_1, 18);
    [Ps1(0x8002AF18)] public static uint LAB_8002af18(uint param_1) => ContarAteLimite(param_1, 32);
    [Ps1(0x8002AF48)] public static uint LAB_8002af48(uint param_1) => ContarAteLimite(param_1, 16);
    [Ps1(0x8002B2B4)] public static uint LAB_8002b2b4(uint param_1) => ContarAteLimite(param_1, 17);

    // Bloco 8002B1E4–8002B288.
    [Ps1(0x8002B1E4)]
    public static uint LAB_8002b1e4(uint param_1)
    {
        ushort contador = unchecked((ushort)(U16(param_1 + 0x16) + 1));
        W16(param_1 + 0x16, contador);
        if (unchecked((short)contador) == 0x28)
            W32(param_1, 0xFFFFFFFF);

        int a1 = S16(param_1 + 0x16) << 3;
        int queda = TabelaSeno(a1 << 1) << 4;
        W32(param_1 + 8, unchecked(U32(param_1 + 8) - (uint)queda));
        a1 <<= 3;
        if (a1 >= 513)
            a1 = 0x200;
        int deslocamento = TabelaCosseno(a1 << 1) << 6;
        if (S32(param_1 + 4) > 0)
            deslocamento = -deslocamento;
        uint x = unchecked((uint)deslocamento + U32(param_1 + 4));
        W32(param_1 + 4, x);
        return x;
    }

    // Blocos 8002C154 e 8002C1F4: avançam por seno/cosseno e somam o passo em +0x1A até 0x40.
    private static uint MoverEContar(uint objeto, int passo)
    {
        int raio = S16(objeto + 0x18);
        int angulo = S16(objeto + 0x10) << 1;
        W32(objeto + 4, unchecked((uint)(raio * TabelaSeno(angulo)) + U32(objeto + 4)));
        raio = S16(objeto + 0x18);
        angulo = S16(objeto + 0x10) << 1;
        W32(objeto + 0x0C, unchecked(U32(objeto + 0x0C) - (uint)(raio * TabelaCosseno(angulo))));
        ushort contador = unchecked((ushort)(U16(objeto + 0x1A) + passo));
        W16(objeto + 0x1A, contador);
        if (unchecked((short)contador) == 0x40)
        {
            W32(objeto, 0xFFFFFFFF);
            return 0xFFFFFFFF;
        }
        return unchecked((uint)(short)contador);
    }

    [Ps1(0x8002C154)] public static uint LAB_8002c154(uint param_1) => MoverEContar(param_1, 4);
    [Ps1(0x8002C1F4)] public static uint LAB_8002c1f4(uint param_1) => MoverEContar(param_1, 2);

    // Bloco 8002C060–8002C14C.
    [Ps1(0x8002C060)]
    public static uint LAB_8002c060(uint param_1)
    {
        ushort raio = unchecked((ushort)(U16(param_1 + 0x18) - 1));
        W16(param_1 + 0x18, raio);
        if (unchecked((short)raio) < 0)
            W16(param_1 + 0x18, 0);

        int r = S16(param_1 + 0x18);
        int angulo = S16(param_1 + 0x10) << 1;
        W32(param_1 + 4, unchecked((uint)(r * TabelaSeno(angulo)) + U32(param_1 + 4)));
        r = S16(param_1 + 0x18);
        angulo = S16(param_1 + 0x10) << 1;
        W32(param_1 + 0x0C, unchecked(U32(param_1 + 0x0C) - (uint)(r * TabelaCosseno(angulo))));

        short velocidadeY = S16(param_1 + 0x20);
        if (velocidadeY >= -255)
            W16(param_1 + 0x20, unchecked((ushort)(velocidadeY - 1)));
        W32(param_1 + 8, unchecked(U32(param_1 + 8) - (uint)(S16(param_1 + 0x20) << 16)));

        ushort contador = unchecked((ushort)(U16(param_1 + 0x1A) + 1));
        W16(param_1 + 0x1A, contador);
        if (unchecked((short)contador) >= 193)
            W32(param_1, 0xFFFFFFFF);
        return 0xFFFFFFFF;
    }

    // Blocos 8002CBA0 e 8002CCBC: partícula com rotação (+0x12/+0x14), raio decrescente e gravidade.
    private static void MoverParticula(uint objeto, ushort giro12, ushort giro14)
    {
        int raio = S16(objeto + 0x18);
        int angulo = S16(objeto + 0x10) << 1;
        W32(objeto + 4, unchecked((uint)((raio * TabelaSeno(angulo)) >> 1) + U32(objeto + 4)));
        raio = S16(objeto + 0x18);
        angulo = S16(objeto + 0x10) << 1;
        W32(objeto + 0x0C, unchecked(U32(objeto + 0x0C) - (uint)((raio * TabelaCosseno(angulo)) >> 1)));
        W16(objeto + 0x12, unchecked((ushort)(U16(objeto + 0x12) + giro12)));
        W16(objeto + 0x14, unchecked((ushort)(U16(objeto + 0x14) + giro14)));
        W16(objeto + 0x18, unchecked((ushort)(U16(objeto + 0x18) - 4)));
        short velocidadeY = S16(objeto + 0x20);
        if (velocidadeY >= -255)
            W16(objeto + 0x20, unchecked((ushort)(velocidadeY - 6)));
    }

    [Ps1(0x8002CBA0)]
    public static uint LAB_8002cba0(uint param_1)
    {
        if (S16(param_1 + 0x1A) >= 3)
        {
            MoverParticula(param_1, 1120, 1824);
            int y = unchecked(S32(param_1 + 8) - (S16(param_1 + 0x20) << 15));
            W32(param_1 + 8, unchecked((uint)y));
            if (y > 0)
                W32(param_1, 0xFFFFFFFF);
        }
        uint contador = (uint)U16(param_1 + 0x1A) + 1;
        W16(param_1 + 0x1A, unchecked((ushort)contador));
        return contador;
    }

    [Ps1(0x8002CCBC)]
    public static uint LAB_8002ccbc(uint param_1)
    {
        MoverParticula(param_1, 280, 456);
        int y = unchecked(S32(param_1 + 8) - (S16(param_1 + 0x20) << 15));
        W32(param_1 + 8, unchecked((uint)y));
        if (y > 0)
        {
            W32(param_1 + 8, 0);
            W16(param_1 + 0x20, unchecked((ushort)-(S16(param_1 + 0x20) >> 1)));
        }
        if (S16(param_1 + 0x18) < 0)
            W32(param_1, 0xFFFFFFFF);
        return 0xFFFFFFFF;
    }

    // Blocos 8002CE6C e 8002D218 (idênticos): como 8002CDE0, com os deslocamentos de X/Z trocados.
    private static uint PiscarDeslocado(uint objeto)
    {
        short contador = S16(objeto + 0x16);
        if (contador == 0)
        {
            W16(objeto + 0x1C, U16(objeto + 6));
            W16(objeto + 0x1A, U16(objeto + 0x0E));
        }
        if (contador > 0)
            W16(objeto + 0x16, unchecked((ushort)(contador - 1)));

        uint alternancia = (uint)(U16(objeto + 0x16) & 1);
        W32(objeto + 4, unchecked((uint)((S16(objeto + 0x1C) + (int)(alternancia << 3)) << 16)));
        uint retorno = alternancia << 4;
        W32(objeto + 0x0C, unchecked((uint)((S16(objeto + 0x1A) + (int)retorno) << 16)));
        return retorno;
    }

    [Ps1(0x8002CE6C)] public static uint LAB_8002ce6c(uint param_1) => PiscarDeslocado(param_1);
    [Ps1(0x8002D218)] public static uint LAB_8002d218(uint param_1) => PiscarDeslocado(param_1);

    // Bloco 8002D8FC–8002DA04.
    [Ps1(0x8002D8FC)]
    public static uint LAB_8002d8fc(uint param_1)
    {
        ushort giro = unchecked((ushort)(U16(param_1 + 0x16) + (U32(param_1) == 0x48 ? 96 : 64)));
        W16(param_1 + 0x16, giro);
        W16(param_1 + 0x12, unchecked((ushort)(U16(param_1 + 0x12) - U16(param_1 + 0x16))));

        int indice = (U16(param_1 + 0x10) >> 5) << 1;
        int raio = S16(param_1 + 0x18);
        W32(param_1 + 4, unchecked(U32(param_1 + 4) - (uint)((raio * TabelaSeno(indice)) >> 1)));
        raio = S16(param_1 + 0x18);
        W32(param_1 + 0x0C, unchecked((uint)((raio * TabelaCosseno(indice)) >> 1) + U32(param_1 + 0x0C)));

        ushort novoRaio = unchecked((ushort)(U16(param_1 + 0x18) - 64));
        W16(param_1 + 0x18, novoRaio);
        if (unchecked((short)novoRaio) < 0)
            W16(param_1 + 0x18, 0);

        if (S16(param_1 + 0x12) < -16384)
        {
            W16(param_1 + 0x12, unchecked((ushort)-16384));
            int rebote = -(S16(param_1 + 0x16) >> 1);
            W16(param_1 + 0x16, unchecked((ushort)rebote));
            return unchecked((uint)rebote);
        }
        return unchecked((uint)-16384);
    }

    // Bloco 8002DA0C–8002DA38.
    [Ps1(0x8002DA0C)]
    public static uint LAB_8002da0c(uint param_1)
    {
        W32(param_1 + 4, unchecked(((U32(0x80093DB0) << 5) - 240) << 16));
        W32(param_1 + 8, 0xFE300000);
        W32(param_1 + 0x0C, 0x01A00000);
        return 0x01A00000;
    }

    // Quique no chão usado por 8002DF00 e 8002E038 (a partir de 8002DF48/8002E0C0).
    private static void QuicarNoChao(uint objeto, ushort velocidade)
    {
        if (S32(objeto + 8) <= 0 || unchecked((int)((uint)velocidade << 16)) <= 0)
            return;
        W32(objeto + 8, 0);
        W16(objeto + 0x20, unchecked((ushort)(-S16(objeto + 0x20) >> 2)));
        short quiques = S16(objeto + 0x16);
        if (quiques < 0)
        {
            W16(objeto + 0x20, 0);
            return;
        }
        ushort restantes = unchecked((ushort)(quiques - 1));
        W16(objeto + 0x16, restantes);
        if (unchecked((short)restantes) < 0)
            W16(objeto + 0x20, 0);
    }

    // Bloco 8002DF00–8002DF9C.
    [Ps1(0x8002DF00)]
    public static uint LAB_8002df00(uint param_1)
    {
        W32(param_1 + 8, unchecked((uint)(S16(param_1 + 0x20) << 15) + U32(param_1 + 8)));
        ushort velocidade = unchecked((ushort)(U16(param_1 + 0x20) + 8));
        W16(param_1 + 0x20, velocidade);
        QuicarNoChao(param_1, velocidade);
        int altura = S32(param_1 + 8) >> 13;
        W16(param_1 + 0x12, unchecked((ushort)altura));
        return unchecked((uint)altura);
    }

    // Bloco 8002DFA4–8002E034.
    [Ps1(0x8002DFA4)]
    public static uint LAB_8002dfa4(uint param_1)
    {
        W32(param_1 + 8, unchecked((uint)(S16(param_1 + 0x20) << 15) + U32(param_1 + 8)));
        W16(param_1 + 0x20, unchecked((ushort)(U16(param_1 + 0x20) + 8)));
        if (S16(param_1 + 0x16) > 0)
        {
            W16(param_1 + 0x12, unchecked((ushort)(U16(param_1 + 0x12) + 64)));
            W16(param_1 + 0x14, unchecked((ushort)(U16(param_1 + 0x14) + 1024)));
        }
        if (S32(param_1 + 8) <= unchecked((int)0xFF000000))
            return 0;
        short velocidade = S16(param_1 + 0x20);
        if (velocidade > 0)
        {
            W32(param_1 + 8, 0xFF000000);
            W16(param_1 + 0x20, 0);
            W16(param_1 + 0x16, 0);
        }
        return unchecked((uint)velocidade);
    }

    // Bloco 8002E038–8002E114.
    [Ps1(0x8002E038)]
    public static uint LAB_8002e038(uint param_1)
    {
        int raio = S16(param_1 + 0x18) - 4;
        if (raio < 0)
            raio = 0;
        W16(param_1 + 0x18, unchecked((ushort)raio));
        if (S16(param_1 + 0x10) == 0x4000)
            raio = -raio;
        W32(param_1 + 4, unchecked((uint)(raio << 16) + U32(param_1 + 4)));
        W32(param_1 + 8, unchecked((uint)(S16(param_1 + 0x20) << 14) + U32(param_1 + 8)));
        ushort velocidade = unchecked((ushort)(U16(param_1 + 0x20) + 10));
        W16(param_1 + 0x20, velocidade);
        QuicarNoChao(param_1, velocidade);
        int altura = S32(param_1 + 8) >> 13;
        W16(param_1 + 0x12, unchecked((ushort)altura));
        return unchecked((uint)altura);
    }

    // Bloco 8002E7C4–8002E7EC.
    [Ps1(0x8002E7C4)]
    public static uint LAB_8002e7c4(uint param_1)
    {
        uint z = unchecked(U32(param_1 + 0x0C) + 0xFFA00000);
        W32(param_1 + 0x0C, z);
        if (unchecked((int)z) > unchecked((int)0xE0000000))
            return z;
        W32(param_1 + 0x0C, 0x16000000);
        return 0x16000000;
    }

    // Bloco 8002E870–8002E8A0.
    [Ps1(0x8002E870)]
    public static uint LAB_8002e870(uint param_1)
    {
        uint indice = (U32(0x80093DD0) << 4) & 0xFF0;
        int valor = S16(0x800802D0u + indice) >> 1;
        W16(param_1 + 0x10, unchecked((ushort)valor));
        return unchecked((uint)valor);
    }

    // Bloco 8002EB58–8002EB68.
    [Ps1(0x8002EB58)]
    public static uint LAB_8002eb58(uint param_1)
    {
        uint angulo = (uint)U16(param_1 + 0x10) + 1004;
        W16(param_1 + 0x10, unchecked((ushort)angulo));
        return angulo;
    }

    // ===== T11.4: entradas gravadas como callbacks por outras funções (8003D370, 8003EF78, 80046244,
    // 80045BE4, 8003BB1C). Blocos folha, sem jal, conferidos no MIPS. =====

    // Personagens: 0x800B4318 + índice * 0xF4 (sll 4; subu; sll 2; addu; sll 2).
    private static uint Personagem(uint indice) => unchecked(0x800B4318u + indice * 0xF4u);

    // div do R3000 como o interpretador: divisão por zero dá -1/1; MIN/-1 dá MIN (o break só registra).
    private static int DivMips(int numerador, int denominador)
    {
        if (denominador == 0)
            return numerador >= 0 ? -1 : 1;
        if (numerador == int.MinValue && denominador == -1)
            return int.MinValue;
        return numerador / denominador;
    }

    // Retornos vazios: jr ra; nop (v0 não é alterado; o resultado não é usado pelo C#).
    [Ps1(0x80032ED8)] public static void LAB_80032ed8() { }
    [Ps1(0x80041B4C)] public static void LAB_80041b4c() { }
    [Ps1(0x8004483C)] public static void LAB_8004483c() { }
    [Ps1(0x800455DC)] public static void LAB_800455dc() { }
    [Ps1(0x8004EF64)] public static void LAB_8004ef64() { }
    [Ps1(0x8005C654)] public static void LAB_8005c654() { }
    [Ps1(0x8005C65C)] public static void LAB_8005c65c() { }
    [Ps1(0x8005C664)] public static void LAB_8005c664() { }
    [Ps1(0x8005D150)] public static void LAB_8005d150() { }
    [Ps1(0x8005D158)] public static void LAB_8005d158() { }
    [Ps1(0x8005DACC)] public static void LAB_8005dacc() { }

    // 8001F510: jr ra; addu v0,zero,zero.
    [Ps1(0x8001F510)] public static uint LAB_8001f510() => 0;

    // 800415F4/80041600: addiu v0,zero,-1; jr ra; sw v0,0(a0).
    [Ps1(0x800415F4)]
    public static uint LAB_800415f4(uint param_1)
    {
        W32(param_1, 0xFFFFFFFF);
        return 0xFFFFFFFF;
    }

    [Ps1(0x80041600)]
    public static uint LAB_80041600(uint param_1)
    {
        W32(param_1, 0xFFFFFFFF);
        return 0xFFFFFFFF;
    }

    [Ps1(0x80041974)] public static uint LAB_80041974(uint param_1) => ContarAteLimite(param_1, 4);
    [Ps1(0x800419A4)] public static uint LAB_800419a4(uint param_1) => ContarAteLimite(param_1, 32);

    // Bloco 80030A14–80030AD0 (a0 = estrutura com Y em +2/+6, a1 = índice do personagem).
    [Ps1(0x80030A14)]
    public static uint LAB_80030a14(uint param_1, uint param_2)
    {
        uint personagem = Personagem(param_2);
        int meio = (S16(param_1 + 2) + S16(param_1 + 6)) >> 1;
        int distancia = S16(personagem + 0x32) - meio;
        int altura = S16(param_1 + 6) - meio;
        if (distancia < 0)
            distancia = -distancia;
        int proporcao = DivMips(unchecked((altura - distancia) * 80), altura);
        if (proporcao >= 33)
            proporcao = 0x20;
        byte cor = unchecked((byte)(-48 - proporcao));
        W8(personagem + 0x9F, cor);
        W8(personagem + 0x9E, cor);
        W8(personagem + 0x9D, cor);
        byte bandeiras = (byte)(U8(personagem + 0x9C) | 1);
        W8(personagem + 0x9C, bandeiras);
        return bandeiras;
    }

    // Blocos 80030C50/80030CA8/80030D04/80030D60: conferem o ângulo em +0x38 do personagem a1 e,
    // conforme a faixa, ligam um bit em +0x66, guardam a0 em +0x6C e o valor de +0x68.
    [Ps1(0x80030C50)]
    public static uint LAB_80030c50(uint param_1, uint param_2)
    {
        uint personagem = Personagem(param_2);
        if (unchecked((uint)U16(personagem + 0x38) - 128) < 1793)
            return 1;
        ushort bandeiras = (ushort)(U16(personagem + 0x66) | 1);
        W16(personagem + 0x66, bandeiras);
        W32(personagem + 0x6C, param_1);
        W16(personagem + 0x68, 0);
        return bandeiras;
    }

    private static uint MarcarFaixa(uint objeto, uint indice, uint inicio, ushort bit, ushort valor)
    {
        uint personagem = Personagem(indice);
        if (unchecked((uint)U16(personagem + 0x38) - inicio) >= 255)
            return 0;
        W16(personagem + 0x66, (ushort)(U16(personagem + 0x66) | bit));
        W32(personagem + 0x6C, objeto);
        W16(personagem + 0x68, valor);
        return valor;
    }

    [Ps1(0x80030CA8)] public static uint LAB_80030ca8(uint param_1, uint param_2) => MarcarFaixa(param_1, param_2, 897, 2, 0x400);
    [Ps1(0x80030D04)] public static uint LAB_80030d04(uint param_1, uint param_2) => MarcarFaixa(param_1, param_2, 385, 4, 0x200);
    [Ps1(0x80030D60)] public static uint LAB_80030d60(uint param_1, uint param_2) => MarcarFaixa(param_1, param_2, 1409, 8, 0x600);

    // Bloco 8004EFB8–8004EFFC (a0 = índice do personagem).
    [Ps1(0x8004EFB8)]
    public static uint LAB_8004efb8(uint param_1)
    {
        uint personagem = Personagem(param_1);
        if (U32(personagem + 4) != 0xFFFFFFFF)
            return 0xFFFFFFFF;
        uint valor = U32(personagem + 0xE8) & 0xFFFFFFFE;
        W32(personagem + 0xE8, valor);
        return valor;
    }

    // Bloco 8003F388–8003F408.
    [Ps1(0x8003F388)]
    public static uint LAB_8003f388(uint param_1)
    {
        int indice = (U16(param_1 + 0x10) >> 5) << 1;
        W32(param_1 + 4, unchecked(U32(param_1 + 4) + (uint)(S16(param_1 + 0x18) * TabelaSeno(indice))));
        int produto = S16(param_1 + 0x18) * TabelaCosseno(indice);
        uint raio = unchecked((uint)U16(param_1 + 0x18) - 8);
        W16(param_1 + 0x18, unchecked((ushort)raio));
        W32(param_1 + 0x0C, unchecked(U32(param_1 + 0x0C) - (uint)produto));
        uint retorno = raio << 16;
        if (unchecked((int)retorno) < 0)
            W16(param_1 + 0x18, 0);
        return retorno;
    }

    // Bloco 8003F410–8003F4C0.
    [Ps1(0x8003F410)]
    public static uint LAB_8003f410(uint param_1)
    {
        short estado = S16(param_1 + 0x1A);
        if (estado != 0)
        {
            if (estado != 1)
                return 1;
            ushort espera = unchecked((ushort)(U16(param_1 + 0x16) - 1));
            W16(param_1 + 0x16, espera);
            if (espera != 0)
                return 0x1C200000;
            W32(param_1 + 4, 0x1C200000);
            W32(param_1 + 0x0C, 0x1C200000);
            W16(param_1 + 0x1A, 0);
            W32(param_1 + 8, 0xFC6B0000);
            W16(param_1 + 0x12, unchecked((ushort)-4096));
            return 0xFFFFF000;
        }

        W32(param_1 + 4, unchecked(U32(param_1 + 4) + 0xFF880000));
        int y = S32(param_1 + 8);
        if (y < 0)
        {
            W32(param_1 + 8, unchecked((uint)(y + 0xF0000)));
            W16(param_1 + 0x12, 0);
        }
        if (S32(param_1 + 4) <= 0x1C200000)
            return 0;
        if (S32(param_1 + 8) < 0)
            return 1;
        W16(param_1 + 0x1A, 1);
        W16(param_1 + 0x16, 0x1F4);
        return 0x1F4;
    }

    // Bloco 800417EC–80041890.
    [Ps1(0x800417EC)]
    public static uint LAB_800417ec(uint param_1)
    {
        ushort idade = unchecked((ushort)(U16(param_1 + 0x16) + 1));
        W16(param_1 + 0x16, idade);
        if (unchecked((short)idade) >= 56)
            W16(param_1 + 0x16, 0x37);
        W32(param_1 + 4, unchecked((uint)(S16(param_1 + 0x10) << 16) + U32(param_1 + 4)));
        W32(param_1 + 8, unchecked((uint)(S16(param_1 + 0x12) << 16) + U32(param_1 + 8)));
        W32(param_1 + 0x0C, unchecked((uint)(S16(param_1 + 0x14) << 16) + U32(param_1 + 0x0C)));
        if (S32(param_1 + 8) > 0)
        {
            W32(param_1 + 8, 0);
            W32(param_1, 0xFFFFFFFF);
        }
        uint velocidade = (uint)U16(param_1 + 0x12) + 1;
        W16(param_1 + 0x12, unchecked((ushort)velocidade));
        return velocidade;
    }

    // Bloco 80046E1C–80046EEC. Com +0x18 <= 0 retorna sem alterar v0, por isso não tem retorno.
    [Ps1(0x80046E1C)]
    public static void LAB_80046e1c(uint param_1)
    {
        short raio = S16(param_1 + 0x18);
        if (raio <= 0)
            return;
        if (S16(param_1 + 0x1A) != 0)
        {
            W16(param_1 + 0x12, unchecked((ushort)((TabelaSeno(S16(param_1 + 0x16) << 1) * raio) >> 12)));
            W16(param_1 + 0x14, 0);
        }
        else
        {
            W16(param_1 + 0x12, 0);
            int seno = TabelaSeno(S16(param_1 + 0x16) << 1);
            W16(param_1 + 0x14, unchecked((ushort)((seno * S16(param_1 + 0x18)) >> 12)));
        }
        int passo = S16(param_1 + 0x1C) >> 7;
        W16(param_1 + 0x16, (ushort)((U16(param_1 + 0x16) + passo) & 0x7FF));
        W16(param_1 + 0x1C, unchecked((ushort)(U16(param_1 + 0x1C) + 511)));
        W16(param_1 + 0x18, unchecked((ushort)(U16(param_1 + 0x18) - 2)));
    }
}
