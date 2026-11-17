// PS1 0x8002F59C  FUN_8002f59c
// Traduzido de: referencia/GAME/8002F59C_FUN_8002f59c.c
// Atualiza a velocidade vertical (word +0x04) do objeto param_1 conforme o angulo 0x4000 (+0x10):
// se o short +0x18 for 0x4000 subtrai short*0x10000 e, se cair abaixo de -0x40000000, sorteia
// subida ((rand & 0x1FFF) + 0x4000) << 16; senao soma short*0x10000 e, se passar de 0x40000000,
// sorteia queda (-0x4000 - (rand & 0x1FFF)) << 16. No sorteio tambem troca *param_1 por um dos 16
// shorts de 0x8008E518 (lh com sinal), grava (rand & 0x3F) + 0x80 no short +0x18, atualiza a
// entrada da tabela 0x8009EC70 (FUN_8003b77c) e decrementa 0x8009479C. Termina sempre em
// FUN_80029afc(puVar4, param_1).
// Globais com os nomes do C: u_NOPQRTSROTQSNPTR_8008e518 (= 0x8008E518), DAT_8009479c,
//   DAT_8009ec70, DAT_8009ec84 (registro+0x14), DAT_8009ec88 (passo 0x18), DAT_8009ec9c.
//   puVar4 + 0xc (passo de 0xC shorts = 0x18 bytes), puVar4 + 10 (0xA shorts) = registro + 0x14
//   e puVar4[6] = registro + 0xC.
//   // C: goto LAB_8002f6e0 (0x8002F6E0) para a chamada final de FUN_80029afc.
// Limites do C: `-0x40000001 < iVar3` e `iVar3 < 0x40000001` (MIPS slt com 0xC0000000/0x40000000);
//   no C# viraram iVar3 < -0x40000000 e 0x40000000 < iVar3 (mesmo conjunto de valores).
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002F59C)]
    public static void FUN_8002f59c(int param_1)
    {
        uint p = unchecked((uint)param_1);
        uint puVar4 = 0x8009EC70u;
        int iVar3 = 0;
        int limite = S32(0x8009479Cu);
        if (0 < limite)
        {
            do
            {
                iVar3++;
                if (S32(puVar4 + 0x14u) == param_1) break;
                puVar4 += 0x18u;
            } while (iVar3 < limite);
        }

        bool sorteou = false;
        if (S16(p + 0x10u) == 0x4000)
        {
            iVar3 = unchecked(S32(p + 4u) + S16(p + 0x18u) * -0x10000);
            W32(p + 4u, unchecked((uint)iVar3));
            if (iVar3 < -0x40000000)
            {
                uint uVar2 = rand();
                W32(p + 4u, unchecked(((uVar2 & 0x1FFFu) + 0x4000u) * 0x10000u));
                sorteou = true;
            }
        }
        else
        {
            iVar3 = unchecked(S16(p + 0x18u) * 0x10000 + S32(p + 4u));
            W32(p + 4u, unchecked((uint)iVar3));
            if (0x40000000 < iVar3)
            {
                uint uVar2 = rand();
                W32(p + 4u, unchecked((uint)(unchecked(-0x4000 - (int)(uVar2 & 0x1FFFu)) * 0x10000)));
                sorteou = true;
            }
        }

        if (sorteou)
        {
            uint uVar2 = rand();
            W32(p, unchecked((uint)S16(0x8008E518u + (uVar2 & 0xFu) * 2u)));
            uint uVar1 = rand();
            W16(p + 0x18u, unchecked((ushort)((uVar1 & 0x3Fu) + 0x80u)));
            FUN_8003b77c(unchecked((int)puVar4), unchecked((int)U32(p)));
            W32(0x8009479Cu, unchecked(U32(0x8009479Cu) - 1u));
        }

        FUN_80029afc(puVar4, param_1);
    }
}
