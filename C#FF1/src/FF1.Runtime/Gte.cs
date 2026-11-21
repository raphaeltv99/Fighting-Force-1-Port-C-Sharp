using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("FF1.Tests")]

// GTE (Geometry Transformation Engine) - Registradores de dados e controle

namespace FF1.Runtime;

/// <summary>
/// Implementação dos 64 registradores do GTE (COP2).
/// 32 registradores de dados (0-31) e 32 de controle (32-63).
///
/// Segue a especificação em docs/fases/FASE_5_GTE.md
/// </summary>
public static partial class Gte
{
    // ==================== REGISTRADORES DE DADOS (0-31) ====================

    // Registros V0, V1, V2: armazenam coordenadas X,Y no baixo e Z no alto
    // Cada um usa 64 bits: VXn = s16(v & 0xFFFF), VYn = s16(v >> 16)
    private static ulong _vxy0;   // baixo dos bits 0-31 contém VX0, alto contém VY0
    private static short _vz0;
    private static ulong _vxy1;
    private static short _vz1;
    private static ulong _vxy2;
    private static short _vz2;

    // RGBC: 4 bytes para R, G, B, CODE
    private static int _rgbc;

    // OTZ: u16 sem sinal (usado em diversos comandos)
    private static ushort _otz;

    // IR0-IR3: usados em cálculos de cor e projeção
    private static short _ir0;
    private static short _ir1;
    private static short _ir2;
    private static short _ir3;

    // SXY0, SXY1, SXY2: projetam coordenadas 2D para exibição
    // Cada um usa 64 bits: SXn = s16(v & 0xFFFF), SYn = s16(v >> 16)
    private static ulong _sxy0;
    private static ulong _sxy1;
    private static ulong _sxy2;

    // SXY2 também empurra a fila: SXY0←SXY1, SXY1←SXY2, SXY2←v (após escrita)

    // SZ0-SZ3: usados em projeção e divisão
    private static ushort _sz0;
    private static ushort _sz1;
    private static ushort _sz2;
    private static ushort _sz3;

    // RGB0, RGB1, RGB2: cores intermediárias (32 bits)
    private static int _rgb0;
    private static int _rgb1;
    private static int _rgb2;

    // RES1: registro sem uso conhecido
    private static int _res1;

    // MAC0-MAC3: acumuladores de 32 bits com sinal (usados em multiplicações)
    private static long _mac0;
    private static long _mac1;
    private static long _mac2;
    private static long _mac3;

    // IRGB: igual ao ORGB
    private static int _irgb;

    // LZCS, LZCR: usados em compressão de dados (LZ77)
    private static int _lzcs;
    private static int _lzcr;

    // ==================== REGISTRADORES DE CONTROLE (32-63) ====================

    // Matriz de rotação RT: 4x3 matriz para transformações 3D
    private static short[,] _rt = new short[4, 3];  // RT[i,j] onde i=0..3, j=0..2 (C# usa 0-based)

    // Tradução TR: vetor de translação (TRX, TRY, TRZ)
    private static int _trx;
    private static int _try;
    private static int _trz;

    // Matriz de luz L: 4x3 matriz para iluminação
    private static short[,] _l = new short[4, 3];  // L[i,j] onde i=0..3, j=0..2

    // Matriz de cor LR: 4x3 matriz para cores de vértice
    private static short[,] _lr = new short[4, 3];  // LR[i,j] onde i=0..3, j=0..2

    // RFC, GFC, BFC: fatores de correção de cor (32 bits)
    private static int _rfc;
    private static int _gfc;
    private static int _bfc;
    private static int _rbk;
    private static int _gbk;
    private static int _bbk;

    // OFX, OFY: offsets de exibição (ponto fixo 16.16)
    private static int _ofx;
    private static int _ofy;

    // H: usado em divisão e projeção
    private static int _h;

    // DQA, DQB: usados em NCLIP e outros cálculos
    private static short _dqa;
    private static int _dqb;

    // ZSF3, ZSF4: registradores auxiliares
    private static short _zsf3;
    private static short _zsf4;

    // FLAG: bandeira de erro (apenas bits 12-30 significativos)
    private static uint _flag;

    // ==================== TABELA UNR PARA DIVISÃO ====================

    /// <summary>
    /// Tabela UNR para divisão rápida no comando RTPT.
    /// Fórmula: UNR[i] = max(0, (0x40000 / (i + 0x100) + 1) / 2 - 0x101)
    /// Valores de conferência: UNR[0]=255, UNR[1]=253, UNR[4]=247, UNR[256]=0
    /// </summary>
    internal static readonly ushort[] Unr = new ushort[257];

    static Gte()
    {
        for (int i = 0; i < Unr.Length; i++)
        {
            Unr[i] = (ushort)Math.Max(0, ((0x40000 / (i + 0x100) + 1) / 2 - 0x101));
        }
    }

    private static uint Empacotar(short baixo, short alto) =>
        (uint)(ushort)baixo | ((uint)(ushort)alto << 16);

    private static uint LerOrgb()
    {
        static uint Canal(short ir) => (uint)Math.Clamp((int)ir / 0x80, 0, 0x1F);
        return Canal(_ir1) | (Canal(_ir2) << 5) | (Canal(_ir3) << 10);
    }

    // ==================== ACESSORES GLOBAIS DE REGISTROS ====================

    /// <summary>
    /// Lê um registrador de dados pelo seu número (0-31).
    /// </summary>
    public static uint LerDado(int n) => n switch
    {
        0 => (uint)_vxy0,
        1 => (uint)(int)_vz0,
        2 => (uint)_vxy1,
        3 => (uint)(int)_vz1,
        4 => (uint)_vxy2,
        5 => (uint)(int)_vz2,
        6 => (uint)_rgbc,
        7 => (uint)_otz,
        8 => (uint)(int)_ir0,
        9 => (uint)(int)_ir1,
        10 => (uint)(int)_ir2,
        11 => (uint)(int)_ir3,
        12 => (uint)_sxy0,
        13 => (uint)_sxy1,
        14 => (uint)_sxy2,
        15 => (uint)_sxy2,
        16 => (uint)_sz0,
        17 => (uint)_sz1,
        18 => (uint)_sz2,
        19 => (uint)_sz3,
        20 => (uint)_rgb0,
        21 => (uint)_rgb1,
        22 => (uint)_rgb2,
        23 => (uint)_res1,
        24 => (uint)_mac0,
        25 => (uint)_mac1,
        26 => (uint)_mac2,
        27 => (uint)_mac3,
        28 => LerOrgb(),
        29 => LerOrgb(),
        30 => (uint)_lzcs,
        31 => (uint)_lzcr,
        _ => throw new ArgumentOutOfRangeException(nameof(n), n, "Registrador inválido")
    };

    /// <summary>
    /// Escreve em um registrador de dados pelo seu número (0-31).
    /// </summary>
    public static void EscreverDado(int n, uint v)
    {
        switch (n)
        {
            case 0: _vxy0 = v; break;
            case 1: _vz0 = (short)v; break;
            case 2: _vxy1 = v; break;
            case 3: _vz1 = (short)v; break;
            case 4: _vxy2 = v; break;
            case 5: _vz2 = (short)v; break;
            case 6: _rgbc = (int)v; break;
            case 7: _otz = (ushort)v; break;
            case 8: _ir0 = (short)v; break;
            case 9: _ir1 = (short)v; break;
            case 10: _ir2 = (short)v; break;
            case 11: _ir3 = (short)v; break;
            case 12: _sxy0 = v; break;
            case 13: _sxy1 = v; break;
            case 14: _sxy2 = v; break;
            case 15:
                _sxy0 = _sxy1;
                _sxy1 = _sxy2;
                _sxy2 = v;
                break;
            case 16: _sz0 = (ushort)v; break;
            case 17: _sz1 = (ushort)v; break;
            case 18: _sz2 = (ushort)v; break;
            case 19: _sz3 = (ushort)v; break;
            case 20: _rgb0 = (int)v; break;
            case 21: _rgb1 = (int)v; break;
            case 22: _rgb2 = (int)v; break;
            case 23: _res1 = (int)v; break;
            case 24: _mac0 = (int)v; break;
            case 25: _mac1 = (int)v; break;
            case 26: _mac2 = (int)v; break;
            case 27: _mac3 = (int)v; break;
            case 28:
                _irgb = (int)(v & 0x7FFF);
                _ir1 = (short)((v & 0x1F) * 0x80);
                _ir2 = (short)(((v >> 5) & 0x1F) * 0x80);
                _ir3 = (short)(((v >> 10) & 0x1F) * 0x80);
                break;
            case 29: break;
            case 30: WriteLzcs((int)v); break;
            case 31: break;
            default: throw new ArgumentOutOfRangeException(nameof(n), n, "Registrador inválido");
        }
    }

    /// <summary>
    /// Lê um registrador de controle pelo seu número (32-63).
    /// </summary>
    public static uint LerControle(int n) => (n - 32) switch
    {
        0 => Empacotar(_rt[0, 0], _rt[0, 1]),
        1 => Empacotar(_rt[0, 2], _rt[1, 0]),
        2 => Empacotar(_rt[1, 1], _rt[1, 2]),
        3 => Empacotar(_rt[2, 0], _rt[2, 1]),
        4 => (uint)(int)_rt[2, 2],
        5 => (uint)_trx,
        6 => (uint)_try,
        7 => (uint)_trz,
        8 => Empacotar(_l[0, 0], _l[0, 1]),
        9 => Empacotar(_l[0, 2], _l[1, 0]),
        10 => Empacotar(_l[1, 1], _l[1, 2]),
        11 => Empacotar(_l[2, 0], _l[2, 1]),
        12 => (uint)(int)_l[2, 2],
        13 => (uint)_rbk,
        14 => (uint)_gbk,
        15 => (uint)_bbk,
        16 => Empacotar(_lr[0, 0], _lr[0, 1]),
        17 => Empacotar(_lr[0, 2], _lr[1, 0]),
        18 => Empacotar(_lr[1, 1], _lr[1, 2]),
        19 => Empacotar(_lr[2, 0], _lr[2, 1]),
        20 => (uint)(int)_lr[2, 2],
        21 => (uint)_rfc,
        22 => (uint)_gfc,
        23 => (uint)_bfc,
        24 => (uint)_ofx,
        25 => (uint)_ofy,
        26 => (uint)(int)(short)_h,
        27 => (uint)(int)_dqa,
        28 => (uint)_dqb,
        29 => (uint)(int)_zsf3,
        30 => (uint)(int)_zsf4,
        31 => ReadFlag(),
        _ => throw new ArgumentOutOfRangeException(nameof(n), n, "Registrador de controle inválido")
    };

    /// <summary>
    /// Escreve em um registrador de controle pelo seu número (32-63).
    /// </summary>
    public static void EscreverControle(int n, uint v)
    {
        switch (n - 32)
        {
            case 0: _rt[0, 0] = (short)v; _rt[0, 1] = (short)(v >> 16); break;
            case 1: _rt[0, 2] = (short)v; _rt[1, 0] = (short)(v >> 16); break;
            case 2: _rt[1, 1] = (short)v; _rt[1, 2] = (short)(v >> 16); break;
            case 3: _rt[2, 0] = (short)v; _rt[2, 1] = (short)(v >> 16); break;
            case 4: _rt[2, 2] = (short)v; break;
            case 5: _trx = (int)v; break;
            case 6: _try = (int)v; break;
            case 7: _trz = (int)v; break;
            case 8: _l[0, 0] = (short)v; _l[0, 1] = (short)(v >> 16); break;
            case 9: _l[0, 2] = (short)v; _l[1, 0] = (short)(v >> 16); break;
            case 10: _l[1, 1] = (short)v; _l[1, 2] = (short)(v >> 16); break;
            case 11: _l[2, 0] = (short)v; _l[2, 1] = (short)(v >> 16); break;
            case 12: _l[2, 2] = (short)v; break;
            case 13: _rbk = (int)v; break;
            case 14: _gbk = (int)v; break;
            case 15: _bbk = (int)v; break;
            case 16: _lr[0, 0] = (short)v; _lr[0, 1] = (short)(v >> 16); break;
            case 17: _lr[0, 2] = (short)v; _lr[1, 0] = (short)(v >> 16); break;
            case 18: _lr[1, 1] = (short)v; _lr[1, 2] = (short)(v >> 16); break;
            case 19: _lr[2, 0] = (short)v; _lr[2, 1] = (short)(v >> 16); break;
            case 20: _lr[2, 2] = (short)v; break;
            case 21: _rfc = (int)v; break;
            case 22: _gfc = (int)v; break;
            case 23: _bfc = (int)v; break;
            case 24: _ofx = (int)v; break;
            case 25: _ofy = (int)v; break;
            case 26: _h = (ushort)v; break;
            case 27: _dqa = (short)v; break;
            case 28: _dqb = (int)v; break;
            case 29: _zsf3 = (short)v; break;
            case 30: _zsf4 = (short)v; break;
            case 31: WriteFlag(v); break;
            default: throw new ArgumentOutOfRangeException(nameof(n), n, "Registrador de controle inválido");
        }
    }

    // ==================== DIVISÃO E LIMITADORES (T5.2) ====================

    private const uint MascaraFlags = 0x7FFFF000;
    private const uint MascaraFlagResumo = 0x7F87E000;

    private static int ZerosEsquerda16(ushort valor)
    {
        int zeros = 0;
        for (int bit = 15; bit >= 0 && (valor & (1 << bit)) == 0; bit--)
            zeros++;
        return zeros;
    }

    public static int DividirRTPT(int h, int sz3)
    {
        if (h >= (long)sz3 * 2)
        {
            _flag |= 1u << 17;
            return 0x1FFFF;
        }

        int z = ZerosEsquerda16((ushort)sz3);
        long n = (long)h << z;
        long d = (long)sz3 << z;
        int indice = (int)((d - 0x7FC0) >> 7);
        long u = Unr[indice] + 0x101L;
        d = (0x2000080L - d * u) >> 8;
        d = (0x80L + d * u) >> 8;
        return LimE((n * d + 0x8000) >> 16);
    }

    private static short LimB(long valor, bool lm, int bit)
    {
        long limitado = Math.Clamp(valor, lm ? 0 : -0x8000, 0x7FFF);
        if (limitado != valor) _flag |= 1u << bit;
        return (short)limitado;
    }

    public static short LimB1(long valor, bool lm) => LimB(valor, lm, 24);
    public static short LimB2(long valor, bool lm) => LimB(valor, lm, 23);
    public static short LimB3(long valor, bool lm) => LimB(valor, lm, 22);

    private static short LimBi(int indice, long valor, bool lm) => indice switch
    {
        1 => LimB1(valor, lm),
        2 => LimB2(valor, lm),
        3 => LimB3(valor, lm),
        _ => throw new ArgumentOutOfRangeException(nameof(indice))
    };

    private static byte LimC(long valor, int bit)
    {
        long limitado = Math.Clamp(valor, 0, 0xFF);
        if (limitado != valor) _flag |= 1u << bit;
        return (byte)limitado;
    }

    public static byte LimC1(long valor) => LimC(valor, 21);
    public static byte LimC2(long valor) => LimC(valor, 20);
    public static byte LimC3(long valor) => LimC(valor, 19);

    public static ushort LimD(long valor)
    {
        long limitado = Math.Clamp(valor, 0, 0xFFFF);
        if (limitado != valor) _flag |= 1u << 18;
        return (ushort)limitado;
    }

    public static int LimE(long valor)
    {
        long limitado = Math.Clamp(valor, 0, 0x1FFFF);
        if (limitado != valor) _flag |= 1u << 17;
        return (int)limitado;
    }

    public static short LimG1(long valor)
    {
        long limitado = Math.Clamp(valor, -0x400, 0x3FF);
        if (limitado != valor) _flag |= 1u << 14;
        return (short)limitado;
    }

    public static short LimG2(long valor)
    {
        long limitado = Math.Clamp(valor, -0x400, 0x3FF);
        if (limitado != valor) _flag |= 1u << 13;
        return (short)limitado;
    }

    public static short LimH(long valor)
    {
        long limitado = Math.Clamp(valor, 0, 0x1000);
        if (limitado != valor) _flag |= 1u << 12;
        return (short)limitado;
    }

    internal static uint CalcularFlag() =>
        _flag | ((_flag & MascaraFlagResumo) != 0 ? 0x80000000u : 0);

    private static short LerVx(int vertice) => vertice switch
    {
        0 => (short)(uint)_vxy0,
        1 => (short)(uint)_vxy1,
        2 => (short)(uint)_vxy2,
        _ => throw new ArgumentOutOfRangeException(nameof(vertice))
    };

    private static short LerVy(int vertice) => vertice switch
    {
        0 => (short)((uint)_vxy0 >> 16),
        1 => (short)((uint)_vxy1 >> 16),
        2 => (short)((uint)_vxy2 >> 16),
        _ => throw new ArgumentOutOfRangeException(nameof(vertice))
    };

    private static short LerVz(int vertice) => vertice switch
    {
        0 => _vz0,
        1 => _vz1,
        2 => _vz2,
        _ => throw new ArgumentOutOfRangeException(nameof(vertice))
    };

    private static void VerificarOverflowMac(int indice, long valor)
    {
        long limite = 1L << 43;
        if (valor >= limite) _flag |= 1u << (31 - indice);
        if (valor < -limite) _flag |= 1u << (28 - indice);
    }

    private static void GravarMac(int indice, long valor)
    {
        switch (indice)
        {
            case 1: _mac1 = valor; break;
            case 2: _mac2 = valor; break;
            case 3: _mac3 = valor; break;
            default: throw new ArgumentOutOfRangeException(nameof(indice));
        }
    }

    private static void GravarIr(int indice, short valor)
    {
        switch (indice)
        {
            case 1: _ir1 = valor; break;
            case 2: _ir2 = valor; break;
            case 3: _ir3 = valor; break;
            default: throw new ArgumentOutOfRangeException(nameof(indice));
        }
    }

    private static void GravarMac0(long valor)
    {
        if (valor > int.MaxValue) _flag |= 1u << 16;
        if (valor < int.MinValue) _flag |= 1u << 15;
        _mac0 = valor;
    }

    private static void ExecutarMvmva(uint cmd)
    {
        int mx = (int)((cmd >> 17) & 3);
        int v = (int)((cmd >> 15) & 3);
        if (mx != 0 || v != 0)
        {
            Log.Erro($"MVMVA com mx/v não suportado: 0x{cmd:X8}");
            throw new NotSupportedException($"MVMVA com mx={mx}, v={v} não é suportado.");
        }

        int cv = (int)((cmd >> 13) & 3);
        int deslocamento = (int)((cmd >> 19) & 1) * 12;
        bool lm = ((cmd >> 10) & 1) != 0;
        short vx = LerVx(0);
        short vy = LerVy(0);
        short vz = LerVz(0);

        for (int linha = 0; linha < 3; linha++)
        {
            long traducao = cv == 0 ? linha switch
            {
                0 => _trx,
                1 => _try,
                _ => _trz
            } : 0;

            long soma = traducao * 0x1000L
                + (long)_rt[linha, 0] * vx
                + (long)_rt[linha, 1] * vy
                + (long)_rt[linha, 2] * vz;
            int indice = linha + 1;
            VerificarOverflowMac(indice, soma);
            long mac = soma >> deslocamento;
            GravarMac(indice, mac);
            GravarIr(indice, LimBi(indice, mac, lm));
        }
    }

    private static void ExecutarRtpt(uint cmd)
    {
        int deslocamento = (int)((cmd >> 19) & 1) * 12;
        int deslocamentoZ = (1 - (int)((cmd >> 19) & 1)) * 12;
        bool lm = ((cmd >> 10) & 1) != 0;

        for (int vertice = 0; vertice < 3; vertice++)
        {
            short vx = LerVx(vertice);
            short vy = LerVy(vertice);
            short vz = LerVz(vertice);

            for (int linha = 0; linha < 3; linha++)
            {
                long traducao = linha switch
                {
                    0 => _trx,
                    1 => _try,
                    _ => _trz
                };
                long soma = traducao * 0x1000L
                    + (long)_rt[linha, 0] * vx
                    + (long)_rt[linha, 1] * vy
                    + (long)_rt[linha, 2] * vz;
                int indice = linha + 1;
                VerificarOverflowMac(indice, soma);
                long mac = soma >> deslocamento;
                GravarMac(indice, mac);
                GravarIr(indice, LimBi(indice, mac, lm));
            }

            _sz0 = _sz1;
            _sz1 = _sz2;
            _sz2 = _sz3;
            _sz3 = LimD(_mac3 >> deslocamentoZ);

            int div = DividirRTPT(_h, _sz3);
            // T12.7: widescreen Hor+ — o X relativo ao centro (OFX) é comprimido em 3/4.
            long mx = (CamadaPc.Widescreen ? ((long)div * _ir1 * 3) >> 2 : (long)div * _ir1) + _ofx;
            long my = (long)div * _ir2 + _ofy;
            _sxy0 = _sxy1;
            _sxy1 = _sxy2;
            _sxy2 = Empacotar(LimG1(mx >> 16), LimG2(my >> 16));
            GravarMac0(my);
            if (GeometriaPrecisa.Ativa)
                RegistrarVerticePreciso(vx, vy, vz, deslocamento);

            if (vertice == 2)
            {
                long m0 = (long)div * _dqa + _dqb;
                GravarMac0(m0);
                _ir0 = LimH(m0 >> 12);
            }
        }
    }

    // T12.1: refaz a projeção do vértice em ponto flutuante, sem tocar em nenhum registrador nem flag do
    // GTE: x = OFX + H·IR1/SZ e y = OFY + H·IR2/SZ, com IR e SZ antes do truncamento e da divisão UNR.
    private static void RegistrarVerticePreciso(short vx, short vy, short vz, int deslocamento)
    {
        double ir1 = ((double)_trx * 0x1000 + (double)_rt[0, 0] * vx + (double)_rt[0, 1] * vy + (double)_rt[0, 2] * vz)
            / (1L << deslocamento);
        double ir2 = ((double)_try * 0x1000 + (double)_rt[1, 0] * vx + (double)_rt[1, 1] * vy + (double)_rt[1, 2] * vz)
            / (1L << deslocamento);
        double z = ((double)_trz * 0x1000 + (double)_rt[2, 0] * vx + (double)_rt[2, 1] * vy + (double)_rt[2, 2] * vz)
            / 4096.0;
        // T12.8: o mesmo vértice do modelo tem a mesma entrada (VX, VY, VZ) em todos os quadros; vértices espelhados
        // (perna esquerda × direita) têm entradas diferentes.
        ulong id = (ulong)(ushort)vx | ((ulong)(ushort)vy << 16) | ((ulong)(ushort)vz << 32) | (1UL << 63);
        if (z <= 0 || Math.Abs(ir1) > 0x7FFF || Math.Abs(ir2) > 0x7FFF || _h >= z * 2)
        {
            GeometriaPrecisa.Registrar((uint)_sxy2, double.NaN, double.NaN, 0, id);
            return;
        }
        double x = _ofx / 65536.0 + _h * ir1 / z * (CamadaPc.Widescreen ? CamadaPc.FatorWidescreen : 1.0);
        double y = _ofy / 65536.0 + _h * ir2 / z;
        GeometriaPrecisa.Registrar((uint)_sxy2, x, y, z, id);
    }

    private static short LerSx(ulong sxy) => (short)(uint)sxy;
    private static short LerSy(ulong sxy) => (short)((uint)sxy >> 16);

    private static void ExecutarNclip()
    {
        long sx0 = LerSx(_sxy0);
        long sy0 = LerSy(_sxy0);
        long sx1 = LerSx(_sxy1);
        long sy1 = LerSy(_sxy1);
        long sx2 = LerSx(_sxy2);
        long sy2 = LerSy(_sxy2);
        long mac0 = sx0 * sy1 + sx1 * sy2 + sx2 * sy0
            - sx0 * sy2 - sx1 * sy0 - sx2 * sy1;
        GravarMac0(mac0);
    }

    private static void ExecutarOp(uint cmd)
    {
        int deslocamento = (int)((cmd >> 19) & 1) * 12;
        bool lm = ((cmd >> 10) & 1) != 0;
        long d1 = _rt[0, 0];
        long d2 = _rt[1, 1];
        long d3 = _rt[2, 2];
        long[] somas =
        {
            (long)_ir3 * d2 - (long)_ir2 * d3,
            (long)_ir1 * d3 - (long)_ir3 * d1,
            (long)_ir2 * d1 - (long)_ir1 * d2
        };

        for (int i = 0; i < somas.Length; i++)
        {
            int indice = i + 1;
            VerificarOverflowMac(indice, somas[i]);
            long mac = somas[i] >> deslocamento;
            GravarMac(indice, mac);
            GravarIr(indice, LimBi(indice, mac, lm));
        }
    }

    private static void ExecutarSqr(uint cmd)
    {
        int deslocamento = (int)((cmd >> 19) & 1) * 12;
        bool lm = ((cmd >> 10) & 1) != 0;
        short[] ir = { _ir1, _ir2, _ir3 };

        for (int i = 0; i < ir.Length; i++)
        {
            long soma = (long)ir[i] * ir[i];
            int indice = i + 1;
            VerificarOverflowMac(indice, soma);
            long mac = soma >> deslocamento;
            GravarMac(indice, mac);
            GravarIr(indice, LimBi(indice, mac, lm));
        }
    }

    private static void ExecutarGpf(uint cmd)
    {
        int deslocamento = (int)((cmd >> 19) & 1) * 12;
        bool lm = ((cmd >> 10) & 1) != 0;
        short[] ir = { _ir1, _ir2, _ir3 };
        short ir0 = _ir0;

        for (int i = 0; i < ir.Length; i++)
        {
            long soma = (long)ir0 * ir[i];
            int indice = i + 1;
            VerificarOverflowMac(indice, soma);
            long mac = soma >> deslocamento;
            GravarMac(indice, mac);
            GravarIr(indice, LimBi(indice, mac, lm));
        }

        _rgb0 = _rgb1;
        _rgb1 = _rgb2;
        uint code = (uint)_rgbc & 0xFF000000u;
        uint r = LimC1(_mac1 >> 4);
        uint g = LimC2(_mac2 >> 4);
        uint b = LimC3(_mac3 >> 4);
        _rgb2 = (int)(code | r | (g << 8) | (b << 16));
    }

    public static void Comando(uint cmd)
    {
        _flag = 0;
        switch (cmd & 0x3F)
        {
            case 0x12: ExecutarMvmva(cmd); break;
            case 0x30: ExecutarRtpt(cmd); break;
            case 0x06: ExecutarNclip(); break;
            case 0x0C: ExecutarOp(cmd); break;
            case 0x28: ExecutarSqr(cmd); break;
            case 0x3D: ExecutarGpf(cmd); break;
            default:
                Log.Erro($"Comando GTE 0x{cmd:X8} não implementado");
                throw new NotSupportedException($"Comando GTE 0x{cmd:X8} não implementado.");
        }

        _flag = CalcularFlag();
    }

    // ==================== MÉTODOS AUXILIARES PARA ESCRITA POR CAMPO ====================


    /// <summary>
    /// Escreve no registrador VXY0: baixo = VX0, alto = VY0.
    /// </summary>
    public static void WriteVxy0(int vx0, int vy0)
    {
        _vxy0 = ((ulong)(vy0 & 0xFFFF) << 16) | (uint)(vx0 & 0xFFFF);
    }

    /// <summary>
    /// Lê o registrador VZ0.
    /// </summary>
    public static short ReadVz0() => _vz0;

    /// <summary>
    /// Escreve no registrador VZ0.
    /// </summary>
    public static void WriteVz0(short vz0) => _vz0 = vz0;

    /// <summary>
    /// Lê o registrador VXY1 combinando VX1 e VY1.
    /// </summary>
    public static ulong ReadVxy1() => _vxy1;

    /// <summary>
    /// Escreve no registrador VXY1.
    /// </summary>
    public static void WriteVxy1(int vx1, int vy1)
    {
        _vxy1 = ((ulong)(vy1 & 0xFFFF) << 16) | (uint)(vx1 & 0xFFFF);
    }

    /// <summary>
    /// Lê o registrador VZ1.
    /// </summary>
    public static short ReadVz1() => _vz1;

    /// <summary>
    /// Escreve no registrador VZ1.
    /// </summary>
    public static void WriteVz1(short vz1) => _vz1 = vz1;

    /// <summary>
    /// Lê o registrador VXY2 combinando VX2 e VY2.
    /// </summary>
    public static ulong ReadVxy2() => _vxy2;

    /// <summary>
    /// Escreve no registrador VXY2.
    /// </summary>
    public static void WriteVxy2(int vx2, int vy2)
    {
        _vxy2 = ((ulong)(vy2 & 0xFFFF) << 16) | (uint)(vx2 & 0xFFFF);
    }

    /// <summary>
    /// Lê o registrador VZ2.
    /// </summary>
    public static short ReadVz2() => _vz2;

    /// <summary>
    /// Escreve no registrador VZ2.
    /// </summary>
    public static void WriteVz2(short vz2) => _vz2 = vz2;

    /// <summary>
    /// Lê o registrador RGBC (R, G, B, CODE em 4 bytes).
    /// </summary>
    public static int ReadRgbc() => _rgbc;

    /// <summary>
    /// Escreve no registrador RGBC.
    /// </summary>
    public static void WriteRgbc(int rgbc) => _rgbc = rgbc;

    /// <summary>
    /// Lê o registrador OTZ (u16 sem sinal).
    /// </summary>
    public static ushort ReadOtz() => _otz;

    /// <summary>
    /// Escreve no registrador OTZ.
    /// </summary>
    public static void WriteOtz(ushort otz) => _otz = otz;

    /// <summary>
    /// Lê o registrador IR0.
    /// </summary>
    public static short ReadIr0() => _ir0;

    /// <summary>
    /// Escreve no registrador IR0.
    /// </summary>
    public static void WriteIr0(short ir0) => _ir0 = ir0;

    /// <summary>
    /// Lê o registrador IR1.
    /// </summary>
    public static short ReadIr1() => _ir1;

    /// <summary>
    /// Escreve no registrador IR1.
    /// </summary>
    public static void WriteIr1(short ir1) => _ir1 = ir1;

    /// <summary>
    /// Lê o registrador IR2.
    /// </summary>
    public static short ReadIr2() => _ir2;

    /// <summary>
    /// Escreve no registrador IR2.
    /// </summary>
    public static void WriteIr2(short ir2) => _ir2 = ir2;

    /// <summary>
    /// Lê o registrador IR3.
    /// </summary>
    public static short ReadIr3() => _ir3;

    /// <summary>
    /// Escreve no registrador IR3.
    /// </summary>
    public static void WriteIr3(short ir3) => _ir3 = ir3;

    /// <summary>
    /// Lê o registrador SXY0 combinando SX0 e SY0.
    /// </summary>
    public static ulong ReadSxy0() => _sxy0;

    /// <summary>
    /// Escreve no registrador SXY0: baixo = SX0, alto = SY0.
    /// </summary>
    public static void WriteSxy0(int sx0, int sy0)
    {
        _sxy0 = ((ulong)(sy0 & 0xFFFF) << 16) | (uint)(sx0 & 0xFFFF);
    }

    /// <summary>
    /// Lê o registrador SXY1 combinando SX1 e SY1.
    /// </summary>
    public static ulong ReadSxy1() => _sxy1;

    /// <summary>
    /// Escreve no registrador SXY1: baixo = SX1, alto = SY1.
    /// </summary>
    public static void WriteSxy1(int sx1, int sy1)
    {
        _sxy1 = ((ulong)(sy1 & 0xFFFF) << 16) | (uint)(sx1 & 0xFFFF);
    }

    /// <summary>
    /// Lê o registrador SXY2 combinando SX2 e SY2.
    /// </summary>
    public static ulong ReadSxy2() => _sxy2;

    /// <summary>
    /// Escreve no registrador SXY2: baixo = SX2, alto = SY2.
    /// Também empurra a fila: SXY0←SXY1, SXY1←SXY2.
    /// </summary>
    public static void WriteSxy2(int sx2, int sy2)
    {
        _sxy2 = ((ulong)(sy2 & 0xFFFF) << 16) | (uint)(sx2 & 0xFFFF);
        _sxy0 = _sxy1;
        _sxy1 = _sxy2;
    }

    /// <summary>
    /// Lê o registrador SZ0.
    /// </summary>
    public static ushort ReadSz0() => _sz0;

    /// <summary>
    /// Escreve no registrador SZ0.
    /// </summary>
    public static void WriteSz0(ushort sz0) => _sz0 = sz0;

    /// <summary>
    /// Lê o registrador SZ1.
    /// </summary>
    public static ushort ReadSz1() => _sz1;

    /// <summary>
    /// Escreve no registrador SZ1.
    /// </summary>
    public static void WriteSz1(ushort sz1) => _sz1 = sz1;

    /// <summary>
    /// Lê o registrador SZ2.
    /// </summary>
    public static ushort ReadSz2() => _sz2;

    /// <summary>
    /// Escreve no registrador SZ2.
    /// </summary>
    public static void WriteSz2(ushort sz2) => _sz2 = sz2;

    /// <summary>
    /// Lê o registrador SZ3.
    /// </summary>
    public static ushort ReadSz3() => _sz3;

    /// <summary>
    /// Escreve no registrador SZ3.
    /// </summary>
    public static void WriteSz3(ushort sz3) => _sz3 = sz3;

    /// <summary>
    /// Lê o registrador RGB0.
    /// </summary>
    public static int ReadRgb0() => _rgb0;

    /// <summary>
    /// Escreve no registrador RGB0.
    /// </summary>
    public static void WriteRgb0(int rgb0) => _rgb0 = rgb0;

    /// <summary>
    /// Lê o registrador RGB1.
    /// </summary>
    public static int ReadRgb1() => _rgb1;

    /// <summary>
    /// Escreve no registrador RGB1.
    /// </summary>
    public static void WriteRgb1(int rgb1) => _rgb1 = rgb1;

    /// <summary>
    /// Lê o registrador RGB2.
    /// </summary>
    public static int ReadRgb2() => _rgb2;

    /// <summary>
    /// Escreve no registrador RGB2.
    /// </summary>
    public static void WriteRgb2(int rgb2) => _rgb2 = rgb2;

    /// <summary>
    /// Lê o registrador RES1 (sem uso).
    /// </summary>
    public static int ReadRes1() => _res1;

    /// <summary>
    /// Escreve no registrador RES1.
    /// </summary>
    public static void WriteRes1(int res1) => _res1 = res1;

    /// <summary>
    /// Lê o acumulador MAC0.
    /// </summary>
    public static long ReadMac0() => _mac0;

    /// <summary>
    /// Escreve no acumulador MAC0.
    /// </summary>
    public static void WriteMac0(long mac0) => _mac0 = mac0;

    /// <summary>
    /// Lê o acumulador MAC1.
    /// </summary>
    public static long ReadMac1() => _mac1;

    /// <summary>
    /// Escreve no acumulador MAC1.
    /// </summary>
    public static void WriteMac1(long mac1) => _mac1 = mac1;

    /// <summary>
    /// Lê o acumulador MAC2.
    /// </summary>
    public static long ReadMac2() => _mac2;

    /// <summary>
    /// Escreve no acumulador MAC2.
    /// </summary>
    public static void WriteMac2(long mac2) => _mac2 = mac2;

    /// <summary>
    /// Lê o acumulador MAC3.
    /// </summary>
    public static long ReadMac3() => _mac3;

    /// <summary>
    /// Escreve no acumulador MAC3.
    /// </summary>
    public static void WriteMac3(long mac3) => _mac3 = mac3;

    /// <summary>
    /// Lê o registrador IRGB (igual ao ORGB).
    /// </summary>
    public static int ReadIrgb() => (int)LerOrgb();

    /// <summary>
    /// Escreve no registrador IRGB.
    /// </summary>
    public static void WriteIrgb(int irgb) => EscreverDado(28, unchecked((uint)irgb));

    /// <summary>
    /// Lê o registrador LZCS.
    /// </summary>
    public static int ReadLzcs() => _lzcs;

    /// <summary>
    /// Escreve no registrador LZCS.
    /// </summary>
    public static void WriteLzcs(int lzcs)
    {
        _lzcs = lzcs;
        uint valor = (uint)lzcs;
        bool sinal = (valor & 0x80000000u) != 0;
        int contagem = 0;
        for (uint mascara = 0x80000000u; mascara != 0 && ((valor & mascara) != 0) == sinal; mascara >>= 1)
            contagem++;
        _lzcr = contagem;
    }

    /// <summary>
    /// Lê o registrador LZCR.
    /// </summary>
    public static int ReadLzcr() => _lzcr;

    /// <summary>
    /// Escreve no registrador LZCR.
    /// </summary>
    public static void WriteLzcr(int lzcr) { }

    // ==================== ACESSORES DE REGISTRADORES DE CONTROLE ====================

    /// <summary>
    /// Lê a matriz de rotação RT como array plano de tamanho 12.
    /// </summary>
    public static short[] ReadRt() => _rt.Cast<short>().ToArray();

    /// <summary>
    /// Escreve na matriz de rotação RT: RT[i][j] = valor (onde i,j = 1..3).
    /// </summary>
    public static void WriteRt(int i, int j, short valor)
    {
        if (i < 1 || i > 3 || j < 1 || j > 3) throw new ArgumentOutOfRangeException();
        _rt[i - 1, j - 1] = valor;
    }

    /// <summary>
    /// Lê a matriz de translação TR.
    /// </summary>
    public static (int X, int Y, int Z) ReadTr() => (_trx, _try, _trz);

    /// <summary>
    /// Escreve na matriz de translação TR.
    /// </summary>
    public static void WriteTr(int x, int y, int z) => (_trx, _try, _trz) = (x, y, z);

    /// <summary>
    /// Lê a matriz de luz L como array plano de tamanho 12.
    /// </summary>
    public static short[] ReadL() => _l.Cast<short>().ToArray();

    /// <summary>
    /// Escreve na matriz de luz L: L[i][j] = valor (onde i,j = 1..3).
    /// </summary>
    public static void WriteL(int i, int j, short valor)
    {
        if (i < 1 || i > 3 || j < 1 || j > 3) throw new ArgumentOutOfRangeException();
        _l[i - 1, j - 1] = valor;
    }

    /// <summary>
    /// Lê a matriz de cor LR como array plano de tamanho 12.
    /// </summary>
    public static short[] ReadLr() => _lr.Cast<short>().ToArray();

    /// <summary>
    /// Escreve na matriz de cor LR: LR[i][j] = valor (onde i,j = 1..3).
    /// </summary>
    public static void WriteLr(int i, int j, short valor)
    {
        if (i < 1 || i > 3 || j < 1 || j > 3) throw new ArgumentOutOfRangeException();
        _lr[i - 1, j - 1] = valor;
    }

    /// <summary>
    /// Lê o fator de correção RFC.
    /// </summary>
    public static int ReadRfc() => _rfc;

    /// <summary>
    /// Escreve no fator de correção RFC.
    /// </summary>
    public static void WriteRfc(int rfc) => _rfc = rfc;

    /// <summary>
    /// Lê o fator de correção GFC.
    /// </summary>
    public static int ReadGfc() => _gfc;

    /// <summary>
    /// Escreve no fator de correção GFC.
    /// </summary>
    public static void WriteGfc(int gfc) => _gfc = gfc;

    /// <summary>
    /// Lê o fator de correção BFC.
    /// </summary>
    public static int ReadBfc() => _bfc;

    /// <summary>
    /// Escreve no fator de correção BFC.
    /// </summary>
    public static void WriteBfc(int bfc) => _bfc = bfc;

    /// <summary>
    /// Lê o offset de exibição OFX (ponto fixo 16.16).
    /// </summary>
    public static int ReadOfx() => _ofx;

    /// <summary>
    /// Escreve no offset de exibição OFX.
    /// </summary>
    public static void WriteOfx(int ofx) => _ofx = ofx;

    /// <summary>
    /// Lê o offset de exibição OFY (ponto fixo 16.16).
    /// </summary>
    public static int ReadOfy() => _ofy;

    /// <summary>
    /// Escreve no offset de exibição OFY.
    /// </summary>
    public static void WriteOfy(int ofy) => _ofy = ofy;

    /// <summary>
    /// Lê o registrador H.
    /// </summary>
    public static int ReadH() => _h;

    /// <summary>
    /// Escreve no registrador H (u16 na escrita).
    /// </summary>
    public static void WriteH(int h) => _h = (short)(ushort)h;

    /// <summary>
    /// Lê o registrador DQA.
    /// </summary>
    public static short ReadDqa() => _dqa;

    /// <summary>
    /// Escreve no registrador DQA.
    /// </summary>
    public static void WriteDqa(short dqa) => _dqa = dqa;

    /// <summary>
    /// Lê o registrador DQB.
    /// </summary>
    public static int ReadDqb() => _dqb;

    /// <summary>
    /// Escreve no registrador DQB.
    /// </summary>
    public static void WriteDqb(int dqb) => _dqb = dqb;

    /// <summary>
    /// Lê o registrador ZSF3.
    /// </summary>
    public static short ReadZsf3() => _zsf3;

    /// <summary>
    /// Escreve no registrador ZSF3.
    /// </summary>
    public static void WriteZsf3(short zsf3) => _zsf3 = zsf3;

    /// <summary>
    /// Lê o registrador ZSF4.
    /// </summary>
    public static short ReadZsf4() => _zsf4;

    /// <summary>
    /// Escreve no registrador ZSF4.
    /// </summary>
    public static void WriteZsf4(short zsf4) => _zsf4 = zsf4;

    /// <summary>
    /// Lê o FLAG (apenas bits 12-30 significativos).
    /// </summary>
    public static uint ReadFlag() => CalcularFlag();

    /// <summary>
    /// Escreve no FLAG (apenas os bits 12-30 são guardados).
    /// </summary>
    public static void WriteFlag(uint flag) => _flag = flag & MascaraFlags;

    // ==================== MÉTODOS DE DIVISÃO E LIMITADORES ====================

    /// <summary>
    /// Aplica o limitador LimB1 no registrador IR1.
    /// lm=1: faixa 0..0x7FFF; lm=0: faixa -0x8000..0x7FFF
    /// </summary>
    public static short LimB1(int valor, bool lm)
        => LimB1((long)valor, lm);

    /// <summary>
    /// Aplica o limitador LimB2 no registrador IR2.
    /// </summary>
    public static short LimB2(int valor, bool lm)
        => LimB2((long)valor, lm);

    /// <summary>
    /// Aplica o limitador LimB3 no registrador IR3.
    /// </summary>
    public static short LimB3(int valor, bool lm)
        => LimB3((long)valor, lm);

    /// <summary>
    /// Aplica o limitador LimC1 para cor vermelha (R).
    /// </summary>
    public static byte LimC1(int valor)
        => LimC1((long)valor);

    /// <summary>
    /// Aplica o limitador LimC2 para cor verde (G).
    /// </summary>
    public static byte LimC2(int valor)
        => LimC2((long)valor);

    /// <summary>
    /// Aplica o limitador LimC3 para cor azul (B).
    /// </summary>
    public static byte LimC3(int valor)
        => LimC3((long)valor);

    /// <summary>
    /// Aplica o limitador LimD para SZ3 e OTZ (0..0xFFFF).
    /// </summary>
    public static ushort LimD(int valor)
        => LimD((long)valor);

    /// <summary>
    /// Aplica o limitador LimE para resultados de divisão (máximo 0x1FFFF).
    /// </summary>
    public static int LimE(int valor) => LimE((long)valor);

    /// <summary>
    /// Aplica o limitador LimG1 para SX2 (-0x400..0x3FF).
    /// </summary>
    public static short LimG1(int valor)
        => LimG1((long)valor);

    /// <summary>
    /// Aplica o limitador LimG2 para SY2 (-0x400..0x3FF).
    /// </summary>
    public static short LimG2(int valor)
        => LimG2((long)valor);

    /// <summary>
    /// Aplica o limitador LimH para IR0 (0..0x1000).
    /// </summary>
    public static short LimH(int valor)
        => LimH((long)valor);

    // ==================== INICIALIZAÇÃO ====================

    /// <summary>
    /// Reseta todos os registradores do GTE para valores iniciais.
    /// </summary>
    public static void Reset()
    {
        _vxy0 = 0; _vz0 = 0;
        _vxy1 = 0; _vz1 = 0;
        _vxy2 = 0; _vz2 = 0;
        _rgbc = 0;
        _otz = 0;
        _ir0 = 0; _ir1 = 0; _ir2 = 0; _ir3 = 0;
        _sxy0 = 0; _sxy1 = 0; _sxy2 = 0;
        _sz0 = 0; _sz1 = 0; _sz2 = 0; _sz3 = 0;
        _rgb0 = 0; _rgb1 = 0; _rgb2 = 0;
        _res1 = 0;
        _mac0 = 0; _mac1 = 0; _mac2 = 0; _mac3 = 0;
        _irgb = 0;
        _lzcs = 0; _lzcr = 0;

        // Matriz RT inicializada a zero (já é)
        for (int i = 0; i < 4; i++)
            for (int j = 0; j < 3; j++)
                _rt[i, j] = 0;

        _trx = 0; _try = 0; _trz = 0;

        // Matriz L inicializada a zero (já é)
        for (int i = 0; i < 4; i++)
            for (int j = 0; j < 3; j++)
                _l[i, j] = 0;

        // Matriz LR inicializada a zero (já é)
        for (int i = 0; i < 4; i++)
            for (int j = 0; j < 3; j++)
                _lr[i, j] = 0;

        _rfc = 0; _gfc = 0; _bfc = 0;
        _rbk = 0; _gbk = 0; _bbk = 0;
        _ofx = 0; _ofy = 0;
        _h = 0;
        _dqa = 0; _dqb = 0;
        _zsf3 = 0; _zsf4 = 0;
        _flag = 0;
        GeometriaPrecisa.Limpar();
    }

    public static void Reiniciar() => Reset();
}
