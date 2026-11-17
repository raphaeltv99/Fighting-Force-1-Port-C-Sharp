// PS1 0x8002A640  FUN_8002a640
// Traduzido de: referencia/GAME/8002A640_FUN_8002a640.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// O C chama FUN_80010f94(iVar1,iVar1) com dois argumentos, mas a funcao le tres registradores
// (a0, a1 e a2). No desmonte (8002A790-8002A7A8) a2 recebe iVar1 e os dois `addu` copiam a2 para
// a0 e a1, sem recarregar a2: os tres parametros valem iVar1.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8002A640)]
    public static void FUN_8002a640(int param_1)
    {
        int iVar1;

        if ((S32(Enderecos.g_level) != 0x12) || (-0x1AD00001 < (S32((uint)(param_1 + 4)))))
        {
            FUN_80010040();
            FUN_800100c4(0, 0x2000000, 0);
            FUN_8001033c((int)(S16((uint)(param_1 + 0x10))));
            FUN_800104a0(-((int)(S16((uint)(param_1 + 0x14)))));
            FUN_800101cc((int)(S16((uint)(param_1 + 0x12))));
            iVar1 = (-(S32((uint)(param_1 + 8)))) >> 0x12;
            if (0x40 < iVar1)
            {
                iVar1 = 0x40;
            }
            FUN_800100c4(0, ((short)(U16(0x800802D0 + ((U32(0x80093DD0) & 0xFFu) * 8u) * 2))) * iVar1, 0);
            FUN_80010b18((uint)S32(0x80081C74), 0u, 0);
            FUN_800100c4(0, 0x100000, 0);
            FUN_8001033c((int)((U32(0x80093DD0) & 0xFFFFu) << 0xC));
            FUN_80010b18((uint)S32(0x80081FF0), 0u, 0);
            FUN_80010028();
            if (S32(Enderecos.g_level) != 0x12)
            {
                FUN_80010040();
                FUN_8001033c((int)(S16((uint)(param_1 + 0x10))));
                FUN_800100c4(0, (int)(U32((uint)(param_1 + 8))), -0x1400000);
                iVar1 = ((S32((uint)(param_1 + 8))) >> 0xE) + 0x4000;
                FUN_80010f94(iVar1, iVar1, iVar1);
                FUN_80010b18((uint)S32(0x80082428), 0u, 0);
                FUN_80010028();
            }
        }
        return;
    }
}
