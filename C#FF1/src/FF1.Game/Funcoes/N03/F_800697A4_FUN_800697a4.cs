// PS1 0x800697A4  FUN_800697a4
// Traduzido de: referencia/GAME/800697A4_FUN_800697a4.c
// Tela de selecao de idioma: tres sprites 8x8/8x8/8x8 da moldura (+0x14 cada) e um poligono
// de fundo (+0x18), todos na lista 0x8008D4B4. O indice vem de 0x8009ACC8[0x800AF4AA] (lh nos
// dois saltos: 8006980C e 80069820) e o passo de 0xC bytes e o mesmo no assembly (i*3*4).
// O realce do idioma escolhido (0x80093D70) alterna a paleta 0x80093BF0/0x80093BE4.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x800697A4)]
    public static void FUN_800697a4()
    {
        int iVar1;
        int iVar2;
        int iVar3;
        uint puVar4;

        FUN_80067d3c();
        FUN_80067284();
        if (S16(0x8001000Cu) + S16(0x8001000Eu) + S16(0x80010010u) != 0)
        {
            FUN_8006471c();
        }
        iVar2 = S32(0x8008D4B0u);
        iVar1 = S16(0x8009ACC8u + (uint)(S16(0x800AF4AAu) * 2));
        iVar3 = iVar1 * 0xC;
        W32(0x8008D4B0u, S32(0x8008D4B0u) + 0x14);
        SetSprt((uint)iVar2);
        W8((uint)(iVar2 + 0xC), U8(0x800A8768u + (uint)iVar3));
        W8((uint)(iVar2 + 0xD), U8(0x800A8769u + (uint)iVar3));
        W16((uint)(iVar2 + 0x10), (ushort)0x80);
        W16((uint)(iVar2 + 0x12), (ushort)0xFF);
        W16((uint)(iVar2 + 8), 0);
        W16((uint)(iVar2 + 10), (ushort)0xFFF9);
        W8((uint)(iVar2 + 4), (byte)0x80);
        W8((uint)(iVar2 + 5), (byte)0x80);
        W8((uint)(iVar2 + 6), (byte)0x80);
        FUN_80011e40(U32(0x8008D4B4u) + 4u, (uint)iVar2);
        FUN_80066a44((uint)S16(0x800A876Eu + (uint)(iVar1 * 6 * 2)), 1);
        iVar2 = S32(0x8008D4B0u);
        W32(0x8008D4B0u, S32(0x8008D4B0u) + 0x14);
        SetSprt((uint)iVar2);
        W8((uint)(iVar2 + 0xC), U8(0x800A8774u + (uint)iVar3));
        W8((uint)(iVar2 + 0xD), U8(0x800A8775u + (uint)iVar3));
        W16((uint)(iVar2 + 0x10), (ushort)0x80);
        W16((uint)(iVar2 + 0x12), (ushort)0xFF);
        W16((uint)(iVar2 + 8), (ushort)0x80);
        W16((uint)(iVar2 + 10), (ushort)0xFFF9);
        W8((uint)(iVar2 + 4), (byte)0x80);
        W8((uint)(iVar2 + 5), (byte)0x80);
        W8((uint)(iVar2 + 6), (byte)0x80);
        FUN_80011e40(U32(0x8008D4B4u) + 4u, (uint)iVar2);
        FUN_80066a44((uint)S16(0x800A877Au + (uint)(iVar1 * 6 * 2)), 1);
        iVar2 = S32(0x8008D4B0u);
        W32(0x8008D4B0u, S32(0x8008D4B0u) + 0x14);
        SetSprt((uint)iVar2);
        W8((uint)(iVar2 + 0xC), U8(0x800A8780u + (uint)iVar3));
        W8((uint)(iVar2 + 0xD), U8(0x800A8781u + (uint)iVar3));
        W16((uint)(iVar2 + 0x10), (ushort)0x40);
        W16((uint)(iVar2 + 0x12), (ushort)0xFF);
        W16((uint)(iVar2 + 8), (ushort)0x100);
        W16((uint)(iVar2 + 10), (ushort)0xFFF9);
        W8((uint)(iVar2 + 4), (byte)0x80);
        W8((uint)(iVar2 + 5), (byte)0x80);
        W8((uint)(iVar2 + 6), (byte)0x80);
        FUN_80011e40(U32(0x8008D4B4u) + 4u, (uint)iVar2);
        FUN_80066a44((uint)S16(0x800A8786u + (uint)(iVar1 * 6 * 2)), 1);
        iVar2 = S32(0x8008D4B0u);
        W32(0x8008D4B0u, S32(0x8008D4B0u) + 0x18);
        SetPolyF4((uint)iVar2);
        SetSemiTrans((uint)iVar2, 0);
        W8((uint)(iVar2 + 4), (byte)0);
        W8((uint)(iVar2 + 5), (byte)0);
        W8((uint)(iVar2 + 6), (byte)0);
        W16((uint)(iVar2 + 8), 0);
        W16((uint)(iVar2 + 10), 0);
        W16((uint)(iVar2 + 0xC), (ushort)0x140);
        W16((uint)(iVar2 + 0xE), 0);
        W16((uint)(iVar2 + 0x10), 0);
        W16((uint)(iVar2 + 0x12), (ushort)0x100);
        W16((uint)(iVar2 + 0x14), (ushort)0x140);
        W16((uint)(iVar2 + 0x16), (ushort)0x100);
        FUN_80011e40(U32(0x8008D4B4u), (uint)iVar2);
        puVar4 = 0x80093BF0u;
        if (S32(0x80093D70u) == 0)
        {
            puVar4 = 0x80093BE4u;
        }
        FUN_80062c0c(0x80093C2Cu, 0x18, 0xAFu, puVar4);
        puVar4 = 0x80093BF0u;
        if (S32(0x80093D70u) == 1)
        {
            puVar4 = 0x80093BE4u;
        }
        iVar2 = FUN_8005efb8(0x80093C34u);
        FUN_80062c0c(0x80093C34u, 0xA0 - (iVar2 >> 1), 0xAFu, puVar4);
        puVar4 = 0x80093BF0u;
        if (S32(0x80093D70u) == 2)
        {
            puVar4 = 0x80093BE4u;
        }
        FUN_80062c0c(0x80093C40u, 0xDC, 0xAFu, puVar4);
        FUN_80061adc(0x80093C48u, 0x1Eu);
        return;
    }
}
