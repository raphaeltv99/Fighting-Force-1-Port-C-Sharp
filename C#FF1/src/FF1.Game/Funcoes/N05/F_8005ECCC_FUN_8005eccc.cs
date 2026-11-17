// PS1 0x8005ECCC  FUN_8005eccc
// Traduzido de: referencia/GAME/8005ECCC_FUN_8005eccc.c
// Reinicia o estado de loading/cena: FUN_8005ed78, PTR em 0x80094844, largura 0x280,
// loading_max_files = 0xffff, e depois limpeza de geometria/tela (FUN_80067724,
// FUN_80061448(0,0x116000), FUN_80060394(0), FUN_800645e8, 3x FUN_80063c54,
// FUN_80011ccc(-0x100,-0x100,-0x100)); no fim largura 0x4d e loading de param_1 arquivos.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8005ECCC)]
    public static void FUN_8005eccc(short param_1)
    {
        FUN_8005ed78();
        // DAT_80094844 = PTR_DAT_80093cfc (ponteiro guardado em 0x80093CFC; alvo em 0x800C0D68)
        W32(0x80094844u, U32(0x80093CFCu));
        W16(0x80093564u, 0x280u);
        W16(Enderecos.loading_max_files, 0xFFFFu);
        FUN_80067724();
        FUN_80061448(0, 0x116000u);
        FUN_80060394(0);
        FUN_800645e8();
        FUN_80063c54();
        FUN_80063c54();
        FUN_80063c54();
        FUN_80011ccc(unchecked((int)0xFFFFFF00u), unchecked((int)0xFFFFFF00u), unchecked((int)0xFFFFFF00u));
        W16(0x80093564u, 0x4Du);
        W16(Enderecos.loading_max_files, unchecked((ushort)(param_1 - 1)));
        W32(Enderecos.loading_cur_files, 0u);
    }
}
