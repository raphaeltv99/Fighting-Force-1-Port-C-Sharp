// Endereços de variáveis globais com nome conhecido (linhas "D" de ferramentas/simbolos_jogo.txt).
// No C do Ghidra elas aparecem pelo nome (ex.: "g_level") em vez de DAT_xxxxxxxx.
// Use SEMPRE com a função de leitura/escrita do tamanho certo: S32(Enderecos.g_level).
// Copie para: src/FF1.Game/Enderecos.cs.  Ao acrescentar um nome em simbolos_jogo.txt, acrescente aqui também.
namespace FF1.Game;

public static class Enderecos
{
    public const uint g_chars = 0x800B4318;            // personagens, 0xF4 bytes cada
    public const uint g_weapons = 0x8009A3C8;          // armas/objetos, 0x24 bytes cada
    public const uint g_level = 0x80093D58;            // fase atual (u32)
    public const uint g_difficulty = 0x80093D74;       // 0 fácil, 1 normal, 2 difícil (u8)
    public const uint g_attract_mode = 0x80093D08;     // != 0 no modo demonstração
    public const uint pad_ids = 0x80094288;
    public const uint pad1 = 0x80094748;
    public const uint pad2 = 0x80094770;
    public const uint analog_x = 0x800945D4;
    public const uint analog_y = 0x800945F8;
    public const uint loading_max_files = 0x80093566;
    public const uint loading_cur_files = 0x80093E0C;
    public const uint current_track = 0x80093BAC;
    public const uint tex_files = 0x800BBE38;
    public const uint front_guidance_idx = 0x80093C14;
    public const uint mc_mode = 0x80093CE8;
    public const uint njpad = 0x8009400C;
    public const uint gorouaud_greyed = 0x8008B9D4;
    public const uint txt_chooseselback = 0x80094698;
    public const uint txt_pressstart = 0x80092444;
    public const uint load2_str_file = 0x800265C4;
    public const uint show_card_msg = 0x8009D50C;
    public const uint txt_memcard_msgs = 0x80092450;
    // Na área do heap (o Ghidra não rotula, mas o código pode usá-los como números):
    public const uint load2_status = 0x800CDC84;
    public const uint load2_max_sectors = 0x800CDC88;
    public const uint load2_cur_sectors = 0x800CDC8C;
    public const uint load2_card_check = 0x800CDDAA;
    public const uint load2_file_memory = 0x800C7FA4;
    public const uint load2_image_count = 0x800C7FA8;
}
