// ExportFF1.java — pós-script do Ghidra (modo headless).
// 1. Aplica nomes conhecidos (arquivos de símbolos).
// 2. Exporta um arquivo .c por função e um índice _INDEX.tsv.
//
// Argumentos: <pasta_saida> <arquivo_simbolos> [<arquivo_simbolos> ...]
//
// Formatos de linha aceitos nos arquivos de símbolos (linhas vazias e começando com # são ignoradas):
//   8006CE20=InitHeap            -> formato .hle: função de BIBLIOTECA (PsyQ) que começa exatamente no endereço
//   F 8001F468 object_damage_player  -> função do JOGO; o endereço pode estar no MEIO da função
//   D 800B4318 g_chars           -> rótulo de DADO (variável global)
//
// Colunas do _INDEX.tsv:
//   endereco  nome  tamanho_bytes  biblioteca(1/0)  chama(endereços separados por vírgula)  arquivo
import ghidra.app.decompiler.*;
import ghidra.app.script.GhidraScript;
import ghidra.program.model.address.Address;
import ghidra.program.model.listing.Data;
import ghidra.program.model.listing.Function;
import ghidra.program.model.listing.Instruction;
import ghidra.program.model.symbol.Reference;
import ghidra.program.model.symbol.SourceType;
import java.io.*;
import java.nio.file.Files;
import java.util.*;

public class ExportFF1 extends GhidraScript {
    private final Set<Long> biblioteca = new HashSet<>();

    @Override
    public void run() throws Exception {
        String[] args = getScriptArgs();
        File outDir = new File(args[0]);
        outDir.mkdirs();
        for (int i = 1; i < args.length; i++) aplicarSimbolos(new File(args[i]));

        DecompInterface di = new DecompInterface();
        di.openProgram(currentProgram);
        PrintWriter index = new PrintWriter(new OutputStreamWriter(new FileOutputStream(new File(outDir, "_INDEX.tsv")), "UTF-8"));
        index.println("endereco\tnome\ttamanho_bytes\tbiblioteca\tchama\tarquivo");
        int n = 0;
        for (Function f : currentProgram.getFunctionManager().getFunctions(true)) {
            if (monitor.isCancelled()) break;
            long ep = f.getEntryPoint().getOffset();
            String addr = String.format("%08X", ep);
            String file = addr + "_" + f.getName().replaceAll("[^A-Za-z0-9_]", "_") + ".c";
            DecompileResults r = di.decompileFunction(f, 120, monitor);
            String code = (r != null && r.decompileCompleted())
                ? r.getDecompiledFunction().getC()
                : "// DECOMPILE FAILED: " + (r == null ? "null" : r.getErrorMessage()) + "\n";
            List<String> chama = new ArrayList<>();
            for (Function c : f.getCalledFunctions(monitor)) {
                chama.add(String.format("%08X", c.getEntryPoint().getOffset()));
            }
            Collections.sort(chama);
            boolean lib = biblioteca.contains(ep);
            // variáveis globais referenciadas, com tipo e tamanho (para saber se é U8/U16/U32 no C#)
            TreeMap<Long, String> globais = new TreeMap<>();
            for (Instruction ins : currentProgram.getListing().getInstructions(f.getBody(), true)) {
                for (Reference ref : ins.getReferencesFrom()) {
                    if (!ref.getReferenceType().isData()) continue;
                    Address to = ref.getToAddress();
                    if (!to.isMemoryAddress()) continue;
                    Data d = getDataContaining(to);
                    String desc;
                    if (d == null) desc = "(sem tipo definido)";
                    else if (d.getAddress().equals(to)) desc = d.getDataType().getName() + " (" + d.getLength() + " bytes)";
                    else desc = "dentro de " + d.getDataType().getName() + " que começa em " + d.getAddress() + " (" + d.getLength() + " bytes)";
                    globais.put(to.getOffset(), desc);
                }
            }
            try (PrintWriter w = new PrintWriter(new OutputStreamWriter(new FileOutputStream(new File(outDir, file)), "UTF-8"))) {
                w.println("// PS1 0x" + addr + "  " + f.getName() + "  tamanho=" + f.getBody().getNumAddresses()
                    + (lib ? "  [BIBLIOTECA PsyQ - tratamento na FASE_7_PLATAFORMA]" : ""));
                w.println("// chama: " + (chama.isEmpty() ? "(nada)" : String.join(", ", chama)));
                w.println("// globais referenciadas: " + (globais.isEmpty() ? "(nenhuma)" : globais.size()));
                for (Map.Entry<Long, String> g : globais.entrySet()) {
                    w.println("//   0x" + String.format("%08X", g.getKey()) + "  " + g.getValue());
                }
                w.print(code);
            }
            index.println(addr + "\t" + f.getName() + "\t" + f.getBody().getNumAddresses() + "\t" + (lib ? 1 : 0)
                + "\t" + String.join(",", chama) + "\t" + file);
            n++;
        }
        index.close();
        di.dispose();
        println("EXPORTED " + n + " functions");
    }

    private void aplicarSimbolos(File arq) throws Exception {
        int ok = 0, falhas = 0;
        for (String raw : Files.readAllLines(arq.toPath())) {
            String line = raw.trim();
            if (line.isEmpty() || line.startsWith("#")) continue;
            int hash = line.indexOf('#');  // remove comentário no fim da linha
            if (hash >= 0) line = line.substring(0, hash).trim();
            try {
                if (line.contains("=")) {
                    int eq = line.indexOf('=');
                    long a = Long.parseLong(line.substring(0, eq).trim(), 16);
                    String name = line.substring(eq + 1).trim();
                    Address ad = toAddr(a);
                    Function f = getFunctionAt(ad);
                    if (f == null) { disassemble(ad); f = createFunction(ad, name); }
                    if (f != null) {
                        biblioteca.add(a);
                        if (!name.startsWith("FUN_")) f.setName(name, SourceType.USER_DEFINED);
                        ok++;
                    } else { println("NAO FOI POSSIVEL CRIAR FUNCAO EM " + line); falhas++; }
                } else {
                    String[] p = line.split("\\s+");
                    Address ad = toAddr(Long.parseLong(p[1], 16));
                    if (p[0].equals("F")) {
                        Function f = getFunctionContaining(ad);
                        if (f != null) { f.setName(p[2], SourceType.USER_DEFINED); ok++; }
                        else { println("SEM FUNCAO EM " + p[1] + " (" + p[2] + ")"); falhas++; }
                    } else if (p[0].equals("D")) {
                        createLabel(ad, p[2], true, SourceType.USER_DEFINED);
                        ok++;
                    }
                }
            } catch (Exception e) {
                println("FALHA NA LINHA '" + line + "': " + e.getMessage());
                falhas++;
            }
        }
        println("SIMBOLOS " + arq.getName() + ": aplicados=" + ok + " falhas=" + falhas);
    }
}
