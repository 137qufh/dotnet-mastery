namespace DotNetMastery.Chapter01;

public static class InvariantFormat
{
    // scaled / 10^fractionDigits. fractionDigits is 0..8.
    // Decimal point is '.'. Groups of three in the integer part use ',' when requested.
    // The sign is ASCII '-'. fractionDigits 0 omits the decimal point.
    public static string FormatScaled(long scaled, int fractionDigits, bool groupThousands)
    {
        throw new NotImplementedException();
    }
}
