namespace MenueOrder.Application.Common;

/// <summary>Turns a 0-based customer session count into an Excel-style label: A, B, ... Z, AA, AB, ...</summary>
public static class CustomerSessionLabeler
{
    public static string Next(int existingCount)
    {
        var n = existingCount;
        var label = string.Empty;
        do
        {
            label = (char)('A' + (n % 26)) + label;
            n = (n / 26) - 1;
        } while (n >= 0);

        return label;
    }
}
