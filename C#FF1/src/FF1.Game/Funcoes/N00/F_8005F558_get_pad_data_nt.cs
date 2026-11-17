// PS1 0x8005F558  get_pad_data_nt
// Traduzido de: referencia/GAME/8005F558_get_pad_data_nt.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005F558)]
    public static uint get_pad_data_nt(int param_1)
    {
        uint uVar1;
        uint uVar2;

        uVar1 = U32(0x80093A10);
        uVar2 = 0;
        // Operador vírgula reescrito mantendo a ordem e o curto-circuito (doc 03, 7.2).
        bool bateu = param_1 == S32(Enderecos.pad_ids);
        if (!bateu)
        {
            uVar2 = 0;
            uVar1 = U32(0x80093A14);
            bateu = param_1 == S32(0x8009428C);
        }
        if (bateu)
        {
            uVar2 = uVar1 & 0xFFFFu;
            W8(0x80094114, (byte)(uVar1 >> 0x10));
        }
        return uVar2;
    }
}
