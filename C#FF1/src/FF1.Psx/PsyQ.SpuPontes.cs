using FF1.Runtime;
using SpuHardware = FF1.Psx.Hardware.Spu;

namespace FF1.Psx;

public static partial class PsyQ
{
    public static void SpuInit()
    {
        // 8007676C SpuInit -> 8007678C _SpuInit(0) -> 80076900 _spu_init(0).
        ResetCallback();
        SpuHardware.Reiniciar();

        uint spu = Mem.U32(0x8008CF90);
        Mem.W32(0x8008CFAC, 0);
        Mem.W32(0x8008CFB0, 0);
        Mem.W16(0x8008CFA8, 0);
        Mem.W16(spu + 0x180, 0);
        Mem.W16(spu + 0x182, 0);
        Mem.W16(spu + 0x1AA, 0);

        Mem.W32(0x8008CFB4, 2);
        Mem.W32(0x8008CFB8, 3);
        Mem.W32(0x8008CFBC, 8);
        Mem.W32(0x8008CFC0, 7);
        Mem.W16(spu + 0x1AC, 4);
        Mem.W16(spu + 0x184, 0);
        Mem.W16(spu + 0x186, 0);
        Mem.W16(spu + 0x18C, 0xFFFF);
        Mem.W16(spu + 0x18E, 0xFFFF);
        Mem.W16(spu + 0x198, 0);
        Mem.W16(spu + 0x19A, 0);
        Mem.Preencher(0x800ADBC8, 0, 20);

        Mem.W16(0x8008CFA8, 0x200);
        Mem.W16(spu + 0x190, 0);
        Mem.W16(spu + 0x192, 0);
        Mem.W16(spu + 0x194, 0);
        Mem.W16(spu + 0x196, 0);
        Mem.W16(spu + 0x1B0, 0);
        Mem.W16(spu + 0x1B2, 0);
        Mem.W16(spu + 0x1B4, 0);
        Mem.W16(spu + 0x1B6, 0);
        Mem.W16(spu + 0x1A6, 0x200);
        for (uint i = 0; i < 0x10; i += 2)
            Mem.W16(spu + 0x1A8, Mem.U16(0x8008CFD0 + i));

        for (uint voz = 0; voz < 24; voz++)
        {
            uint registro = spu + voz * 0x10;
            Mem.W16(registro, 0);
            Mem.W16(registro + 2, 0);
            Mem.W16(registro + 4, 0x3FFF);
            Mem.W16(registro + 6, 0x200);
            Mem.W16(registro + 8, 0);
            Mem.W16(registro + 10, 0);
        }
        Mem.W16(spu + 0x188, 0xFFFF);
        Mem.W16(spu + 0x18A, 0x00FF);
        Mem.W16(spu + 0x18C, 0xFFFF);
        Mem.W16(spu + 0x18E, 0x00FF);
        Mem.W32(0x8008CFC4, 1);
        Mem.W16(spu + 0x1AA, 0xC000);
        Mem.W32(0x8008CFC8, 0);
        Mem.W32(0x8008CFCC, 0);

        for (uint endereco = 0x8008CB58; endereco <= 0x8008CB86; endereco += 2)
            Mem.W16(endereco, 0xC000);

        if (Mem.U32(0x8008CF8C) == 0)
        {
            // 80076884 SpuStart: _SpuDataCallback(_spu_FiDMA) e depois o evento de DMA.
            // _SpuDataCallback -> DMACallback (80075C74) salta por 0x8008CA98, preenchido só
            // por startIntr; como ResetCallback é HLE, o ponteiro é zero e a chamada não tem
            // efeito na RAM. OpenEvent/EnableEvent são interceptados pelo HLE, como no jogo.
            Mem.W32(0x8008CF8C, 1);
            uint evento = OpenEvent(0xF0000009, 0x20, 0x2000, 0);
            Mem.W32(0x8008CB24, evento);
            EnableEvent(evento);
        }

        Mem.W32(0x8008CB30, 0);
        Mem.W32(0x8008CB34, 0);
        Mem.W32(0x8008CB40, 0);
        Mem.W16(0x8008CB44, 0);
        Mem.W16(0x8008CB46, 0);
        Mem.W32(0x8008CB48, 0);
        Mem.W32(0x8008CB4C, 0);
        Mem.W32(0x8008CB38, Mem.U32(0x8008CFF8));
        Mem.W16(spu + 0x1A2, Mem.U16(0x8008CFF8));
        Mem.W32(0x8008CFEC, 0);
        Mem.W32(0x8008CFF0, 0);
        Mem.W32(0x8008CFF4, 0);
        Mem.W32(0x8008CB2C, 0);
        Mem.W32(0x8008CFAC, 0);
        Mem.W32(0x8008CB28, 0);
        Mem.W32(0x8008CB54, 0);
        Mem.W32(0x8008CB50, 0);
        Mem.W32(0x8008CF88, 0);
    }

    public static int SpuInitMalloc(int param_1, uint param_2)
    {
        // 800774D0: uma entrada ocupa dois words; a primeira área livre começa em 0x1010.
        if (param_1 < 1)
            return 0;

        Mem.W32(param_2, 0x40001010);
        Mem.W32(0x8008CFF0, 0);
        Mem.W32(0x8008CFEC, unchecked((uint)param_1));
        Mem.W32(0x8008CFF4, param_2);
        int deslocamento = (int)(Mem.U32(0x8008CFB8) & 0x1F);
        Mem.W32(param_2 + 4, unchecked((0x10000u << deslocamento) - 0x1010u));
        return param_1;
    }

    public static uint SpuMalloc(uint param_1)
    {
        uint mascara = Mem.U32(0x8008CFC0);
        if ((param_1 & ~mascara) != 0)
            param_1 += mascara;
        int deslocamento = (int)(Mem.U32(0x8008CFB8) & 0x1F);
        uint tamanho = unchecked((uint)(unchecked((int)param_1) >> deslocamento) << deslocamento);
        uint tabela = Mem.U32(0x8008CFF4);
        int capacidade = Math.Max(Mem.S32(0x8008CFEC), 0);
        if (tabela == 0 || capacidade == 0)
            return 0xFFFFFFFF;
        // _spu_gcSPU elimina a entrada de tamanho zero e restaura o marcador final.
        if (tamanho == 0)
        {
            uint marcador = Mem.U32(tabela);
            if (capacidade > 1)
            {
                Mem.W32(tabela + 8, marcador);
                Mem.W32(tabela + 12, Mem.U32(tabela + 4));
            }
            return marcador;
        }

        int indice = -1;
        for (int i = 0; i < capacidade; i++)
        {
            uint cabecalho = Mem.U32(tabela + (uint)i * 8);
            uint livre = Mem.U32(tabela + (uint)i * 8 + 4);
            if ((cabecalho & 0x40000000) != 0 || ((cabecalho & 0x80000000) != 0 && tamanho <= livre))
            {
                indice = i;
                break;
            }
        }
        if (indice < 0)
            return 0xFFFFFFFF;

        uint entrada = tabela + (uint)indice * 8;
        uint inicio = Mem.U32(entrada);
        uint disponivel = Mem.U32(entrada + 4);
        if ((inicio & 0x40000000) != 0)
        {
            uint reserva = Mem.U32(0x8008CB34) == 0
                ? 0u
                : unchecked((0x10000u - Mem.U32(0x8008CB38)) << deslocamento);
            if (tamanho > disponivel - reserva || indice >= capacidade)
                return 0xFFFFFFFF;
            int proximo = indice + 1;
            if (tamanho < disponivel && proximo < capacidade)
            {
                uint proximaEntrada = tabela + (uint)proximo * 8;
                Mem.W32(proximaEntrada, ((inicio & 0x0FFFFFFF) + tamanho) | 0x40000000);
                Mem.W32(proximaEntrada + 4, disponivel - tamanho);
                Mem.W32(0x8008CFF0, unchecked((uint)proximo));
            }
            Mem.W32(entrada, inicio & 0x0FFFFFFF);
            Mem.W32(entrada + 4, tamanho);
            return inicio & 0x0FFFFFFF;
        }

        if ((inicio & 0x80000000) == 0 || tamanho > disponivel)
            return 0xFFFFFFFF;
        Mem.W32(entrada, inicio & 0x0FFFFFFF);
        Mem.W32(entrada + 4, tamanho);
        return inicio & 0x0FFFFFFF;
    }

    public static void SpuSetCommonAttr(uint param_1)
    {
        // Estrutura SpuCommonAttr comprovada em 80078E98.
        uint mascara = Mem.U32(param_1);
        bool todos = mascara == 0;
        uint spu = Mem.U32(0x8008CF90);

        if (todos || (mascara & 1) != 0)
        {
            short volume = Mem.S16(param_1 + 4);
            short modo = (mascara & 4) != 0 || todos ? Mem.S16(param_1 + 8) : (short)0;
            Mem.W16(spu + 0x180, CodificarVolume(volume, modo));
        }
        if (todos || (mascara & 2) != 0)
        {
            short volume = Mem.S16(param_1 + 6);
            short modo = (mascara & 8) != 0 || todos ? Mem.S16(param_1 + 10) : (short)0;
            Mem.W16(spu + 0x182, CodificarVolume(volume, modo));
        }
        if (todos || (mascara & 0x40) != 0)
            Mem.W16(spu + 0x1B0, Mem.U16(param_1 + 0x10));
        if (todos || (mascara & 0x80) != 0)
            Mem.W16(spu + 0x1B2, Mem.U16(param_1 + 0x12));
        if (todos || (mascara & 0x400) != 0)
            Mem.W16(spu + 0x1B4, Mem.U16(param_1 + 0x1C));
        if (todos || (mascara & 0x800) != 0)
            Mem.W16(spu + 0x1B6, Mem.U16(param_1 + 0x1E));

        ushort controle = Mem.U16(spu + 0x1AA);
        if (todos || (mascara & 0x100) != 0)
            controle = AtualizarBit(controle, 4, Mem.U32(param_1 + 0x14) != 0);
        if (todos || (mascara & 0x200) != 0)
            controle = AtualizarBit(controle, 1, Mem.U32(param_1 + 0x18) != 0);
        if (todos || (mascara & 0x1000) != 0)
            controle = AtualizarBit(controle, 8, Mem.U32(param_1 + 0x20) != 0);
        if (todos || (mascara & 0x2000) != 0)
            controle = AtualizarBit(controle, 2, Mem.U32(param_1 + 0x24) != 0);
        Mem.W16(spu + 0x1AA, controle);
    }

    public static void SpuSetVoiceAttr(uint param_1)
    {
        // 8007922C -> 80079254 _SpuSetVoiceAttr(attr, 0, 23, 0).
        uint vozes = Mem.U32(param_1) & 0xFFFFFF;
        uint mascara = Mem.U32(param_1 + 4);
        bool todos = mascara == 0;
        uint spu = Mem.U32(0x8008CF90);

        for (int voz = 0; voz < 24; voz++)
        {
            if ((vozes & (1u << voz)) == 0)
                continue;
            uint registro = spu + (uint)voz * 0x10;

            if (todos || (mascara & 0x10) != 0)
                Mem.W16(registro + 4, Mem.U16(param_1 + 0x14));
            if (todos || (mascara & 0x40) != 0)
                Mem.W16(0x8008CB58u + (uint)voz * 2, Mem.U16(param_1 + 0x18));
            if (todos || (mascara & 0x20) != 0)
            {
                ushort baseNota = Mem.U16(0x8008CB58u + (uint)voz * 2);
                ushort nota = Mem.U16(param_1 + 0x16);
                Mem.W16(registro + 4, NotaParaPitch(baseNota, nota));
            }
            if (todos || (mascara & 0x20000) != 0)
                Mem.W16(registro + 8, Mem.U16(param_1 + 0x3A));
            if (todos || (mascara & 0x40000) != 0)
                Mem.W16(registro + 10, Mem.U16(param_1 + 0x3C));

            if (todos || (mascara & 1) != 0)
            {
                short modo = todos || (mascara & 4) != 0 ? Mem.S16(param_1 + 0x0C) : (short)0;
                Mem.W16(registro, CodificarVolume(Mem.S16(param_1 + 8), modo));
            }
            if (todos || (mascara & 2) != 0)
            {
                short modo = todos || (mascara & 8) != 0 ? Mem.S16(param_1 + 0x0E) : (short)0;
                Mem.W16(registro + 2, CodificarVolume(Mem.S16(param_1 + 0x0A), modo));
            }
            if (todos || (mascara & 0x10000) != 0)
                Mem.W16(registro + 0x0E, AlinharEnderecoSpu(Mem.U32(param_1 + 0x20)));
            if (todos || (mascara & 0x80) != 0)
                Mem.W16(registro + 6, AlinharEnderecoSpu(Mem.U32(param_1 + 0x1C)));

            ushort adsr1 = Mem.U16(registro + 8);
            ushort adsr2 = Mem.U16(registro + 10);
            if (todos || (mascara & 0x800) != 0)
            {
                int modoAtaque = todos || (mascara & 0x100) != 0 ? Mem.S32(param_1 + 0x24) : 0;
                ushort ar = (ushort)Math.Min((int)Mem.U16(param_1 + 0x30), 0x7F);
                adsr1 = (ushort)((adsr1 & 0x00FF) | ((ar | (modoAtaque == 5 ? 0x80 : 0)) << 8));
            }
            if (todos || (mascara & 0x1000) != 0)
            {
                ushort dr = (ushort)Math.Min((int)Mem.U16(param_1 + 0x32), 0x0F);
                adsr1 = (ushort)((adsr1 & 0xFF0F) | (dr << 4));
            }
            if (todos || (mascara & 0x8000) != 0)
            {
                ushort sl = (ushort)Math.Min((int)Mem.U16(param_1 + 0x38), 0x0F);
                adsr1 = (ushort)((adsr1 & 0xFFF0) | sl);
            }
            if (todos || (mascara & 0x2000) != 0)
            {
                int modoSustain = todos || (mascara & 0x200) != 0 ? Mem.S32(param_1 + 0x28) : 0;
                ushort prefixo = modoSustain switch { 3 => 0x100, 5 => 0x200, 7 => 0x300, 1 => 0, _ => 0x100 };
                ushort sr = (ushort)Math.Min((int)Mem.U16(param_1 + 0x34), 0x7F);
                adsr2 = (ushort)((adsr2 & 0x003F) | ((sr | prefixo) << 6));
            }
            if (todos || (mascara & 0x4000) != 0)
            {
                int modoRelease = todos || (mascara & 0x400) != 0 ? Mem.S32(param_1 + 0x2C) : 0;
                ushort rr = (ushort)Math.Min((int)Mem.U16(param_1 + 0x36), 0x1F);
                adsr2 = (ushort)((adsr2 & 0xFFC0) | rr | (modoRelease == 7 ? 0x20 : 0));
            }
            Mem.W16(registro + 8, adsr1);
            Mem.W16(registro + 10, adsr2);
        }
    }

    public static void SpuSetKey(int param_1, uint param_2)
    {
        // 80078AD0: somente as 24 vozes existem.
        uint vozes = param_2 & 0xFFFFFF;
        ushort baixo = (ushort)vozes;
        ushort alto = (ushort)(vozes >> 16);
        uint spu = Mem.U32(0x8008CF90);
        bool bufferizado = (Mem.U32(0x8008CF88) & 1) != 0;

        if (param_1 == 0)
        {
            if (!bufferizado)
            {
                Mem.W16(spu + 0x18C, baixo);
                Mem.W16(spu + 0x18E, alto);
                Mem.W32(0x8008CB28, Mem.U32(0x8008CB28) & ~vozes);
            }
            else
            {
                Mem.W32(0x8008CB54, Mem.U32(0x8008CB54) | 1);
                Mem.W32(0x8008CB50, Mem.U32(0x8008CB50) & ~vozes);
                Mem.W16(0x800ADBC8, (ushort)(Mem.U16(0x800ADBC8) & ~baixo));
                Mem.W16(0x800ADBCC, baixo);
                Mem.W16(0x800ADBCE, alto);
                Mem.W16(0x800ADBCA, (ushort)(Mem.U16(0x800ADBCA) & ~alto));
            }
        }
        else if (param_1 == 1)
        {
            if (!bufferizado)
            {
                Mem.W32(0x8008CB28, Mem.U32(0x8008CB28) | vozes);
                Mem.W16(spu + 0x188, baixo);
                Mem.W16(spu + 0x18A, alto);
            }
            else
            {
                Mem.W32(0x8008CB54, Mem.U32(0x8008CB54) | 1);
                Mem.W32(0x8008CB50, Mem.U32(0x8008CB50) | vozes);
                Mem.W16(0x800ADBCC, (ushort)(Mem.U16(0x800ADBCC) & ~baixo));
                Mem.W16(0x800ADBC8, baixo);
                Mem.W16(0x800ADBCA, alto);
                Mem.W16(0x800ADBCE, (ushort)(Mem.U16(0x800ADBCE) & ~alto));
            }
        }
    }

    public static void SpuSetKeyOnWithAttr(uint param_1)
    {
        // 80078CD4: configura os atributos e liga exatamente as vozes do primeiro word.
        SpuSetVoiceAttr(param_1);
        SpuSetKey(1, Mem.U32(param_1));
    }

    public static int SpuSetReverb(int param_1)
    {
        uint spu = Mem.U32(0x8008CF90);
        if (param_1 == 0)
        {
            Mem.W32(0x8008CB30, 0);
            Mem.W16(spu + 0x1AA, (ushort)(Mem.U16(spu + 0x1AA) & 0xFF7F));
        }
        else if (param_1 == 1)
        {
            bool permitido = Mem.U32(0x8008CB34) == 1 || !EnderecoEstaAlocado(Mem.U32(0x8008CB38));
            Mem.W32(0x8008CB30, permitido ? 1u : 0u);
            Mem.W16(spu + 0x1AA, AtualizarBit(Mem.U16(spu + 0x1AA), 0x80, permitido));
        }
        return Mem.S32(0x8008CB30);
    }

    public static int SpuSetReverbModeParam(uint param_1)
    {
        uint mascara = Mem.U32(param_1);
        bool todos = mascara == 0;
        bool carregarModo = todos || (mascara & 1) != 0;
        byte[] atributos = new byte[0x44];
        bool escreverAtributos = false;

        if (carregarModo)
        {
            uint modoBruto = Mem.U32(param_1 + 4);
            uint modo = modoBruto & ~0x100u;
            if (modo >= 10)
                return -1;
            uint enderecoArea = Mem.U32(0x8008CFF8 + modo * 4);
            if (EnderecoEstaAlocado(enderecoArea))
                return -1;
            for (uint i = 0; i < atributos.Length; i++)
                atributos[i] = Mem.U8(0x8008D048 + modo * 0x44 + i);
            Mem.W32(0x8008CB38, enderecoArea);
            Mem.W32(0x8008CB40, modo);
            Mem.W32(0x8008CB48, modo is 7 or 8 ? 0x7Fu : 0u);
            Mem.W32(0x8008CB4C, modo == 7 ? 0x7Fu : 0u);
            escreverAtributos = true;
        }
        else
        {
            uint modo = Mem.U32(0x8008CB40);
            if (modo < 10)
                for (uint i = 0; i < atributos.Length; i++)
                    atributos[i] = Mem.U8(0x8008D048 + modo * 0x44 + i);
        }

        uint modoAtual = Mem.U32(0x8008CB40);
        if ((todos || (mascara & 8) != 0) && modoAtual is 7 or 8)
        {
            uint profundidade = Mem.U32(param_1 + 0x0C);
            Mem.W32(0x8008CB48, profundidade);
            short escala = (short)((int)(profundidade * 0x1000) / 0x7F);
            EscreverS16(atributos, 0x18, (short)((int)(profundidade * 0x2000) / 0x7F - LerS16(atributos, 4)));
            EscreverS16(atributos, 0x3A, (short)(escala - LerS16(atributos, 6)));
            EscreverS16(atributos, 0x24, (short)(escala + LerS16(atributos, 0x26)));
            EscreverS16(atributos, 0x1C, (short)(escala + LerS16(atributos, 0x1E)));
            EscreverS16(atributos, 0x38, (short)(escala + LerS16(atributos, 0x3C)));
            EscreverS16(atributos, 0x3A, (short)(escala + LerS16(atributos, 0x3E)));
            escreverAtributos = true;
        }
        if ((todos || (mascara & 0x10) != 0) && modoAtual is 7 or 8)
        {
            uint realimentacao = Mem.U32(param_1 + 0x10);
            Mem.W32(0x8008CB4C, realimentacao);
            EscreverS16(atributos, 0x12, (short)((int)(realimentacao * 0x8100) / 0x7F));
            escreverAtributos = true;
        }

        uint spu = Mem.U32(0x8008CF90);
        if (todos || (mascara & 2) != 0)
        {
            Mem.W16(spu + 0x184, Mem.U16(param_1 + 8));
            Mem.W16(0x8008CB44, Mem.U16(param_1 + 8));
        }
        if (todos || (mascara & 4) != 0)
        {
            Mem.W16(spu + 0x186, Mem.U16(param_1 + 10));
            Mem.W16(0x8008CB46, Mem.U16(param_1 + 10));
        }
        if (escreverAtributos)
            for (uint i = 0; i < 32; i++)
                Mem.W16(spu + 0x1C0 + i * 2, LerU16(atributos, 4 + (int)i * 2));

        if (carregarModo)
            Mem.W16(spu + 0x1A2, Mem.U16(0x8008CB38));
        if (carregarModo && (Mem.U32(param_1 + 4) & 0x100) != 0)
        {
            int inicio = checked((int)(Mem.U32(0x8008CB38) << 3));
            if ((uint)inicio < SpuHardware.Ram.Length)
                Array.Clear(SpuHardware.Ram, inicio, SpuHardware.Ram.Length - inicio);
        }
        return 0;
    }

    public static void SpuSetReverbVoice(uint param_1, uint param_2)
    {
        uint vozes = param_2 & 0xFFFFFF;
        uint spu = Mem.U32(0x8008CF90);
        ushort baixo = Mem.U16(spu + 0x198);
        ushort alto = (ushort)(Mem.U16(spu + 0x19A) & 0xFF);
        if (param_1 == 0)
        {
            baixo &= (ushort)~vozes;
            alto &= (ushort)~(vozes >> 16);
        }
        else if (param_1 == 1)
        {
            baixo |= (ushort)vozes;
            alto |= (ushort)(vozes >> 16);
        }
        Mem.W16(spu + 0x198, baixo);
        Mem.W16(spu + 0x19A, alto);
    }

    public static int SpuReserveReverbWorkArea(int param_1)
    {
        bool reservado = param_1 != 0 && !EnderecoEstaAlocado(Mem.U32(0x8008CB38));
        Mem.W32(0x8008CB34, reservado ? 1u : 0u);
        return reservado ? 1 : 0;
    }

    public static void SpuSetTransferMode(int param_1)
    {
        // 80078DBC preserva o parâmetro bruto e normaliza o modo interno para 0 ou 1.
        Mem.W32(0x8008CFAC, param_1 == 1 ? 1u : 0u);
        Mem.W32(0x8008CB2C, unchecked((uint)param_1));
    }

    public static int SpuSetTransferStartAddr(int param_1)
    {
        uint endereco = unchecked((uint)param_1);
        if (unchecked(endereco - 0x1010u) >= 0x7EFE9u)
            return 0;
        ushort registro = AlinharEnderecoSpu(endereco);
        Mem.W16(0x8008CFA8, registro);
        return registro;
    }

    public static uint SpuWrite(uint param_1, uint param_2)
    {
        // 80078D08 SpuWrite -> 8007717C _spu_write.
        uint tamanho = Math.Min(param_2, 0x7EFF0u);
        if (Mem.U32(0x8008CFAC) == 0)
        {
            SpuT(2, (uint)Mem.U16(0x8008CFA8) << (int)(Mem.U32(0x8008CFB8) & 0x1F), 0);
            SpuT(1, 0, 0);
            SpuT(3, param_1, tamanho);
        }
        else
        {
            SpuWriteByIO(param_1, tamanho);
        }
        if (Mem.U32(0x8008CFC8) == 0)
            Mem.W32(0x8008CFC4, 0);
        return tamanho;
    }

    // 80076EEC _spu_t. Modo 0/1 seleciona leitura/escrita, 2 define o endereço, 3 inicia o DMA4.
    private static uint SpuT(int modo, uint valor, uint tamanho)
    {
        uint spu = Mem.U32(0x8008CF90);
        if (modo == 1 || modo == 0)
        {
            Mem.W32(0x8008CFE0, modo == 0 ? 1u : 0u);
            uint tentativas = 1;
            while (Mem.U16(spu + 0x1A6) != Mem.U16(0x8008CFA8))
            {
                if (tentativas > 0xF00)
                    return 0xFFFFFFFE;
                tentativas++;
                spu = Mem.U32(0x8008CF90);
            }
            ushort controle = Mem.U16(spu + 0x1AA);
            Mem.W16(spu + 0x1AA, modo == 1 ? (ushort)((controle & 0xFFCF) | 0x20) : (ushort)(controle | 0x30));
        }
        else if (modo == 2)
        {
            ushort registro = unchecked((ushort)(valor >> (int)(Mem.U32(0x8008CFB8) & 0x1F)));
            Mem.W16(0x8008CFA8, registro);
            Mem.W16(spu + 0x1A6, registro);
        }
        else if (modo == 3)
        {
            bool leitura = Mem.U32(0x8008CFE0) == 1;
            ushort esperado = leitura ? (ushort)0x30 : (ushort)0x20;
            uint tentativas = 1;
            while ((Mem.U16(spu + 0x1AA) & 0x30) != esperado)
            {
                if (tentativas > 0xF00)
                    return 0xFFFFFFFE;
                tentativas++;
            }
            // _spu_FsetDelayR/_spu_FsetDelayW: registrador de atraso apontado por 0x8008CFA4.
            uint atraso = Mem.U32(0x8008CFA4);
            Mem.W32(atraso, (Mem.U32(atraso) & 0xF0FFFFFF) | (leitura ? 0x22000000u : 0x20000000u));

            uint blocos = (tamanho >> 6) + ((tamanho & 0x3F) != 0 ? 1u : 0u);
            Mem.W32(0x8008CFE8, blocos);
            Mem.W32(0x8008CFE4, valor);
            Mem.W32(Mem.U32(0x8008CF94), valor);
            Mem.W32(Mem.U32(0x8008CF98), (blocos << 16) | 0x10);
            Mem.W32(Mem.U32(0x8008CF9C), leitura ? 0x01000200u : 0x01000201u);
        }
        return 0;
    }

    // 80076B94 _spu_writeByIO: escreve pela FIFO de 0x1F801DA8 em blocos de 64 bytes.
    private static void SpuWriteByIO(uint origem, uint tamanho)
    {
        uint spu = Mem.U32(0x8008CF90);
        ushort estadoInicial = Mem.U16(spu + 0x1AE);
        Mem.W16(spu + 0x1A6, Mem.U16(0x8008CFA8));
        while (true)
        {
            spu = Mem.U32(0x8008CF90);
            if (tamanho == 0)
            {
                Mem.W16(spu + 0x1AA, (ushort)(Mem.U16(spu + 0x1AA) & 0xFFCF));
                ushort estado = Mem.U16(spu + 0x1AE);
                uint tentativas = 1;
                while ((estado & 0x7FF) != (estadoInicial & 0x7FF))
                {
                    if (tentativas > 0xF00)
                    {
                        printf(0x80013780, 0x800137B4);
                        return;
                    }
                    estado = Mem.U16(Mem.U32(0x8008CF90) + 0x1AE);
                    tentativas++;
                }
                return;
            }

            uint bloco = Math.Min(tamanho, 0x40u);
            for (int escritos = 0; escritos < (int)bloco; escritos += 2)
            {
                Mem.W16(spu + 0x1A8, Mem.U16(origem));
                origem += 2;
            }
            spu = Mem.U32(0x8008CF90);
            Mem.W16(spu + 0x1AA, (ushort)((Mem.U16(spu + 0x1AA) & 0xFFCF) | 0x10));
            if ((Mem.U16(spu + 0x1AE) & 0x400) != 0)
            {
                uint tentativas = 1;
                while ((Mem.U16(Mem.U32(0x8008CF90) + 0x1AE) & 0x400) != 0)
                {
                    if (tentativas > 0xF00)
                    {
                        printf(0x80013780, 0x800137A0);
                        break;
                    }
                    tentativas++;
                }
            }
            tamanho -= bloco;
        }
    }

    public static int SpuIsTransferCompleted(int param_1)
    {
        if (Mem.U32(0x8008CB2C) != 1 && Mem.U32(0x8008CFC4) != 1)
        {
            int concluido = TestEvent(Mem.U32(0x8008CB24));
            if (param_1 == 1)
            {
                while (concluido == 0)
                    concluido = TestEvent(Mem.U32(0x8008CB24));
            }
            else if (concluido != 1)
            {
                return concluido;
            }
            Mem.W32(0x8008CFC4, 1);
        }
        return 1;
    }

    private static ushort CodificarVolume(short volume, short modo)
    {
        ushort prefixo = modo switch
        {
            1 => 0x8000,
            2 => 0x9000,
            3 => 0xA000,
            4 => 0xB000,
            5 => 0xC000,
            6 => 0xD000,
            7 => 0xE000,
            _ => 0
        };
        int valor = prefixo == 0 ? unchecked((ushort)volume) : Math.Clamp(volume, (short)0, (short)0x7F);
        return (ushort)((valor & 0x7FFF) | prefixo);
    }

    private static ushort AtualizarBit(ushort valor, ushort bit, bool ligado) =>
        ligado ? (ushort)(valor | bit) : (ushort)(valor & ~bit);

    private static ushort AlinharEnderecoSpu(uint endereco)
    {
        uint alinhado = (endereco & 7) == 0 ? endereco : (endereco + 8) & ~7u;
        return (ushort)(alinhado >> 3);
    }

    private static ushort NotaParaPitch(ushort baseNota, ushort nota)
    {
        int fracao = ((nota & 0xFF) + (baseNota & 0xFF)) >> 3;
        int oitavaExtra = 0;
        while (fracao > 15)
        {
            fracao -= 16;
            oitavaExtra++;
        }
        int semitons = oitavaExtra + (((nota >> 8) + 0x3C) - (baseNota >> 8));
        int indice = ((semitons % 12) * 16) + Math.Max(fracao, 0);
        uint pitch = Mem.U16(0x8008D2F0u + (uint)(indice * 2));
        int oitavas = semitons / 12 - 5;
        pitch = oitavas < 0 ? pitch >> -oitavas : pitch << oitavas;
        return (ushort)pitch;
    }

    private static bool EnderecoEstaAlocado(uint enderecoSpu)
    {
        uint tabela = Mem.U32(0x8008CFF4);
        if (tabela == 0)
            return false;
        uint enderecoBytes = enderecoSpu << (int)(Mem.U32(0x8008CFB8) & 0x1F);
        int limite = Math.Max(Mem.S32(0x8008CFEC), 0);
        for (int i = 0; i < limite; i++)
        {
            uint inicio = Mem.U32(tabela + (uint)i * 8);
            uint tamanho = Mem.U32(tabela + (uint)i * 8 + 4);
            if ((inicio & 0x80000000) != 0)
                continue;
            if ((inicio & 0x40000000) != 0)
                return false;
            uint baseBloco = inicio & 0x0FFFFFFF;
            if (enderecoBytes >= baseBloco && enderecoBytes < baseBloco + tamanho)
                return true;
        }
        return false;
    }

    private static ushort LerU16(byte[] dados, int deslocamento) =>
        (ushort)(dados[deslocamento] | dados[deslocamento + 1] << 8);

    private static short LerS16(byte[] dados, int deslocamento) => unchecked((short)LerU16(dados, deslocamento));

    private static void EscreverS16(byte[] dados, int deslocamento, short valor)
    {
        dados[deslocamento] = (byte)valor;
        dados[deslocamento + 1] = (byte)(valor >> 8);
    }
}
