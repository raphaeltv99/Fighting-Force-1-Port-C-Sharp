// PS1 0x8001F230  FUN_8001f230
// Traduzido de: referencia/GAME/8001F230_FUN_8001f230.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001F230)]
    public static void FUN_8001f230(int param_1, uint param_2, int param_3)
    {
        short sVar1;
        ushort uVar2;
        int iVar3;
        int iVar4;
        uint uVar5;
        int iVar6 = 0;   // o C sempre atribui antes de ler; o 0 só satisfaz o C# (goto trocado por bool)
        uint puVar7;   // uint*
        bool vai304;     // substitui os goto para dentro de bloco (LAB_8001f304 e LAB_8001f2f8)

        iVar4 = (int)(param_2 * 0xF4u);
        if (7u < param_2)
        {
            return;
        }
        if (param_3 < 1)
        {
            iVar6 = -param_3;
            puVar7 = 0u;
            goto LAB_8001f340;
        }
        puVar7 = Enderecos.g_chars + (uint)((param_1 * 0x3D) * 4);   // &g_chars + param_1 * 0x3d: g_chars é undefined4 (0xF4 bytes por personagem)
        // C: no ramo param_1 < 2, "if ((int)param_2 < 2) goto LAB_8001f304;" (que fica no else) e, no else,
        // "goto LAB_8001f2f8;" (que fica no if). Goto para dentro de bloco não existe em C#: vai304 escolhe
        // qual dos dois rótulos roda depois do if/else (doc 03).
        if (param_1 < 2)
        {
            vai304 = ((int)param_2) < 2;
            if (!vai304)
            {
                iVar6 = (int)(((uint)(U8((((U32(0x800B43D0 + (uint)((param_1 * 0x3D) * 4))) * 8u) + (U32(0x800B43CC + (uint)((param_1 * 0x3D) * 4)))) + 5u))) * (uint)(((1 - S8(Enderecos.g_difficulty)) * 0x80) + 0x100));
            }
        }
        else
        {
            vai304 = !(((int)param_2) < 2);
            if (!vai304)
            {
                iVar6 = (int)(((uint)(U8((((U32(0x800B43D0 + (uint)((param_1 * 0x3D) * 4))) * 8u) + (U32(0x800B43CC + (uint)((param_1 * 0x3D) * 4)))) + 5u))) * (uint)(((1 - S8(Enderecos.g_difficulty)) * -0x80) + 0x100));
            }
        }
        if (vai304)
        {
            // LAB_8001f304:
            uVar5 = (uint)(U8((((U32(0x800B43D0 + (uint)((param_1 * 0x3D) * 4))) * 8u) + (U32(0x800B43CC + (uint)((param_1 * 0x3D) * 4)))) + 5u));
        }
        else
        {
            // LAB_8001f2f8:
            uVar5 = (uint)(iVar6 >> 8);
        }
        iVar6 = (int)((uint)param_3 * uVar5);
        if (((int)uVar5) < 1)
        {
            iVar6 = param_3;
        }
        iVar6 = iVar6 >> 8;
    LAB_8001f340:
        iVar6 = ((int)((uint)iVar6 * ((uint)(U8((((U32(0x800B43D0 + (param_2 * 0x3Du) * 4)) * 8u) + (U32(0x800B43CC + (param_2 * 0x3Du) * 4))) + 7u))))) >> 8;
        if (iVar6 < 1)
        {
            iVar6 = 1;
        }
        if (puVar7 != 0u)
        {
            W8(puVar7 + 29 * 4, (sbyte)param_2);
        }
        sVar1 = (short)(U16(0x800B4362 + (param_2 * 0x7Au) * 2));
        W8(0x800B4399 + (uint)iVar4, (sbyte)param_1);
        iVar3 = S32(0x80093D5C);
        W16(0x800B4362 + (param_2 * 0x7Au) * 2, sVar1 + ((short)iVar6));
        // C: if ((...) && (uVar2 = A, A = (short)((uint)uVar2 - iVar6), (int)(((uint)uVar2 - iVar6) * 0x10000) < 0))
        // { A = 0; } com A = (&DAT_800b435a)[param_2 * 0x7a]. Operador vírgula sem else: if aninhados.
        if (((iVar3 == 2) || (1 < ((int)param_2))) || ((S32(0x80093D68) & 1) == 0))
        {
            uVar2 = U16(0x800B435A + (param_2 * 0x7Au) * 2);
            W16(0x800B435A + (param_2 * 0x7Au) * 2, (short)((uint)uVar2 - (uint)iVar6));
            if (((int)(((uint)uVar2 - (uint)iVar6) * 0x10000u)) < 0)
            {
                W16(0x800B435A + (param_2 * 0x7Au) * 2, (ushort)0);
            }
        }
        if (((sbyte)(U8(0x800B4392 + (uint)iVar4))) != -1)
        {
            W8(0x800B4390 + (uint)(((sbyte)(U8(0x800B4392 + (uint)iVar4))) * 0xF4), (byte)0xFF);
            W8(0x800B4392 + (uint)iVar4, (byte)0xFF);
        }
        return;
    }
}
