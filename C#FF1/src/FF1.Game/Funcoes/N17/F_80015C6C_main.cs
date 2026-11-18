// PS1 0x80015C6C  main
// Traduzido de: referencia/GAME/80015C6C_main.c
// Rascunho gerado por ferramentas/traduzir.py; revisado conforme docs/05_TRADUTOR.md.
namespace FF1.Game;

public static partial class Jogo
{
    [Ps1(0x80015C6C)]
    public static void main()
    {
        using var quadro = new Quadro(48);   // moldura MIPS; chamadas aninhadas usam buffers locais
        int iVar1;
        int iVar2;
        uint savedS0;
        uint savedS1;
        uint savedS2;
        uint savedS3;
        uint savedS4;
        uint savedS5;

        __main();
        FUN_8006a50c();
        memset(0x8009E858u, 0, 0x414);
        FUN_8003ee4c();
        FUN_8003ef78();
        FUN_80046854();
        FUN_8005748c();
        FUN_80064684();
        FUN_80018e50();
        FUN_80069554();
        find_player_pads();
        savedS0 = Cpu.R[Cpu.S0];
        savedS1 = Cpu.R[Cpu.S1];
        savedS2 = Cpu.R[Cpu.S2];
        savedS3 = Cpu.R[Cpu.S3];
        savedS4 = Cpu.R[Cpu.S4];
        savedS5 = Cpu.R[Cpu.S5];

        // conferir-ignora: controle setjmp LAB_80015cec LAB_80015ed4 LAB_80016074 LAB_80015ff0 LAB_8001607c LAB_800160c8
        // O try/catch reproduz setjmp(0x80094298); os rótulos viraram os dois laços e transições estruturadas.
        // O controle não chama setjmp em C#, mas preserva as 12 words que ele grava na RAM.
        bool executarSetjmp = true;
        while (true)
        {
            if (executarSetjmp)
            {
                // Só os saltos normais para LAB_80015CEC executam setjmp novamente.
                // longjmp retoma em 0x80015CFC e deixa o buffer já salvo intacto.
                W32(0x80094298, 0x80015CFCu);
                W32(0x8009429C, Cpu.R[Cpu.SP]);
                W32(0x800942A0, Cpu.R[Cpu.FP]);
                W32(0x800942A4, savedS0);
                W32(0x800942A8, savedS1);
                W32(0x800942AC, savedS2);
                W32(0x800942B0, savedS3);
                W32(0x800942B4, savedS4);
                W32(0x800942B8, savedS5);
                W32(0x800942BC, Cpu.R[Cpu.S6]);
                W32(0x800942C0, Cpu.R[Cpu.S7]);
                W32(0x800942C4, Cpu.R[Cpu.GP]);
                executarSetjmp = false;
            }
            try
            {
                FUN_80056ecc();
                W32(0x800941A8, 0u);
                FUN_8005ed78();
                iVar1 = (int)FUN_8004fbcc();
                if (iVar1 != 0)
                {
                    if (S32(0x80093D18) == 0)
                    {
                        trap(0x1C00u);
                    }
                    if ((S32(0x80093D18) == -1) && ((uint)(S32(0x8008D83C) + 1) == 0x80000000u))
                    {
                        trap(0x1800u);
                    }
                    W32(0x80093D1C, S32(0x8008D83C));
                    W32(0x800940B0, 2u);
                    if (S32(0x800816DC + (uint)(S32(0x8008D83C) * 0x14)) == -1)
                    {
                        W32(0x800940B0, 1u);
                    }
                    iVar1 = S32(0x8008D83C) * 0x14;
                    W32(0x80093D5C, U32(0x800816D0 + (uint)iVar1));
                    W32(Enderecos.g_level, S32(0x800816D4 + (uint)iVar1));
                    W16(0x800B434C, (ushort)U32(0x800816D8 + (uint)iVar1));
                    W16(0x800B4440, (ushort)U32(0x800816DC + (uint)iVar1));
                    W32(0x8008D83C, (S32(0x8008D83C) + 1) % S32(0x80093D18));
                }
                if ((S32(Enderecos.g_level) == 0) && (S32(0x80093D1C) == -1))
                {
                    do_cutscene(0);
                }

                savedS2 = 0xCu;
                savedS5 = 0x10u;
                savedS4 = 0x11u;
                savedS1 = 0x16u;
                savedS3 = 0x12u;

                bool reiniciar = false;
                while (!reiniciar)
                {
                    if (S32(Enderecos.g_level) == 0x19)
                    {
                        do_cutscene(6);
                        do_cutscene(7);
                        executarSetjmp = true;
                        reiniciar = true;
                        continue;
                    }

                    iVar1 = (int)FUN_80014a34();
                    savedS0 = (uint)iVar1;
                    W32(0x800941A8, 0u);
                    FUN_8005ed78();
                    if (iVar1 == 2)
                    {
                        int nivel = S32(Enderecos.g_level);
                        if (nivel == 5)
                        {
                            do_cutscene(1);
                            W32(Enderecos.g_level, 6u);
                        }
                        else if (nivel == 6)
                        {
                            if (S8(0x80093DE0) == 0)
                            {
                                W32(Enderecos.g_level, 0xAu);
                            }
                            if (S8(0x80093DE0) == 1)
                            {
                                W32(Enderecos.g_level, 8u);
                            }
                            if (S8(0x80093DE0) == 2)
                            {
                                W32(Enderecos.g_level, 7u);
                            }
                        }
                        else if ((nivel == 7) || (nivel == 9) || (nivel == 0xB))
                        {
                            W32(Enderecos.g_level, 0xCu);
                        }
                        else if (nivel == 0xE)
                        {
                            iVar2 = S8(0x80093DE0) == 0 ? 0xF : 0x13;
                            W32(Enderecos.g_level, iVar2);
                        }
                        else if (nivel == 0xF)
                        {
                            W32(Enderecos.g_level, 0x14u);
                        }
                        else if (nivel == 0x10)
                        {
                            W32(Enderecos.g_level, 0x15u);
                        }
                        else if ((nivel == 0x11) || (nivel == 0x12))
                        {
                            do_cutscene(nivel == 0x11 ? 5 : 4);
                            W32(Enderecos.g_level, 0x16u);
                        }
                        else if (nivel == 0x13)
                        {
                            W32(Enderecos.g_level, 0x10u);
                        }
                        else if (nivel == 0x14)
                        {
                            do_cutscene(3);
                            W32(Enderecos.g_level, 0x11u);
                        }
                        else if (nivel == 0x15)
                        {
                            do_cutscene(2);
                            W32(Enderecos.g_level, 0x12u);
                        }
                        else if (nivel == 0x18)
                        {
                            do_cutscene(6);
                            do_cutscene(7);
                            FUN_8006ab80(S32(0x80094030), S32(0x80094034));
                            W32(Enderecos.g_level, 0x19u);
                            W32(0x80093D3C, 0u);
                            FUN_80068d68();
                            executarSetjmp = true;
                            reiniciar = true;
                            continue;
                        }
                        else
                        {
                            W32(Enderecos.g_level, nivel + 1);
                        }

                        nivel = S32(Enderecos.g_level);
                        if ((nivel == 5) || ((uint)(nivel - 7) < 2u) || (nivel == 0xA) ||
                            (nivel == 0xE) || (nivel == 0x16))
                        {
                            W32(0x80093D3C, 0u);
                            FUN_80068d68();
                        }
                    }

                    if (iVar1 == 4)
                    {
                        if (S32(0x80093D4C) == 0x149)
                        {
                            FUN_8006ab80(S32(0x80094030), S32(0x80094034));
                            executarSetjmp = true;
                            reiniciar = true;
                            continue;
                        }
                        reset_game_vars();
                        W32(0x80093D50, S32(0x80093D50) - S32(0x800940B0));
                        continue;
                    }
                    if (iVar1 == 1)
                    {
                        executarSetjmp = true;
                        reiniciar = true;
                    }
                }
            }
            catch (SaltoLongoException e) when (e.Buffer == 0x80094298)
            {
                // O retorno do setjmp é ignorado no original; recomeça no topo do laço.
            }
        }
    }
}
