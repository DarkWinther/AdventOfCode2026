namespace Day04.Util;

public static class Util
{
    /// <summary>
    /// Returns the minimal number of printer instructions needed to produce
    /// the supplied barcode (wildcard ‘?’ is ignored).
    /// </summary>
    public static int MinimumInstructions(ReadOnlySpan<char> barcode)
    {
        // Iterate over possible instruction lengths from 1 up to the barcode length.
        for (int len = 1; len <= barcode.Length; len++)
        {
            // Instruction sequence for this length.
            char[] instructions = new char[len];
            bool valid = true;

            // Walk through the barcode characters.
            for (int i = 0; i < barcode.Length; i++)
            {
                var c = barcode[i];

                if (c == '?')
                    continue;

                int pos = i % len;

                if (instructions[pos] == default)
                    instructions[pos] = c;
                else if (instructions[pos] != c)
                {
                    valid = false;
                    break;
                }
            }

            if (valid)
                return len;
        }

        // If no smaller length works, the barcode itself is the shortest instruction set.
        return barcode.Length;
    }
}
