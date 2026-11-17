// PS1 0x8004C4D8  FUN_8004c4d8
// Traduzido de: referencia/GAME/8004C4D8_FUN_8004c4d8.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// As condicoes com virgula do C ((param_3 == X) && (iVar1 = FUN(), iVar1 != 0)) viraram atribuicao
// dentro do proprio if: o curto-circuito continua igual (a chamada so acontece quando param_3 casa).
// conferir_traducao: o [largura] C:81 x C# eh falso positivo do alinhamento heuristico (o if do byte
// 0x7D casa com um if de 4 bytes do bloco anterior); a leitura real e S8 em 0x7D e o if tem 1 acesso.
// (&g_weapons)[x * 9]: g_weapons e undefined4 (0x24 bytes por item); 8004C5A8-8004C5BC monta
// 0x8009A3C8 + lb(0x7e) * 9 * 4.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8004C4D8)]
    public static void FUN_8004c4d8(int param_1, int param_2, int param_3)
    {
        using var quadro = new Quadro(32);   // moldura original (addiu sp,sp,-32)
        int iVar1;
        bool bVar1;

        if ((((param_3 == 0x71) || (param_3 == 0x75)) && (S32((uint)(param_1 + 0xD4)) == 0x6C)) &&
            (S32(0x80093DD0) < S32((uint)(param_1 + 0xD0))))
        {
            param_3 = S32((uint)(param_1 + 200));
        }
        if (((param_3 == 0x6C) || (param_3 == 0x70)) &&
            ((S32((uint)(param_1 + 0xD4)) == 0x71 && (S32(0x80093DD0) < S32((uint)(param_1 + 0xD0))))))
        {
            param_3 = S32((uint)(param_1 + 200));
        }
        if ((S16((uint)(param_1 + 0x34)) == 0x0C) && (param_3 == 0x24))
        {
            param_3 = 0x31;
        }
        if (S8((uint)(param_1 + 0x7E)) != -1)
        {
            iVar1 = S32(Enderecos.g_weapons + (uint)((S8((uint)(param_1 + 0x7E)) * 9) * 4));
            if ((uint)(iVar1 - 499) < 5u)
            {
                if ((param_3 == S32((uint)(param_1 + 200))) && ((iVar1 = (int)FUN_8001a068(param_2, 0x4F)) != 0))
                {
                    param_3 = 0x4F;
                }
            }
            else if (((iVar1 == 0x1DD) || (iVar1 == 0x1EB)) || (iVar1 == 0x1ED))
            {
                if ((param_3 == S32((uint)(param_1 + 200))) && ((iVar1 = (int)FUN_8001a068(param_2, 0x50)) != 0))
                {
                    param_3 = 0x50;
                }
            }
            else if (iVar1 == 0x1EA)
            {
                if ((param_3 == S32((uint)(param_1 + 200))) && ((iVar1 = (int)FUN_8001a068(param_2, 0x51)) != 0))
                {
                    param_3 = 0x51;
                }
            }
            else if (((iVar1 == 0x1FD) || ((uint)(iVar1 - 0x1FB) < 2u)) || (iVar1 == 0x1FA))
            {
                if ((param_3 == S32((uint)(param_1 + 200))) && ((iVar1 = (int)FUN_8001a068(param_2, 0x4C)) != 0))
                {
                    param_3 = 0x4C;
                }
            }
            else if (0x209 < iVar1)
            {
                if ((param_3 == S32((uint)(param_1 + 200))) && ((iVar1 = (int)FUN_8001a068(param_2, 0x46)) != 0))
                {
                    param_3 = 0x46;
                }
                if ((param_3 == S32((uint)(param_1 + 0xCC))) && ((iVar1 = (int)FUN_8001a068(param_2, 0x55)) != 0))
                {
                    param_3 = 0x55;
                }
                if ((param_3 == 0x57) && ((iVar1 = (int)FUN_8001a068(param_2, 0x55)) != 0))
                {
                    param_3 = 0x55;
                }
                if ((param_3 == 0x62) && ((iVar1 = (int)FUN_8001a068(param_2, 0x66)) != 0))
                {
                    param_3 = 0x66;
                }
                if ((param_3 == 0x67) && ((iVar1 = (int)FUN_8001a068(param_2, 0x6B)) != 0))
                {
                    param_3 = 0x6B;
                }
                if ((param_3 == 0x71) && ((iVar1 = (int)FUN_8001a068(param_2, 0x75)) != 0))
                {
                    param_3 = 0x75;
                }
                if ((param_3 == 0x6C) && ((iVar1 = (int)FUN_8001a068(param_2, 0x70)) != 0))
                {
                    param_3 = 0x70;
                }
                if ((param_3 == 0x9F) && ((iVar1 = (int)FUN_8001a068(param_2, 0xA1)) != 0))
                {
                    param_3 = 0xA1;
                }
                if ((param_3 == 0xA0) && ((iVar1 = (int)FUN_8001a068(param_2, 0xA2)) != 0))
                {
                    param_3 = 0xA2;
                }
            }
        }
        if (S8((uint)(param_1 + 0x7D)) != -1)
        {
            if ((param_3 == S32((uint)(param_1 + 200))) && ((iVar1 = (int)FUN_8001a068(param_2, 0x49)) != 0))
            {
                param_3 = 0x49;
            }
            if ((param_3 == S32((uint)(param_1 + 0xCC))) && ((iVar1 = (int)FUN_8001a068(param_2, 0x53)) != 0))
            {
                param_3 = 0x53;
            }
            if ((param_3 == 0x57) && ((iVar1 = (int)FUN_8001a068(param_2, 0x53)) != 0))
            {
                param_3 = 0x53;
            }
            if ((param_3 == 0x62) && ((iVar1 = (int)FUN_8001a068(param_2, 100)) != 0))
            {
                param_3 = 100;
            }
            if ((param_3 == 0x67) && ((iVar1 = (int)FUN_8001a068(param_2, 0x69)) != 0))
            {
                param_3 = 0x69;
            }
            if ((param_3 == 0x71) && ((iVar1 = (int)FUN_8001a068(param_2, 0x73)) != 0))
            {
                param_3 = 0x73;
            }
            if ((param_3 == 0x6C) && ((iVar1 = (int)FUN_8001a068(param_2, 0x6E)) != 0))
            {
                param_3 = 0x6E;
            }
        }
        if ((param_3 == 0x57) && ((iVar1 = (int)FUN_8001a068(param_2, 0x57)) == 0))
        {
            param_3 = S32((uint)(param_1 + 0xCC));
        }
        iVar1 = S32(0x80093DD0);
        if ((param_3 == 0x71) || (param_3 == 0x75))
        {
            W32((uint)(param_1 + 0xD4), 0x71u);
            W32((uint)(param_1 + 0xD0), (uint)(iVar1 + 0x78));
        }
        iVar1 = S32(0x80093DD0);
        if ((param_3 == 0x6C) || (param_3 == 0x70))
        {
            W32((uint)(param_1 + 0xD4), 0x6Cu);
            W32((uint)(param_1 + 0xD0), (uint)(iVar1 + 0x78));
        }
        bVar1 = S32((uint)(param_1 + 0xC)) != param_3;
        if (!bVar1)
        {
            iVar1 = FUN_8004c9b0(param_1);
            bVar1 = iVar1 != S32((uint)(param_1 + 200));
        }
        if (bVar1 || (S32((uint)(param_1 + 4)) == -1))
        {
            FUN_80019f00((uint)param_1, param_2, param_3);
        }
        return;
    }
}
