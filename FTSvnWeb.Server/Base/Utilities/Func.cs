using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
namespace FTSvnWeb.Server.Base.Utilities
{
    public static class Func
    {
        //public static string Compress(string text, string password = "सुरक्षा")
        //{
        //    // Chuyển đổi mật khẩu thành một khóa và vector khởi tạo (IV)
        //    using (var aes = Aes.Create())
        //    {
        //        // Tạo một khóa và IV từ mật khẩu
        //        byte[] salt = new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 }; // Muối
        //        var keyGenerator = new Rfc2898DeriveBytes(password, salt, 10000, HashAlgorithmName.SHA256);
        //        aes.Key = keyGenerator.GetBytes(aes.KeySize / 8);
        //        aes.IV = keyGenerator.GetBytes(aes.BlockSize / 8);

        //        // Chuyển đổi chuỗi văn bản thành byte
        //        byte[] originalBytes = Encoding.UTF8.GetBytes(text);

        //        using (var memoryStream = new MemoryStream())
        //        {
        //            // Nén dữ liệu với Brotli
        //            using (var brotliStream = new BrotliStream(memoryStream, CompressionLevel.SmallestSize, true))
        //            {
        //                brotliStream.Write(originalBytes, 0, originalBytes.Length);
        //            }

        //            byte[] compressedBytes = memoryStream.ToArray();

        //            // Mã hóa dữ liệu đã nén với AES
        //            using (var encryptedStream = new MemoryStream())
        //            {
        //                using (var cryptoStream = new CryptoStream(encryptedStream, aes.CreateEncryptor(), CryptoStreamMode.Write))
        //                {
        //                    cryptoStream.Write(compressedBytes, 0, compressedBytes.Length);
        //                    cryptoStream.FlushFinalBlock();
        //                }

        //                // Chuyển chuỗi byte đã mã hóa thành chuỗi Base64
        //                byte[] encryptedBytes = encryptedStream.ToArray();
        //                return Convert.ToBase64String(encryptedBytes);
        //            }
        //        }
        //    }
        //}
        //public static string Decompress(string encodedText, string password = "सुरक्षा")
        //{
        //    // Chuyển đổi mật khẩu thành một khóa và vector khởi tạo (IV)
        //    using (var aes = Aes.Create())
        //    {
        //        // Tạo khóa và IV tương tự như khi mã hóa
        //        byte[] salt = new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 };
        //        var keyGenerator = new Rfc2898DeriveBytes(password, salt, 10000, HashAlgorithmName.SHA256);
        //        aes.Key = keyGenerator.GetBytes(aes.KeySize / 8);
        //        aes.IV = keyGenerator.GetBytes(aes.BlockSize / 8);

        //        // Giải mã chuỗi Base64 thành byte
        //        byte[] encryptedBytes = Convert.FromBase64String(encodedText);

        //        using (var decryptedStream = new MemoryStream())
        //        {
        //            using (var cryptoStream = new CryptoStream(decryptedStream, aes.CreateDecryptor(), CryptoStreamMode.Write))
        //            {
        //                cryptoStream.Write(encryptedBytes, 0, encryptedBytes.Length);
        //                cryptoStream.FlushFinalBlock();
        //            }

        //            byte[] compressedBytes = decryptedStream.ToArray();

        //            using (var compressedStream = new MemoryStream(compressedBytes))
        //            using (var brotliStream = new BrotliStream(compressedStream, CompressionMode.Decompress))
        //            using (var resultStream = new MemoryStream())
        //            {
        //                // Giải nén dữ liệu
        //                brotliStream.CopyTo(resultStream);

        //                // Chuyển byte đã giải nén thành chuỗi văn bản
        //                byte[] decompressedBytes = resultStream.ToArray();
        //                return Encoding.UTF8.GetString(decompressedBytes);
        //            }
        //        }
        //    }
        //}

    }
}
