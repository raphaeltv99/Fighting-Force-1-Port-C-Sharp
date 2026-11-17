// PS1 0x8005C17C  FUN_8005c17c
// Traduzido de: referencia/GAME/8005C17C_FUN_8005c17c.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Globais: 0x80081720, 0x8008D4A4, 0x8008D4A8, 0x8008D4AC, 0x8009403C, 0x80097408 (tabela de
// ponteiros de funcao), 0x800B89F0..0x800B89FC (entradas de 9 words) e 0x800B8A14.
// Chamada por ponteiro: o assembly (0x8005C240-0x8005C254) monta 0x80097408 + iVar2*4, carrega o
// alvo em v0 e faz "jalr ra, v0" com a0 = s0 (a entrada corrente); a1..a3 nao sao preparados aqui.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005C17C)]
    public static void FUN_8005c17c()
    {
        uint piVar1;   // int*
        int iVar2;
        int iVar3;

        FUN_80011c60();
        piVar1 = 0x800B89F0u;
        iVar3 = 0;
        if (0 < S32(0x8009403C))
        {
            do
            {
                iVar2 = S32(piVar1);
                if (iVar2 != 0x37)
                {
                    if ((S32(0x80081720 + (uint)(iVar2 * 4))) == 0)
                    {
                        do
                        {
                            FUN_80061120();
                        } while (true);
                    }
                    FUN_80010040();
                    FUN_800100c4(S32(piVar1 + 1 * 4) - S32(0x8008D4A4), S32(piVar1 + 2 * 4) - S32(0x8008D4A8), S32(piVar1 + 3 * 4) - S32(0x8008D4AC));
                    FUN_800101cc(0x8000);
                    Despacho.Chamar(U32(0x80097408 + (uint)(iVar2 * 4)), piVar1);
                    FUN_80010028();
                }
                iVar3 = iVar3 + 1;
                piVar1 = piVar1 + 9 * 4;
            } while (iVar3 < S32(0x8009403C));
        }
        return;
    }
}
