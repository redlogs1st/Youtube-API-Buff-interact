using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace YoutubeAPI_CommentLike.Extensions
{
    public static class EncryptionHelper
    {
        private static readonly byte[] Key = [0xF5, 0xBB, 0x7F, 0xE9, 0xB6, 0x16, 0x1A, 0x42, 0x6F, 0xA9, 0xAF, 0xE8, 0xC0, 0xE0, 0xC8, 0x85]; // 16 byte key for AES-128
        private static readonly byte[] IV = [0xBB, 0xF5, 0x7F, 0xE9, 0xB6, 0x16, 0x1A, 0x42, 0x6F, 0xA9, 0xAF, 0xE8, 0xC0, 0xE0, 0xC8, 0x85]; // 16 byte IV

        public static byte[] EncryptStringToBytes_Aes(string plainText)
        {
            if (string.IsNullOrEmpty(plainText))
                throw new ArgumentNullException(nameof(plainText));

            using Aes aesAlg = Aes.Create();
            aesAlg.Key = Key;
            aesAlg.IV = IV;
            aesAlg.Padding = PaddingMode.PKCS7; // Ensure padding is set

            var encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

            // Convert plainText to byte array
            byte[] plainTextBytes = Encoding.UTF8.GetBytes(plainText);

            // Encrypt plainTextBytes and return the encrypted byte array
            return encryptor.TransformFinalBlock(plainTextBytes, 0, plainTextBytes.Length);
        }

        public static string DecryptStringFromBytes_Aes(byte[] cipherText)
        {
            if (cipherText == null || cipherText.Length <= 0)
                return string.Empty;
            try
            {
                using Aes aesAlg = Aes.Create();
                aesAlg.Key = Key;
                aesAlg.IV = IV;
                aesAlg.Padding = PaddingMode.PKCS7; // Ensure padding is set

                var decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                // Decrypt cipherText and return the result as a string
                byte[] decryptedBytes = decryptor.TransformFinalBlock(cipherText, 0, cipherText.Length);
                return Encoding.UTF8.GetString(decryptedBytes);
            }
            catch { return string.Empty; }
        }
    }
}