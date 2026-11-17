// PS1 0x8005A8F4  FUN_8005a8f4
// Traduzido de: referencia/GAME/8005A8F4_FUN_8005a8f4.c
// Desenha cada slot de personagem (0xF4 bytes a partir de g_chars = 0x800B4318), chamando o
// tratador por FUN_8001aef4 quando ele existe (ou depois de FUN_80019f00 deixar um tratador).
// O C indexa com int* (puVar2[10] = +0x28 etc. e puVar2 + 0xd = +0x34), entao aqui os offsets
// sao em bytes sobre 0x800B4318 + iVar1. Globais: 0x80081720 (tabela de modelos),
// 0x80082490 (arg de FUN_80067b8c), 0x8008D490/0x8008D492 (lidos com lh), 0x8008D4A4/
// 0x8008D4A8/0x8008D4AC (origem da camera), 0x800940B0 (quantidade), 0x800990D8 (altura por
// modelo), 0x800B3BE8 (ponteiro do tratador por id), 0x800B4318 (g_chars), 0x800B431C
// (tratador), 0x800B4328/0x800B4338/0x800B4340/0x800B4344/0x800B4348 (posicao/rotacao),
// 0x800B434C (id), 0x800B4350 (angulo), 0x800B440C/0x800B4410/0x800B4440/0x800B4444 (so no
// cabecalho do C), 0x800BA210 (buffer de rotacoes de 0x7e words por personagem).
// A expressao do angulo e a do C: *(short *)(puVar2 + 0xe) * -0x200000 >> 0x10, ou seja
// negar e deslocar ((x * -0x200000) = -(x << 21)).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005A8F4)]
    public static void FUN_8005a8f4()
    {
        int iVar1 = 0;   // offset do slot: puVar2 += 0x3d int = 0xF4 bytes
        int iVar3 = 0;

        FUN_80011d20();
        FUN_800101cc(S16(0x8008D492u));
        FUN_8001033c(S16(0x8008D490u));
        if (0 < S32(0x800940B0u))
        {
            do
            {
                short id = S16(0x800B434Cu + (uint)iVar1);
                int uVar1 = S32(0x800B3BE8u + (uint)(id * 4));
                W16(0x800B4350u + (uint)iVar1, 0x200);
                if (S32(0x800B431Cu + (uint)iVar1) != -1)
                {
                    FUN_8001aef4(iVar3);
                }
                else
                {
                    FUN_80019f00(0x800B4318u + (uint)iVar1, uVar1, 0x45);
                    if (S32(0x800B431Cu + (uint)iVar1) != -1)
                    {
                        FUN_8001aef4(iVar3);
                    }
                }
                FUN_80010040();
                FUN_800100c4(S32(0x800B4340u + (uint)iVar1) - S32(0x8008D4A4u),
                             (S32(0x800B4344u + (uint)iVar1) + S32(0x800990D8u + (uint)(id * 4))) -
                             S32(0x8008D4A8u),
                             S32(0x800B4348u + (uint)iVar1) - S32(0x8008D4ACu));
                FUN_8001033c((((-S16(0x800B4350u + (uint)iVar1)) << 0x15) >> 0x10) + 0x8000);
                FUN_800100c4(0, S32(0x800B4328u + (uint)iVar1), S32(0x800B4338u + (uint)iVar1));
                // C: puVar2[8] e puVar2[0xb] na conta da altura (byte 0x20 e 0x2C)
                // C: &DAT_800ba210 + iVar3 * 0x7e (indice de undefined4: 0x7e * 4 = 0x1F8 bytes)
                FUN_8001060c(U32(0x80081720u + (uint)(id * 4)), 0x800BA210u + (uint)(iVar3 * 0x1F8));
                iVar3 = iVar3 + 1;
                FUN_80010028();
                FUN_80010040();
                FUN_800100c4(S32(0x800B4340u + (uint)iVar1) - S32(0x8008D4A4u),
                             -S32(0x8008D4A8u),
                             S32(0x800B4348u + (uint)iVar1) - S32(0x8008D4ACu));
                FUN_800101cc(0x8000);
                FUN_8001033c(((int)S16(0x800B4350u + (uint)iVar1) << 0x15) >> 0x10);
                FUN_80067b8c(U32(0x80082490u), 0, 0);
                iVar1 = iVar1 + 0xF4;
                FUN_80010028();
            } while (iVar3 < S32(0x800940B0u));
        }
        return;
    }
}
