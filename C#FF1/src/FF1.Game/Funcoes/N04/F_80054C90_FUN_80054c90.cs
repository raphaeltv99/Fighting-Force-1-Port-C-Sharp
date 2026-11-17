// PS1 0x80054C90  FUN_80054c90
// Traduzido de: referencia/GAME/80054C90_FUN_80054c90.c
// Decide o proximo golpe do personagem param_1 contra o alvo guardado em 0x800B43C0:
// checa estado (0x80093D68 bit 2), recarga (0x800B4404), animacoes bloqueadas (0x39/0x3B/0xD0/0xD2),
// liberdade de acao do alvo (FUN_80054B44/FUN_80054BC8), angulo/direcao (FUN_8001614C, mesa de 0x800B4350
// lida como meia-palavra sem sinal no assembly) e sorteio de recarga; escolhe a animacao
// (0x39/0xE6/0xE7/0xE8/0xD0) e atualiza os contadores de 0x800947D8/0x80093E18/0x80094798.
// Globais do cabecalho do .c: 0x80093D68 0x80093DD0 0x80093E18 0x800941A0 0x800944DC 0x80094798
// 0x800947D8 0x800B3BE8 0x800B431C 0x800B4324 0x800B4334 0x800B4340 0x800B4348 0x800B434C
// 0x800B4350 0x800B4394 0x800B43BC 0x800B43C0 0x800B43CC 0x800B4404.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80054C90)]
    public static int FUN_80054c90(int param_1)
    {
        short sVar2;
        ushort uVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        byte iVar7;
        uint uVar8;
        int iVar9;
        uint uVar10;
        uint uVar12;
        uint endereco = 0x800B4318u + (uint)(param_1 * 0x3D * 4);

        if ((S32(0x80093D68) & 4) != 0)
        {
            return 0;
        }
        iVar4 = param_1 * 0xF4;
        uVar12 = U32(0x800B3BE8u + (uint)(S16(0x800B434Cu + (uint)(param_1 * 0x7A * 2)) * 4));
        if (S32(0x80093DD0) < S32(0x800B4404u + (uint)iVar4))
        {
            return 0;
        }
        iVar5 = FUN_8004c9b0((int)endereco);
        if (iVar5 == 0x39)
        {
            return 0;
        }
        if (iVar5 == 0x3B)
        {
            return 0;
        }
        if (iVar5 == 0xD0)
        {
            return 0;
        }
        if (iVar5 == 0xD2)
        {
            return 0;
        }
        if ((iVar5 == 0xE6) && ((S32(0x800B4334u + (uint)(param_1 * 0x3D * 4)) & 0x200) == 0))
        {
            return 0;
        }
        if ((iVar5 == 0xE7) && ((S32(0x800B4334u + (uint)(param_1 * 0x3D * 4)) & 0x200) == 0))
        {
            return 0;
        }
        if ((iVar5 == 0xE8) && ((S32(0x800B4334u + (uint)(param_1 * 0x3D * 4)) & 0x200) == 0))
        {
            return 0;
        }
        iVar9 = S32(0x800B43C0u + (uint)iVar4);
        if (iVar9 == -1)
        {
            return 0;
        }
        if (S32(0x800B43BCu + (uint)iVar4) == 4)
        {
            return 0;
        }
        iVar6 = iVar9 * 0xF4;
        if (!FUN_80054b44(S32(0x800B4324u + (uint)(param_1 * 0x3D * 4))))
        {
            return 0;
        }
        iVar7 = FUN_80054bc8(S32(0x800B4324u + (uint)(iVar9 * 0x3D * 4)));
        if (iVar7 == 0)
        {
            return 0;
        }
        if (iVar7 == 2)
        {
            sVar2 = (short)FUN_8001614c(S16(0x800B4342u + (uint)iVar6), S16(0x800B434Au + (uint)iVar6),
                                        S16(0x800B4342u + (uint)iVar4), S16(0x800B434Au + (uint)iVar4));
            uVar3 = (ushort)((sVar2 - U16(0x800B4350u + (uint)(iVar9 * 0x7A * 2)) * 0x20) ^ 0x8000);
        }
        else
        {
            sVar2 = (short)FUN_8001614c(S16(0x800B4342u + (uint)iVar6), S16(0x800B434Au + (uint)iVar6),
                                        S16(0x800B4342u + (uint)iVar4), S16(0x800B434Au + (uint)iVar4));
            uVar3 = (ushort)(sVar2 - U16(0x800B4350u + (uint)(iVar9 * 0x7A * 2)) * 0x20);
        }
        if (0x6000 < (ushort)(uVar3 + 0x3000))
        {
            return 0;
        }
        sVar2 = (short)FUN_8001614c(S16(0x800B4342u + (uint)iVar4), S16(0x800B434Au + (uint)iVar4),
                                    S16(0x800B4342u + (uint)iVar6), S16(0x800B434Au + (uint)iVar6));
        if (0x6000 < (ushort)(sVar2 - U16(0x800B4350u + (uint)(param_1 * 0x7A * 2)) * 0x20 + 0x3000))
        {
            return 0;
        }
        if (0x1C0 < S32(0x800941A0))
        {
            return 0;
        }
        if (FUN_80052744(S32(0x800B43C0u + (uint)iVar4)) == 0)
        {
            return 0;
        }
        uVar8 = rand();
        if ((uint)U8((uint)(S32(0x800B43CCu + (uint)(param_1 * 0x3D * 4)) + 3)) < (uVar8 & 0xFFu))
        {
            W32(0x800B4404u + (uint)iVar4,
                 (uint)(S32(0x80093DD0) + ((0xFF - U8((uint)(S32(0x800B43CCu + (uint)(param_1 * 0x3D * 4)) + 3))) >> 5)));
            return 0;
        }
        if (iVar5 == 0x3C)
        {
            if (U32(0x800B431Cu + (uint)(param_1 * 0x3D * 4)) == 0xFFFFFFFFu)
            {
                FUN_8004c4d8((int)endereco, (int)uVar12, 0x3C);
                return 1;
            }
            return 1;
        }
        bool bVar1 = false;
        if (S32(0x800B43BCu + (uint)iVar4) == 1)
        {
            bVar1 = S32(0x800B43C0u + (uint)iVar4) != -1;
        }
        uVar10 = 0;
        bool chamarAnimacao = true;
        if (iVar7 == 1)
        {
            if (bVar1)
            {
                uVar8 = rand();
                uVar10 = (uVar8 & 1u) == 0u ? 0xE6u : 0x39u;
            }
            else
            {
                uVar10 = 0x39;
            }
        }
        else if (iVar7 == 2)
        {
            uVar10 = 0x39;
        }
        else if (iVar7 == 3)
        {
            uVar10 = 0xE7;
        }
        else if (iVar7 == 4)
        {
            if (bVar1)
            {
                uVar8 = rand();
                uVar10 = (uVar8 & 1u) == 0u ? 0xE8u : 0x39u;
            }
            else
            {
                uVar10 = 0x39;
            }
        }
        else if (iVar7 == 5)
        {
            // MIPS 0x80055024: and 0x00FFFF00; se diferente de 0xFFFF00, chama com param_1
            if ((S32(0x800B4394u + (uint)(param_1 * 0x3D * 4)) & 0xFFFF00) != 0xFFFF00)
            {
                FUN_80017e30(param_1);
            }
            uVar10 = 0xD0;
        }
        else
        {
            chamarAnimacao = false;
        }
        if (chamarAnimacao)
        {
            FUN_8004c4d8((int)endereco, (int)uVar12, (int)uVar10);
        }
        // LAB_80055058
        iVar4 = S32(0x800947D8) + 1;
        if (2 < S32(0x800947D8) + 1)
        {
            W32(0x80093E18u, (uint)(S32(0x80093E18) + 1));
            if (S32(0x800944DC) + 1 < S32(0x80093E18))
            {
                W32(0x80093E18u, (uint)(S32(0x800944DC) + 1));
            }
            W32(0x80094798u, (uint)(S32(0x80093DD0) + 100));
            iVar4 = S32(0x800947D8) + -1;
        }
        W32(0x800947D8u, (uint)iVar4);
        return 1;
    }
}
