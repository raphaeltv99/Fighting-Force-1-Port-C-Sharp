// PS1 0x80052878  FUN_80052878
// Traduzido de: referencia/GAME/80052878_FUN_80052878.c
// Escolhe a voz do personagem param_1 pela tabela de ids 0x800B434C (passo de 2 bytes):
// 0x20 -> 0x4C..0x4E aleatorio; 0x31 -> 0xB1; 0x0E -> 0xD2; demais -> 0x21..0x23 aleatorio.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80052878)]
    public static void FUN_80052878(int param_1)
    {
        short sVar1 = S16(0x800B434Cu + (uint)(param_1 * 0x7A * 2));
        int iVar2;
        if (sVar1 == 0x20)
        {
            iVar2 = (int)(rand() % 3u) + 0x4C;
        }
        else if (sVar1 == 0x31)
        {
            iVar2 = 0xB1;
        }
        else
        {
            iVar2 = 0xD2;
            if (sVar1 != 0x0E)
            {
                // C: rand(0xd2); o argumento extra nao afeta o gerador
                iVar2 = (int)(rand() % 3u) + 0x21;
            }
        }
        FUN_80056670(iVar2, 0xFF, 0x1800);
        return;
    }
}
