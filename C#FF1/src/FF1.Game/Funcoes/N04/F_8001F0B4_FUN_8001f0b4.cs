// PS1 0x8001F0B4  FUN_8001f0b4
// Traduzido de: referencia/GAME/8001F0B4_FUN_8001f0b4.c
// Colisao de um projetil com as entidades da cena (0x800B89F0): se a entidade for 0x248/0x249 e
// FUN_800163f4 medir menos de 0xC0, dispara o som 0x85, o efeito FUN_80031c50 e um novo objeto
// FUN_800167c4 (0x20F) com a posicao do impacto; a entidade passa a 0x37.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8001F0B4)]
    public static void FUN_8001f0b4(uint param_1, uint param_2)
    {
        using var quadro = new Quadro(0x48);   // locais em +2 (local_2e) e +0xA (local_26)
        FUN_8001b9f4((int)param_1, (int)param_2, quadro.Endereco);
        uint piVar6 = 0x800B89F0u;
        int iVar4 = 0;
        if (0 < S32(0x8009403Cu))
        {
            uint puVar5 = 0x800B8A00u;
            do
            {
                if (unchecked(U32(piVar6) - 0x248u) < 2u)
                {
                    int iVar3 = FUN_800163f4(S16(quadro.Endereco + 2), S16(quadro.Endereco + 0xA),
                                             S16(puVar5 - 5 * 2), S16(puVar5 - 1 * 2));
                    if (iVar3 < 0xC0)
                    {
                        FUN_80056670(0x85, 0xFF, 0x1800);
                        FUN_80031c50(0x37E, U32(puVar5 - 6 * 2), U32(puVar5 - 4 * 2), U32(puVar5 - 2 * 2));
                        W32(0x800941A8u, 8);
                        iVar4 = FUN_800167c4(0x20F, (int)U32(puVar5 - 6 * 2), (int)U32(puVar5 - 4 * 2),
                                             (int)U32(puVar5 - 2 * 2), 0);
                        W16(0x8009A3E0u + (uint)(iVar4 * 0x12 * 2), 0x40);
                        W16(0x8009A3E8u + (uint)(iVar4 * 0x24), 0x20);
                        ushort uVar1 = 0x8000;
                        if (S32(piVar6) == 0x248)
                        {
                            uVar1 = 0xC000;
                        }
                        W16(puVar5, uVar1);
                        uint uVar2 = (uint)rand();
                        uint alvo = 0x8009A3D8u + (uint)(iVar4 * 0x12 * 2);
                        W16(alvo, (ushort)(S16(alvo) - 0x1000 + (uVar2 & 0x1FFFu)));
                        W32(piVar6, 0x37);
                        return;
                    }
                }
                iVar4 = iVar4 + 1;
                puVar5 = puVar5 + 0x12 * 2;
                piVar6 = piVar6 + 9 * 4;
            } while (iVar4 < S32(0x8009403Cu));
        }
    }
}
