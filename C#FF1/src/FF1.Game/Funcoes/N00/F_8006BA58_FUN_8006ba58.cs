// PS1 0x8006BA58  FUN_8006ba58
// Traduzido de: referencia/GAME/8006BA58_FUN_8006ba58.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006BA58)]
    public static void FUN_8006ba58(uint param_1)
    {
        int iVar1;
        uint uVar2;

        // DAT_80093cf0..DAT_80093cf3 lidos com lb (byte com sinal); DAT_80092464, DAT_80092468,
        // DAT_8009246c e DAT_80092470 lidos com lw.
        // (&DAT_800b6e90)[idx] (0x800B6E90) e (&PTR_s_CAR_PARK_LEVEL_8007f79c)[iVar1] (0x8007F79C)
        // usam escala 4: o assembly faz sll 2 antes de somar e lw para ler (array de words).
        // O cabeçalho do .c só declara 0x800B6E8C, então o conferir_traducao assume 1 byte para
        // DAT_800b6e90 e acusa a leitura U32 como "largura" (falso positivo; o assembly mostra lw).
        iVar1 = S8(0x80093CF0);
        uVar2 = U32(0x80092464);
        if (iVar1 != -1)
        {
            uVar2 = U32(0x80092468);
        }
        if ((iVar1 == -1) || (iVar1 == -2))
        {
            sprintf(param_1, uVar2);
        }
        else if (S8(0x80093CF1) == 1)
        {
            sprintf(param_1, U32(0x8009246C),
                U32(0x800B6E90 + (uint)(S8(0x80093CF2) * 4)),
                U32(0x8007F79C + (uint)(iVar1 * 4)));
        }
        else
        {
            sprintf(param_1, U32(0x80092470),
                U32(0x800B6E90 + (uint)(S8(0x80093CF2) * 4)),
                U32(0x800B6E90 + (uint)(S8(0x80093CF3) * 4)),
                U32(0x8007F79C + (uint)(iVar1 * 4)));
        }
        return;
    }
}
