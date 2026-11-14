using FF1.Runtime;

namespace FF1.Psx;

public static partial class PsyQ
{
    public static void SpuInit() => Despacho.Chamar(0x8007676C);

    public static int SpuInitMalloc(int param_1, uint param_2) =>
        unchecked((int)Despacho.Chamar(0x800774D0, unchecked((uint)param_1), param_2));

    public static uint SpuMalloc(uint param_1) => Despacho.Chamar(0x80077524, param_1);

    public static void SpuSetCommonAttr(uint param_1) => Despacho.Chamar(0x80078E98, param_1);

    public static void SpuSetVoiceAttr(uint param_1) => Despacho.Chamar(0x8007922C, param_1);

    public static void SpuSetKey(int param_1, uint param_2) =>
        Despacho.Chamar(0x80078AD0, unchecked((uint)param_1), param_2);

    public static void SpuSetKeyOnWithAttr(uint param_1) => Despacho.Chamar(0x80078CD4, param_1);

    public static int SpuSetReverb(int param_1) =>
        unchecked((int)Despacho.Chamar(0x80077AEC, unchecked((uint)param_1)));

    public static int SpuSetReverbModeParam(uint param_1) =>
        unchecked((int)Despacho.Chamar(0x80077CC8, param_1));

    public static void SpuSetReverbVoice(uint param_1, uint param_2) =>
        Despacho.Chamar(0x800786F8, param_1, param_2);

    public static int SpuReserveReverbWorkArea(int param_1) =>
        unchecked((int)Despacho.Chamar(0x800786A8, unchecked((uint)param_1)));

    public static void SpuSetTransferMode(int param_1) =>
        Despacho.Chamar(0x80078DBC, unchecked((uint)param_1));

    public static int SpuSetTransferStartAddr(int param_1) =>
        unchecked((int)Despacho.Chamar(0x80078D68, unchecked((uint)param_1)));

    public static uint SpuWrite(uint param_1, uint param_2) =>
        Despacho.Chamar(0x80078D08, param_1, param_2);

    public static int SpuIsTransferCompleted(int param_1) =>
        unchecked((int)Despacho.Chamar(0x80078DF0, unchecked((uint)param_1)));
}
