// PS1 0x8001B9F4  FUN_8001b9f4
// Traduzido de: referencia/GAME/8001B9F4_FUN_8001b9f4.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// Quadro(48): locais em sp+0x10/0x14/0x18 (addiu a3,sp,16 em 0x8001BB7C; addiu sp,sp,-48).
// goto LAB_8001bb60 / LAB_8001bb80 (saltos para dentro de bloco) viram as flags vai60/pula614f4.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001B9F4)]
    public static void FUN_8001b9f4(int param_1, int param_2, uint param_3)   // param_3: int*
    {
        using var quadro = new Quadro(48);   // locais com endereço: local_20 +0x10, local_1c +0x14, local_18 +0x18
        uint uVar1 = 0u;   // caminhos que pulam FUN_800614f4 não usam estes valores (C os deixa indefinidos)
        uint uVar2 = 0u;
        uint uVar3 = 0u;
        bool vai60 = false;   // LAB_8001bb60
        bool pula614f4 = false;   // LAB_8001bb80

        param_1 = param_1 * 0x1F8;
        FUN_80010040();
        FUN_80011d20();
        FUN_8001033c(-((int)S16(0x8008D490)));
        FUN_800101cc(-((int)S16(0x8008D492)));
        if (param_2 == 2)
        {
            FUN_800100c4(0, -0xC0000, 0);
            uVar1 = U32(0x800BA228 + (uint)param_1);
            uVar2 = U32(0x800BA22C + (uint)param_1);
            uVar3 = U32(0x800BA230 + (uint)param_1);
        }
        else if (param_2 == 3)
        {
            uVar1 = 0u;
            vai60 = true;
        }
        else if (param_2 == 4)
        {
            uVar1 = U32(0x800BA294 + (uint)param_1);
            uVar2 = U32(0x800BA298 + (uint)param_1);
            uVar3 = U32(0x800BA29C + (uint)param_1);
        }
        else if (param_2 == 5)
        {
            uVar1 = U32(0x800BA2A0 + (uint)param_1);
            uVar2 = U32(0x800BA2A4 + (uint)param_1);
            uVar3 = U32(0x800BA2A8 + (uint)param_1);
        }
        else if (param_2 == 6)
        {
            uVar1 = U32(0x800BA2AC + (uint)param_1);
            uVar2 = U32(0x800BA2B0 + (uint)param_1);
            uVar3 = U32(0x800BA2B4 + (uint)param_1);
        }
        else if (param_2 == 7)
        {
            uVar1 = U32(0x800BA2B8 + (uint)param_1);
            uVar2 = U32(0x800BA2BC + (uint)param_1);
            uVar3 = U32(0x800BA2C0 + (uint)param_1);
        }
        else if (param_2 == 8)
        {
            uVar1 = U32(0x800BA2C4 + (uint)param_1);
            uVar2 = U32(0x800BA2C8 + (uint)param_1);
            uVar3 = U32(0x800BA2CC + (uint)param_1);
        }
        else if (param_2 == 9)
        {
            uVar1 = U32(0x800BA2D0 + (uint)param_1);
            uVar2 = U32(0x800BA2D4 + (uint)param_1);
            uVar3 = U32(0x800BA2D8 + (uint)param_1);
        }
        else
        {
            if (param_2 != 1)
            {
                uVar1 = 0xFFE00000u;
                if (param_2 != 0xB)
                {
                    pula614f4 = true;
                }
                else
                {
                    vai60 = true;
                }
            }
            else
            {
                uVar1 = U32(0x800BA2DC + (uint)param_1);
                uVar2 = U32(0x800BA2E0 + (uint)param_1);
                uVar3 = U32(0x800BA2E4 + (uint)param_1);
            }
        }
        if (vai60)
        {
            // LAB_8001bb60
            FUN_800100c4((int)uVar1, -0xC0000, 0);
            uVar1 = U32(0x800BA248 + (uint)param_1);
            uVar2 = U32(0x800BA24C + (uint)param_1);
            uVar3 = U32(0x800BA250 + (uint)param_1);
        }
        if (!pula614f4)
        {
            FUN_800614f4(uVar1, uVar2, uVar3, quadro.Endereco + 0x10);
        }
        // LAB_8001bb80
        W32(param_3, S32(0x8008D4A4) + S32(quadro.Endereco + 0x10));
        W32(param_3 + 1 * 4, S32(0x8008D4A8) + S32(quadro.Endereco + 0x14));
        W32(param_3 + 2 * 4, S32(0x8008D4AC) + S32(quadro.Endereco + 0x18));
        FUN_80010028();
        return;
    }
}
