// PS1 0x8001EE44  FUN_8001ee44
// Traduzido de: referencia/GAME/8001EE44_FUN_8001ee44.c
// Marca em um bitmap local quais indices de arma (0x800B4395/0x800B4396 por personagem,
// 0xF4 bytes) estao em uso e, para cada arma da tabela g_weapons (0x8009A3C8, 9 words) ainda
// livre, chama o metodo de 0x800BFF00[indice] (ou FUN_8005da8c quando o ponteiro e nulo).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001EE44)]
    public static void FUN_8001ee44()
    {
        using var quadro = new Quadro(64);
        memset(quadro.Endereco, 0, 0x40);
        int iVar3 = 0;
        int iVar2 = 0;
        do
        {
            int iVar1 = S8(0x800B4394u + (uint)iVar2 + 1);
            if (iVar1 != -1)
            {
                W8(quadro.Endereco + (uint)iVar1, 1);
            }
            iVar1 = S8(0x800B4394u + (uint)iVar2 + 2);
            if (iVar1 != -1)
            {
                W8(quadro.Endereco + (uint)iVar1, 1);
            }
            iVar3 = iVar3 + 1;
            iVar2 = iVar2 + 0xF4;
        } while (iVar3 < 8);
        uint piVar4 = 0x8009A3C8u;
        uint pcVar5 = quadro.Endereco;
        do
        {
            int w = S32(piVar4);
            if ((w != -1) && (U8(pcVar5) == 0))
            {
                uint alvo = U32(0x800BFF00u + (uint)(w * 4));
                if (alvo == 0)
                {
                    FUN_8005da8c(piVar4);
                }
                else
                {
                    Despacho.Chamar(alvo, piVar4);
                }
            }
            pcVar5 = pcVar5 + 1;
            piVar4 = piVar4 + 9 * 4;
        } while ((int)pcVar5 < (int)(quadro.Endereco + 0x40));
    }
}
