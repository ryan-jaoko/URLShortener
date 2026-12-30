namespace url_shortener.base62;

public static class Base62
{
    private const string Alphabet = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";

    public static string Encode(ulong value)
    {
        if (value == 0) return Alphabet[0].ToString();

        Span<char> buffer = stackalloc char[11]; // max ulong in base62 is 11 chars
        int index = buffer.Length;

        while (value > 0)
        {
            buffer[--index] = Alphabet[(int)(value % 62)];
            value /= 62;
        }

        return new string(buffer[index..]);
    }

    public static ulong DecodeUInt64(ReadOnlySpan<char> encoded)
    {
        if (encoded.IsEmpty) throw new FormatException("Base62 input cannot be empty.");

        ulong value = 0;
        foreach (char c in encoded)
        {
            int digit = Alphabet.IndexOf(c);
            if (digit < 0) throw new FormatException($"Invalid Base62 character '{c}'.");
            value = checked(value * 62 + (ulong)digit);
        }

        return value;
    }
}