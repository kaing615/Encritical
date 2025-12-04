using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Encritical.Crypto
{
    public static class Playfair
    {
        public static char[,] BuildMatrix(string key)
        {
            key = (key ?? "").ToUpper().Replace("J", "I");
            var seen = new HashSet<char>();
            var list = new List<char>();

            foreach (var ch in key)
            {
                if (ch < 'A' || ch > 'Z') continue;
                if (ch == 'J') continue;
                if (seen.Add(ch)) list.Add(ch);
            }

            for (char c = 'A'; c <= 'Z'; c++)
            {
                if (c == 'J') continue;
                if (!seen.Contains(c)) list.Add(c);
            }

            var matrix = new char[5, 5];
            for (int i = 0; i < 25; i++)
            {
                matrix[i / 5, i % 5] = list[i];
            }
            return matrix;
        }

        public static List<string> SplitToDigraphs(string text)
        {
            if (text == null) return null;
            text = Regex.Replace(text.ToUpper(), "[^A-Z]", "");
            text = text.Replace("J", "I");

            var res = new List<string>();
            for (int i = 0; i < text.Length; i++)
            {
                char a = text[i];
                char b = (i + 1 < text.Length) ? text[i + 1] : '\0';
                if (b == '\0')
                {
                    res.Add($"{a}X");
                }
                else if (a == b)
                {
                    res.Add($"{a}X");
                }
                else
                {
                    res.Add($"{a}{b}");
                    i++; 
                }
            }
            return res;
        }

        private static (int r, int c) Pos(char[,] m, char ch)
        {
            for (int r = 0; r < 5; r++)
                for (int c = 0; c < 5; c++)
                    if (m[r, c] == ch) return (r, c);
            return (-1, -1);
        }

        public static string Encrypt(string plaintext, string key)
        {
            var matrix = BuildMatrix(key);
            var digraphs = SplitToDigraphs(plaintext);
            var outp = new List<char>();

            foreach (var dg in digraphs)
            {
                var a = dg[0]; var b = dg[1];
                var pa = Pos(matrix, a);
                var pb = Pos(matrix, b);

                if (pa.r == pb.r)
                {
                    outp.Add(matrix[pa.r, (pa.c + 1) % 5]);
                    outp.Add(matrix[pb.r, (pb.c + 1) % 5]);
                }
                else if (pa.c == pb.c) 
                {
                    outp.Add(matrix[(pa.r + 1) % 5, pa.c]);
                    outp.Add(matrix[(pb.r + 1) % 5, pb.c]);
                }
                else
                {
                    outp.Add(matrix[pa.r, pb.c]);
                    outp.Add(matrix[pb.r, pa.c]);
                }
            }
            return new string(outp.ToArray());
        }

        public static string Decrypt(string cipher, string key)
        {
            var matrix = BuildMatrix(key);
            cipher = Regex.Replace((cipher ?? "").ToUpper(), "[^A-Z]", "");
            cipher = cipher.Replace("J", "I");
            var outp = new List<char>();
            for (int i = 0; i < cipher.Length; i += 2)
            {
                char a = cipher[i], b = cipher[i + 1];
                var pa = Pos(matrix, a);
                var pb = Pos(matrix, b);

                if (pa.r == pb.r)
                {
                    outp.Add(matrix[pa.r, (pa.c + 4) % 5]);
                    outp.Add(matrix[pb.r, (pb.c + 4) % 5]);
                }
                else if (pa.c == pb.c)
                {
                    outp.Add(matrix[(pa.r + 4) % 5, pa.c]);
                    outp.Add(matrix[(pb.r + 4) % 5, pb.c]);
                }
                else
                {
                    outp.Add(matrix[pa.r, pb.c]);
                    outp.Add(matrix[pb.r, pa.c]);
                }
            }
            return new string(outp.ToArray());
        }
    }
}
