// SetGP.java — pré-script do Ghidra (modo headless).
// Define o registrador MIPS gp para o programa inteiro ANTES da análise automática.
// Sem isso, o Ghidra mostra "unaff_gp + 0x6584" em vez do nome da variável global.
// Argumento: valor de gp em hexadecimal, sem 0x. GAME.EXE = 8008D48C, FF.EXE = 800302F0.
import ghidra.app.script.GhidraScript;
import ghidra.program.model.address.AddressRange;
import ghidra.program.model.lang.Register;
import ghidra.program.model.listing.ProgramContext;
import java.math.BigInteger;

public class SetGP extends GhidraScript {
    @Override
    public void run() throws Exception {
        long gp = Long.parseLong(getScriptArgs()[0], 16);
        ProgramContext ctx = currentProgram.getProgramContext();
        Register reg = ctx.getRegister("gp");
        for (AddressRange r : currentProgram.getMemory().getAddressRanges()) {
            ctx.setValue(reg, r.getMinAddress(), r.getMaxAddress(), BigInteger.valueOf(gp));
        }
        println("GP SET 0x" + Long.toHexString(gp));
    }
}
