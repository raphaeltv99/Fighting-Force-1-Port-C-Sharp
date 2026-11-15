// PS1 0x80030FAC  FUN_80030fac
// Traduzido de: referencia/GAME/80030FAC_FUN_80030fac.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
// ram0x8008e538: global de 1 byte na RAM (0x8008E538 = KSEG0 endereço)
// register0x00000008: variável local temporária para o resultado do cálculo
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80030FAC)]
    public static int FUN_80030fac()
    {
        byte ram0x8008e538 = Mem.U8(0x8008E538);
        int register0x00000008;

        // Leitura de 1 byte do global (offset dentro da RAM)
        // O assembly em 8006D31C lê 1 byte e faz a operação
        register0x00000008 = ((ram0x8008e538 + 1) & 0xF);
        uint iVar1 = unchecked((uint)((register0x00000008 * 0x24) + -0x7FF61E70));
        Mem.Preencher(iVar1, 0, 0x24); // conferir-ignora: o C usa memset, mas usamos Mem.Preencher
        return (int)iVar1;
    }
}
