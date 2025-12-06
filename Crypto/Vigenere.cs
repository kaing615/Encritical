using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace Encritical.Crypto
{
    internal class Vigenere
    {
        public static string Encrypt(string plaintext, string key, bool useRemoveDiacritics = false)
        {
            if (plaintext == null) return "";
            if (string.IsNullOrWhiteSpace(key)) throw new ArgumentException("Key không được rỗng.");

            if (useRemoveDiacritics)
            {
                plaintext = RemoveDiacritics(plaintext);
                key = RemoveDiacritics(key);
            }

            var cleanedKey = CleanKey(key);
            if (cleanedKey.Length == 0) throw new ArgumentException("Key phải chứa ít nhất một chữ cái A-Z.");

            var sb = new StringBuilder(plaintext.Length);
            int keyIndex = 0;

            foreach (char ch in plaintext)
            {
                if (IsAsciiLetter(ch))
                {
                    bool isUpper = char.IsUpper(ch);
                    int p = To0BasedAlpha(ch); // 0..25
                    int k = To0BasedAlpha(cleanedKey[keyIndex % cleanedKey.Length]);
                    int c = (p + k) % 26;
                    char outCh = From0BasedAlpha(c, isUpper);
                    sb.Append(outCh);
                    keyIndex++;
                }
                else
                {
                    sb.Append(ch);
                }
            }

            return sb.ToString();
        }

        public static string Decrypt(string cipher, string key, bool useRemoveDiacritics = false)
        {
            if (cipher == null) return "";
            if (string.IsNullOrWhiteSpace(key)) throw new ArgumentException("Key không được rỗng.");

            if (useRemoveDiacritics)
            {
                cipher = RemoveDiacritics(cipher);
                key = RemoveDiacritics(key);
            }

            var cleanedKey = CleanKey(key);
            if (cleanedKey.Length == 0) throw new ArgumentException("Key phải chứa ít nhất một chữ cái A-Z.");

            var sb = new StringBuilder(cipher.Length);
            int keyIndex = 0;

            foreach (char ch in cipher)
            {
                if (IsAsciiLetter(ch))
                {
                    bool isUpper = char.IsUpper(ch);
                    int c = To0BasedAlpha(ch);
                    int k = To0BasedAlpha(cleanedKey[keyIndex % cleanedKey.Length]);
                    int p = (c - k + 26) % 26;
                    char outCh = From0BasedAlpha(p, isUpper);
                    sb.Append(outCh);
                    keyIndex++;
                }
                else
                {
                    sb.Append(ch);
                }
            }

            return sb.ToString();
        }

        public static string RemoveDiacritics(string text)
        {
            if (text == null) return null;
            var normalized = text.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (var ch in normalized)
            {
                var uc = CharUnicodeInfo.GetUnicodeCategory(ch);
                if (uc != UnicodeCategory.NonSpacingMark)
                    sb.Append(ch);
            }
            return sb.ToString().Normalize(NormalizationForm.FormC)
                     .Replace('đ', 'd').Replace('Đ', 'D');
        }

        private static string CleanKey(string key)
        {
            if (string.IsNullOrEmpty(key)) return "";
            var letters = key.Where(IsAsciiLetter).Select(c => char.ToUpperInvariant(c));
            return new string(letters.ToArray());
        }

        private static bool IsAsciiLetter(char c)
        {
            return (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z');
        }

        private static int To0BasedAlpha(char c)
        {
            if (c >= 'A' && c <= 'Z') return c - 'A';
            if (c >= 'a' && c <= 'z') return c - 'a';
            throw new ArgumentException("Không phải chữ cái ASCII.");
        }

        private static char From0BasedAlpha(int val, bool upper)
        {
            val = (val % 26 + 26) % 26;
            return (char)(val + (upper ? 'A' : 'a'));
        }
    }
}
