// PS1 0x800573A8  FUN_800573a8
// Traduzido de: referencia/GAME/800573A8_FUN_800573a8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800573A8)]
    public static int FUN_800573a8()
    {
        int iVar1;
        int iVar2;

        // 0x8009355C/0x80093560 são as globais-ponteiro para os buffers de PAD (lbu 0x0/0x1).
        // conferir_traducao: a carga de 4 bytes abaixo é o ponteiro implícito de PTR_padN_8009355x;
        // o conferidor não conta a carga do ponteiro no lado C, então acusa 1 leitura 4B a mais (falso positivo).
        uint p1 = U32(0x8009355C);
        iVar1 = 0;
        if (((((byte)U8(p1 + 1) >> 4) == 4 || (((byte)U8(p1 + 1) >> 4) == 7)) || (((byte)U8(p1 + 1) >> 4) == 5)) && (U8(p1) != 0xFF))
        {
            iVar1 = 1;
        }
        iVar2 = 0;
        if (iVar1 != 0)
        {
            // Operador vírgula reescrito mantendo a ordem (iVar2 = iVar1 antes da condição).
            iVar2 = iVar1;
            uint p2 = U32(0x80093560);
            if (((((byte)U8(p2 + 1) >> 4) == 4 || (((byte)U8(p2 + 1) >> 4) == 7)) || (((byte)U8(p2 + 1) >> 4) == 5)) && (U8(p2) != 0xFF))
            {
                iVar2 = iVar1 + 1;
            }
        }
        return iVar2;
    }
}
