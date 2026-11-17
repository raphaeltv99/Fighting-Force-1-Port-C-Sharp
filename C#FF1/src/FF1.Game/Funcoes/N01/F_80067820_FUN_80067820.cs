// PS1 0x80067820  FUN_80067820
// Traduzido de: referencia/GAME/80067820_FUN_80067820.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80067820)]
    public static void FUN_80067820()
    {
        using var quadro = new Quadro(40);   // frame inteiro: auStack_18 em +0x10 (a1) e local_10 em +0x18 (a2)
        int iVar1;
        int iVar2;
        int iVar3;

        // O C testa "CdControlB(1,...), (local_10[0] & 0x40) == 0" dentro do if (operador virgula):
        // a chamada vem primeiro e o teste usa o estado devolvido em local_10 (+0x8).
        if (S32(Enderecos.current_track) != -1)
        {
            CdControlB((byte)1, quadro.Endereco + 0x10, quadro.Endereco + 0x18);
            if ((U8(quadro.Endereco + 0x18) & 0x40) == 0)
            {
                CdControlB((byte)0x11, quadro.Endereco + 0x10, quadro.Endereco + 0x18);
                iVar1 = (U8(quadro.Endereco + 0x18) & 0xF) + ((((int)(((uint)U8(quadro.Endereco + 0x18)) << 0x18)) >> 0x1C) * 0xA);
                if ((iVar1 != (iVar3 = S32(Enderecos.current_track)) + -1) && (iVar1 != S32(Enderecos.current_track)))
                {
                    // O C perde os argumentos da chamada, mas na desmontagem a0 = DAT_80093BB0
                    // (lw a0,0x6724(gp), o mesmo valor do teste) e a1 = current_track (indice ja em a1).
                    if ((iVar2 = S32(0x80093BB0)) == 0)
                    {
                        FUN_80067724();
                    }
                    else
                    {
                        FUN_80067670(iVar2, iVar3);
                    }
                }
            }
        }
        return;
    }
}
