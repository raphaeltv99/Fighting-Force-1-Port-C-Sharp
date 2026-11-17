// PS1 0x8006BB44  test_cards
// Traduzido de: referencia/GAME/8006BB44_test_cards.c
// Maquina de estados do menu de cartao de memoria (mc_mode em 0x80093CE8): 0 inicializa
// (FUN_8006b894 + _card_info), 1 testa os quatro botoes 0x80093CB0/0x93CB4/0x93CB8/0x93CBC via
// TestEvent (=1), 3 volta a 0, 4 trata a confirmacao (0x80093CEC = 1 e 0x80093CF0 guarda o
// resultado, lb comparado com -1) e 7 apos limpeza. O 0x93CEC recebe o indice da acao e o fim dos
// caminhos de 4/7 cai em mc_mode = 3 + FUN_8006b9d0 (asm 0x8006BD7C).
// Globais: 0x80093CB0, 0x80093CB4, 0x80093CB8, 0x80093CBC, 0x80093CE8 (mc_mode), 0x80093CEC e
// 0x80093CF0.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x8006BB44)]
    public static void test_cards()
    {
        int iVar1;

        if (S32(Enderecos.mc_mode) == 0)
        {
            FUN_8006b894();
            _card_info(0);
            W32(Enderecos.mc_mode, 1u);
            return;
        }
        if (S32(Enderecos.mc_mode) == 1)
        {
            iVar1 = TestEvent(U32(0x80093CB0));
            if (iVar1 == 1)
            {
                FUN_8006b894();
                _card_load(0);
                W32(Enderecos.mc_mode, 4u);
                return;
            }
            iVar1 = TestEvent(U32(0x80093CB4));
            if (iVar1 == 1)
            {
                W32(Enderecos.mc_mode, 3u);
                W32(0x80093CEC, 3u);
                return;
            }
            iVar1 = TestEvent(U32(0x80093CB8));
            if (iVar1 == 1)
            {
                W32(Enderecos.mc_mode, 3u);
                W32(0x80093CEC, 0u);
                return;
            }
            iVar1 = TestEvent(U32(0x80093CBC));
            if (iVar1 == 1)
            {
                FUN_8006b950();
                _card_clear(0);
                FUN_8006b8dc();
                FUN_8006b894();
                _card_load(0);
                W32(Enderecos.mc_mode, 7u);
                return;
            }
            return;
        }
        if (S32(Enderecos.mc_mode) == 3)
        {
            W32(Enderecos.mc_mode, 0u);
            return;
        }
        if (S32(Enderecos.mc_mode) == 4)
        {
            iVar1 = TestEvent(U32(0x80093CB0));
            if (iVar1 != 1)
            {
                iVar1 = TestEvent(U32(0x80093CB4));
                if (iVar1 == 1)
                {
                    W32(Enderecos.mc_mode, 3u);
                    W32(0x80093CEC, 3u);
                    return;
                }
                iVar1 = TestEvent(U32(0x80093CB8));
                if (iVar1 == 1)
                {
                    W32(Enderecos.mc_mode, 3u);
                    W32(0x80093CEC, 0u);
                    return;
                }
                iVar1 = TestEvent(U32(0x80093CBC));
                if (iVar1 == 1)
                {
                    W32(Enderecos.mc_mode, 3u);
                    W32(0x80093CEC, 2u);
                    return;
                }
                return;
            }
            W32(0x80093CEC, 1u);
            if (S8(0x80093CF0) != -1)
            {
                W32(Enderecos.mc_mode, 3u);
                W32(0x80093CEC, 1u);
                return;
            }
        }
        else
        {
            if (S32(Enderecos.mc_mode) != 7)
            {
                return;
            }
            iVar1 = TestEvent(U32(0x80093CB0));
            if (iVar1 == 1)
            {
                W32(Enderecos.mc_mode, 3u);
                W32(0x80093CEC, 1u);
                W8(0x80093CF0, 0xFF);
                return;
            }
            iVar1 = TestEvent(U32(0x80093CB4));
            if (iVar1 == 1)
            {
                W32(Enderecos.mc_mode, 3u);
                W32(0x80093CEC, 3u);
                return;
            }
            iVar1 = TestEvent(U32(0x80093CB8));
            if (iVar1 == 1)
            {
                W32(Enderecos.mc_mode, 3u);
                W32(0x80093CEC, 0u);
                return;
            }
            iVar1 = TestEvent(U32(0x80093CBC));
            if (iVar1 != 1)
            {
                return;
            }
            W32(0x80093CEC, 2u);
        }
        W32(Enderecos.mc_mode, 3u);
        FUN_8006b9d0();
        return;
    }
}
