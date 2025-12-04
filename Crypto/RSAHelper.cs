using System;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;

namespace Encritical.Crypto
{
    public class RSAKeyPair
    {
        public BigInteger PublicE { get; set; }
        public BigInteger PrivateD { get; set; }
        public BigInteger N { get; set; }
    }

    public static class RSAHelper
    {
        public static RSAKeyPair GenerateKeyPair(int bits = 512)
        {
            using (var rsa = RSA.Create(bits))
            {
                var param = rsa.ExportParameters(true);
                BigInteger n = new BigInteger(AddLeadingZero(param.Modulus), isUnsigned: true, isBigEndian: true);
                BigInteger e = new BigInteger(AddLeadingZero(param.Exponent), isUnsigned: true, isBigEndian: true);
                BigInteger d = new BigInteger(AddLeadingZero(param.D), isUnsigned: true, isBigEndian: true);

                return new RSAKeyPair { PublicE = e, PrivateD = d, N = n };
            }
        }

        public static string EncryptStringToBase64(string plaintext, BigInteger e, BigInteger n)
        {
            if (string.IsNullOrEmpty(plaintext)) return "";
            var bytes = Encoding.UTF8.GetBytes(plaintext);
            var m = new BigInteger(AddLeadingZero(bytes), isUnsigned: true, isBigEndian: true);
            var c = BigInteger.ModPow(m, e, n);
            var cb = c.ToByteArray(isUnsigned: true, isBigEndian: true);
            return Convert.ToBase64String(cb);
        }

        public static string DecryptFromBase64(string base64, BigInteger d, BigInteger n)
        {
            if (string.IsNullOrEmpty(base64)) return "";
            var cb = Convert.FromBase64String(base64);
            var c = new BigInteger(AddLeadingZero(cb), isUnsigned: true, isBigEndian: true);
            var m = BigInteger.ModPow(c, d, n);
            var mb = m.ToByteArray(isUnsigned: true, isBigEndian: true);
            return Encoding.UTF8.GetString(mb);
        }

        private static byte[] AddLeadingZero(byte[] arr)
        {
            if (arr == null) return new byte[] { 0 };
            if (arr.Length == 0) return new byte[] { 0 };
            if (arr[0] == 0) return arr;
            var outb = new byte[arr.Length + 1];
            outb[0] = 0;
            Buffer.BlockCopy(arr, 0, outb, 1, arr.Length);
            return outb;
        }
    }
}
