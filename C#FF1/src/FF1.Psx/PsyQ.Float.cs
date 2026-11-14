namespace FF1.Psx;

public static partial class PsyQ
{
    [Ps1(0x80079AFC)]
    public static uint __addsf3(uint a, uint b) =>
        BitConverter.SingleToUInt32Bits(FloatDeBits(a) + FloatDeBits(b));

    [Ps1(0x80079CA4)]
    public static uint __divsf3(uint a, uint b) =>
        BitConverter.SingleToUInt32Bits(FloatDeBits(a) / FloatDeBits(b));

    [Ps1(0x80079DF0)]
    public static int __fixsfsi(uint a) => (int)FloatDeBits(a);

    [Ps1(0x80079EA4)]
    public static uint __floatsisf(int a) =>
        BitConverter.SingleToUInt32Bits((float)a);

    private static float FloatDeBits(uint bits) => BitConverter.UInt32BitsToSingle(bits);
}
