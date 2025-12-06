using System;
using System.Linq;

namespace Encritical
{
    public static class Caesar
    {
        public static string Encrypt(string input, int shift)
        {
            if (input is null)
                return string.Empty;

            shift = Normalize(shift);
            return Transform(input, shift);
        }
        public static string Decrypt(string input, int shift)
        {
            if (input is null)
                return string.Empty;

            shift = Normalize(26 - shift);
            return Transform(input, shift);
        }
        private static string Transform(string text, int shift)
        {
            return new string(text.Select(c => ShiftChar(c, shift)).ToArray());
        }
        private static char ShiftChar(char c, int shift)
        {
            if (char.IsUpper(c))
                return (char)(((c - 'A' + shift) % 26) + 'A');

            if (char.IsLower(c))
                return (char)(((c - 'a' + shift) % 26) + 'a');

            return c;
        }

        private static int Normalize(int shift)
        {
            shift %= 26;
            if (shift < 0) shift += 26;
            return shift;
        }
    }
}
