using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Tokens;
using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;
//using System.Linq.Dynamic.Core.Tokenizer;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Main.Utilities
{
    [Obfuscation(Exclude = false, ApplyToMembers = true)]
    [DebuggerStepThrough]
    [DebuggerNonUserCode]
    public class FtsvnTenant
    {
        public string Api { get; set; } = string.Empty;
        public string Client { get; set; } = string.Empty;
        public string Secret { get; set; } = string.Empty;
        public string JwtSecurityKey { get; set; } = string.Empty;
    }
    [Obfuscation(Exclude = false, ApplyToMembers = true)]
    [DebuggerStepThrough]
    [DebuggerNonUserCode]
    public class JwtTokenOption
    {
        public string? issuer { get; set; } = string.Empty;
        public string? audience { get; set; } = string.Empty;
        public int expiryMinute { get; set; } = 0;
        public string? JwtSecret { get; set; } = string.Empty;
        public IEnumerable<Claim>? claims { get; set; }
    }
    [Obfuscation(Exclude = false, ApplyToMembers = true)]
    [DebuggerStepThrough]
    [DebuggerNonUserCode]
    public class JsonWebKeySetRetriever : IConfigurationRetriever<JsonWebKeySet>
    {
        public Task<JsonWebKeySet> GetConfigurationAsync(string address, IDocumentRetriever retriever, CancellationToken cancel)
        {
            // Dùng HttpDocumentRetriever có sẵn để lấy string từ URL
            return retriever.GetDocumentAsync(address, cancel).ContinueWith(t =>
                JsonWebKeySet.Create(t.Result), cancel);
        }
    }

    /* DebuggerStepThrough: Chống debug, chống đi từng dòng (F11), chống tối ưu hóa code tại hàm này */
    /* DebuggerNonUserCode: Chống debug, biến thành code hệ thống trong trình gỡ lỗi */
    /* Obfuscation Exclude = false nghĩa là KHÔNG LOẠI TRỪ -> Bắt buộc phải làm rối Class này! */
    [Obfuscation(Exclude = false, ApplyToMembers = true)]
    [DebuggerStepThrough]
    [DebuggerNonUserCode]
    public static class FtsvnCrypto
    {
        private static readonly byte[] Image = new byte[] { 239, 171, 183, 239, 170, 142, 239, 171, 191, 239, 171, 154, 239, 170, 130, 239, 171, 184, 239, 171, 177 };
        private static readonly byte[] ImgApp = new byte[] { 105, 123, 124, 121, 97, 98, 96, 109, 102, 79, 62, 61, 60 };

        [Obfuscation(Exclude = false, ApplyToMembers = true)]
        [DebuggerStepThrough]
        [DebuggerNonUserCode]
        public static void IgnoreDebugCheck()
        {
            // Chỉ kích hoạt cơ chế tự sát khi ứng dụng đã đóng gói Release gửi cho khách
        #if !DEBUG
            if (Debugger.IsAttached)
            {
                // Phát hiện có kẻ đang debug/dò mã -> Khai tử ứng dụng ngay lập tức
                Environment.Exit(1); 
            }
        #endif
        }

        /// <summary>
        /// Hàm mã hóa của web cũ. RijndaelManaged sắp bị hủy bỏ và không dùng được nữa
        /// </summary>
        /// <param name="plainText"></param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        public static string Encrypt(string plainText)
        {
            
            string passPhrase = "Pas5pr@se"; // can be any string
            string saltValue = "s@1tValue"; // can be any string
            string hashAlgorithm = "SHA1"; // can be "MD5"
            int passwordIterations = 2; // can be any number
            string initVector = "@1B2c3D4e5F6g7H8"; // must be 16 bytes
            int keySize = 256;
            byte[] initVectorBytes = Encoding.ASCII.GetBytes(initVector);
            byte[] saltValueBytes = Encoding.ASCII.GetBytes(saltValue);
            byte[] plainTextBytes = Encoding.UTF8.GetBytes(plainText);
            PasswordDeriveBytes password = new PasswordDeriveBytes(passPhrase, saltValueBytes, hashAlgorithm, passwordIterations);
            #pragma warning disable SYSLIB0022
            byte[] keyBytes = password.GetBytes(keySize / 8);
            RijndaelManaged symmetricKey = new RijndaelManaged();
            #pragma warning restore SYSLIB0022
            symmetricKey.Mode = CipherMode.CBC;
            ICryptoTransform encryptor = symmetricKey.CreateEncryptor(keyBytes, initVectorBytes);
            MemoryStream memoryStream = new MemoryStream();
            CryptoStream cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write);
            cryptoStream.Write(plainTextBytes, 0, plainTextBytes.Length);
            cryptoStream.FlushFinalBlock();
            byte[] cipherTextBytes = memoryStream.ToArray();
            memoryStream.Close();
            cryptoStream.Close();
            string cipherText = Convert.ToBase64String(cipherTextBytes);
            return cipherText;
            
        }

        /// <summary>
        /// Hàm giải mã của web cũ. RijndaelManaged sắp bị hủy bỏ và không dùng được nữa
        /// </summary>
        /// <param name="cipherText"></param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        public static string Decrypt(string cipherText)
        {
            if (cipherText != null)
            {
                if (cipherText.Length == 0)
                {
                    return "";
                }
            }
            try
            {
                string passPhrase = "Pas5pr@se"; // can be any string
                string saltValue = "s@1tValue"; // can be any string
                string hashAlgorithm = "SHA1"; // can be "MD5"
                int passwordIterations = 2; // can be any number
                string initVector = "@1B2c3D4e5F6g7H8"; // must be 16 bytes
                int keySize = 256;
                byte[] initVectorBytes = Encoding.ASCII.GetBytes(initVector);
                byte[] saltValueBytes = Encoding.ASCII.GetBytes(saltValue);
                byte[] cipherTextBytes = Convert.FromBase64String(cipherText ?? string.Empty);
                PasswordDeriveBytes password = new PasswordDeriveBytes(passPhrase, saltValueBytes, hashAlgorithm, passwordIterations);
                #pragma warning disable SYSLIB0022
                byte[] keyBytes = password.GetBytes(keySize / 8);
                RijndaelManaged symmetricKey = new RijndaelManaged();
                #pragma warning restore SYSLIB0022
                symmetricKey.Mode = CipherMode.CBC;
                ICryptoTransform decryptor = symmetricKey.CreateDecryptor(keyBytes, initVectorBytes);
                MemoryStream memoryStream = new MemoryStream(cipherTextBytes);
                CryptoStream cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read);
                byte[] plainTextBytes = new byte[cipherTextBytes.Length];

                int decryptedByteCount = 0;
                int bytesRead;
                while ((bytesRead = cryptoStream.Read(plainTextBytes, decryptedByteCount, plainTextBytes.Length - decryptedByteCount)) > 0)
                {
                    decryptedByteCount += bytesRead;
                }

                memoryStream.Close();
                cryptoStream.Close();
                string plainText = Encoding.UTF8.GetString(plainTextBytes, 0, decryptedByteCount);
                return plainText;

            }
            catch (Exception)
            {
                return string.Empty;
            }
        }


        [DebuggerStepThrough]
        [DebuggerNonUserCode]
        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        private static byte[] ToXor(byte[] bytes)
        {
            byte[] resultBytes = new byte[bytes.Length];
            for (int i = 0; i < bytes.Length; i++)
            {
                resultBytes[i] = (byte)(bytes[i] ^ DateTime.MaxValue.Year);
            }
            return resultBytes;
        }
        [DebuggerStepThrough]
        [DebuggerNonUserCode]
        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        private static byte[] FromXor(byte[] bytes)
        {
            byte[] resultBytes = new byte[bytes.Length];
            for (int i = 0; i < bytes.Length; i++)
            {
                resultBytes[i] = (byte)(bytes[i] ^ DateTime.MaxValue.Year);
            }
            return resultBytes;
        }
        /* MethodImpl cấm trình biên dịch thay đổi cấu trúc code này  */
        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        public static byte[] EncryptRfc2898(byte[] dataToEncrypt, string? p = null)
        {
            IgnoreDebugCheck();
            p = string.IsNullOrEmpty(p) ? System.Text.Encoding.UTF8.GetString(FromXor(Image)) : p;
            // Tạo một khóa và vector khởi tạo (IV) từ mật khẩu
            using (var aes = Aes.Create())
            {
                int keyLength = aes.KeySize / 8;   // AES-256 cần 32 bytes
                int ivLength = aes.BlockSize / 8;   // AES-256 cần 16 bytes
                int totalLength = keyLength + ivLength; // Tổng cộng cần sinh ra 48 bytes
                // Muối (salt) phải được giữ bí mật và không thay đổi
                byte[] salt = new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 };
                var keyGenerator = Rfc2898DeriveBytes.Pbkdf2(p.ToString(), salt, 10000, HashAlgorithmName.SHA256, totalLength);
                aes.Key = keyGenerator[..keyLength];
                aes.IV = keyGenerator[keyLength..totalLength];

                // Mã hóa dữ liệu đã nén với AES
                using (var encryptedStream = new MemoryStream())
                {
                    using (var cryptoStream = new CryptoStream(encryptedStream, aes.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cryptoStream.Write(dataToEncrypt, 0, dataToEncrypt.Length);
                        cryptoStream.FlushFinalBlock();
                    }

                    return encryptedStream.ToArray();
                }
            }
        }
        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        public static byte[] DecryptRfc2898(string encodedText, string? p = null)
        {
            IgnoreDebugCheck();

            p = string.IsNullOrEmpty(p) ? System.Text.Encoding.UTF8.GetString(FromXor(Image)) : p;
            // Giải mã chuỗi Base64 thành byte
            byte[] encryptedBytes = Convert.FromBase64String(encodedText);

            // Chuyển đổi mật khẩu thành một khóa và vector khởi tạo (IV)
            using (var aes = Aes.Create())
            {
                int keyLength = aes.KeySize / 8;   // AES-256 cần 32 bytes
                int ivLength = aes.BlockSize / 8;   // AES-256 cần 16 bytes
                int totalLength = keyLength + ivLength; // Tổng cộng cần sinh ra 48 bytes
                // Tạo khóa và IV tương tự như khi mã hóa
                byte[] salt = new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 };
                byte[] keyGenerator = Rfc2898DeriveBytes.Pbkdf2(p.ToString(), salt, 10000, HashAlgorithmName.SHA256, totalLength);
                aes.Key = keyGenerator[..keyLength];
                aes.IV = keyGenerator[keyLength..totalLength];

                using (var decryptedStream = new MemoryStream())
                {
                    using (var cryptoStream = new CryptoStream(decryptedStream, aes.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cryptoStream.Write(encryptedBytes, 0, encryptedBytes.Length);
                        cryptoStream.FlushFinalBlock();
                    }

                    return decryptedStream.ToArray();
                }
            }
        }
        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        public static void Ectf(FtsvnTenant tenant, string outputFilePath, string? k = null)
        {
            IgnoreDebugCheck();

            k = string.IsNullOrEmpty(k) ? System.Text.Encoding.UTF8.GetString(FromXor(Image)) : k;
            // 1. Biến nội dung thực tế (Mã KH, Secret Key) thành chuỗi JSON
            string jsonString = JsonSerializer.Serialize(tenant);

            // 2. Tạo Salt và IV ngẫu nhiên
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            byte[] iv = RandomNumberGenerator.GetBytes(16);

            // 3. Đúc khóa AES từ chuỗi chìa khóa masterKey bằng Pbkdf2, Cần lấy 32 bytes Key cho mã hóa AES-256
            byte[] aesKey = Rfc2898DeriveBytes.Pbkdf2(k, salt, 32131, HashAlgorithmName.SHA256, 32);
            byte[] encryptedBytes;

            // 4. Tiến hành mã hóa AES toàn bộ chuỗi nội dung JSON
            using (Aes aes = Aes.Create())
            {
                aes.Key = aesKey;
                aes.IV = iv;

                using (var memoryStream = new MemoryStream())
                {
                    using (var cryptoStream = new CryptoStream(memoryStream, aes.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        byte[] jsonBytes = Encoding.UTF8.GetBytes(jsonString);
                        cryptoStream.Write(jsonBytes, 0, jsonBytes.Length);
                        cryptoStream.FlushFinalBlock();
                    }
                    encryptedBytes = memoryStream.ToArray();
                }
            }

            // 5. Ghi cấu trúc nhị phân vào file nhị phân thô
            using (var fileStream = new FileStream(outputFilePath, FileMode.Create, FileAccess.Write))
            {
                fileStream.WriteByte((byte)salt.Length); // 1 byte lưu độ dài Salt
                fileStream.Write(salt, 0, salt.Length);  // Các byte chứa Salt
                fileStream.Write(iv, 0, iv.Length);      // 16 byte chứa IV
                fileStream.Write(encryptedBytes, 0, encryptedBytes.Length); // Toàn bộ nội dung đã mã hóa
            }
            // 2. KHÓA FILE: Ép file thành file Ẩn, file Hệ thống và Chỉ đọc
            try
            {
                // Lấy các thuộc tính hiện tại của file (nếu có) để tránh ghi đè làm mất cấu hình cũ
                FileAttributes attributes = File.GetAttributes(outputFilePath);

                // Thêm các thuộc tính: Hidden (Ẩn), System (Hệ thống), ReadOnly (Chỉ đọc)
                attributes |= FileAttributes.Hidden;
                attributes |= FileAttributes.System;
                attributes |= FileAttributes.ReadOnly;

                // Áp dụng bộ thuộc tính mới vào file
                File.SetAttributes(outputFilePath, attributes);
            }
            catch
            {
                // Xử lý lỗi nếu không đủ quyền phân quyền file (ví dụ dính quyền Admin Windows)
            }
        }
        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        public static FtsvnTenant Dcff(string filePath, string? p = null)
        {
            IgnoreDebugCheck();

            p = string.IsNullOrEmpty(p) ? System.Text.Encoding.UTF8.GetString(FromXor(Image)) : p;

            if (!File.Exists(filePath))
                throw new FileNotFoundException("Không tìm thấy file mã hóa bảo mật!");

            // 1. Đọc toàn bộ mảng byte thô từ file lên
            byte[] fileBytes = File.ReadAllBytes(filePath);

            // 2. Bóc tách cấu trúc file nhị phân lấy Salt và IV ra trước
            int saltLength = fileBytes[0]; // Byte đầu tiên là độ dài salt

            byte[] salt = new byte[saltLength];
            Array.Copy(fileBytes, 1, salt, 0, saltLength);

            byte[] iv = new byte[16]; // IV mặc định luôn là 16 bytes
            Array.Copy(fileBytes, 1 + saltLength, iv, 0, 16);

            // Trích xuất phần nội dung mã hóa nằm ở khúc đuôi file
            int headerLength = 1 + saltLength + 16;
            int encryptedContentLength = fileBytes.Length - headerLength;
            byte[] encryptedBytes = new byte[encryptedContentLength];
            Array.Copy(fileBytes, headerLength, encryptedBytes, 0, encryptedContentLength);

            // 3. Tái tạo lại đúng khóa AES bằng chìa khóa masterKey thông qua Pbkdf2
            byte[] aesKey = Rfc2898DeriveBytes.Pbkdf2(p, salt, 32131, HashAlgorithmName.SHA256, 32);

            // 4. Giải mã AES để lấy lại chuỗi JSON văn bản thuần túy
            string jsonString = "";
            using (Aes aes = Aes.Create())
            {
                aes.Key = aesKey;
                aes.IV = iv;

                using (var decryptedStream = new MemoryStream())
                {
                    using (var cryptoStream = new CryptoStream(decryptedStream, aes.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cryptoStream.Write(encryptedBytes, 0, encryptedBytes.Length);
                        cryptoStream.FlushFinalBlock();
                    }

                    jsonString = Encoding.UTF8.GetString(decryptedStream.ToArray());
                }
            }

            // 5. Ép chuỗi JSON ngược về Object C# chứa dữ liệu gốc của bạn
            return JsonSerializer.Deserialize<FtsvnTenant>(jsonString) ?? new FtsvnTenant();
        }

        [DebuggerStepThrough]
        [DebuggerNonUserCode]
        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        public static string ToHash265ASCII(string key)
        {
            IgnoreDebugCheck();
            string? hashstr = string.Empty;
            byte[] bytes = Encoding.ASCII.GetBytes(key.ToCharArray());
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] sha = sha256Hash.ComputeHash(bytes);
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < sha.Length; i++)
                {
                    builder.Append(sha[i].ToString("x2"));
                }
                hashstr = builder.ToString();
            }
            return hashstr;
        }

        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        public static string ToHash512UTF8(string rawData)
        {
            IgnoreDebugCheck();
            using (SHA512 sha512Hash = SHA512.Create())
            {
                byte[] bytes = sha512Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString(); // Trả về chuỗi dài đúng 128 ký tự
            }
        }

        [DebuggerStepThrough]
        [DebuggerNonUserCode]
        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        public static string ToSignature(string timestamp, string nonce, string token, string deviceId, string bodyJson)
        {
            // 1. Kiểm tra các tham số bắt buộc cố định xem có thằng nào trống không
            if (string.IsNullOrEmpty(timestamp) || string.IsNullOrEmpty(nonce) || string.IsNullOrEmpty(deviceId))
            {
                return string.Empty; // Trả về chuỗi rỗng nếu thiếu tham số đầu vào
            }

            // 2. CHỐNG REPLAY ATTACK: Request quá hạn 5 phút (300 giây) thì hủy
            var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            if (long.TryParse(timestamp, out long reqTime))
            {
                if (Math.Abs(now - reqTime) > 300)
                {
                    return string.Empty; // Quá hạn thời gian cũng trả về rỗng để bên ngoài so sánh dính lệch ngay
                }
            }

            // 3. XỬ LÝ TOKEN & BODY: Nếu phía Dart gửi lên null hoặc rỗng, ép về chuỗi rỗng "" để đồng bộ băm
            string activeToken = token ?? string.Empty;
            string activeBody = bodyJson ?? string.Empty;

            // 5. DỰNG LẠI CHUỖI THÔ THEO ĐÚNG THỨ TỰ ĐỒNG BỘ
            string serverRawData = $"{timestamp}{nonce}{activeToken}{deviceId}{activeBody}";

            // 6. TIẾN HÀNH BĂM HMAC-SHA256
            using (var hmac = new HMACSHA256(FromXor(ImgApp)))
            {
                byte[] hashBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(serverRawData));
                string serverSignature = Convert.ToBase64String(hashBytes);

                return serverSignature; // TRẢ VỀ STRING CHUẨN ĐÉT KHÔNG LỆCH ĐI ĐÂU ĐƯỢC
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        public static string SignatureWeb(string secret)
        {
            string targetTime = DateTime.UtcNow.ToString("yyyyMMddHHmm");
            using var sha256 = SHA256.Create();
            byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes($"{ToHash265ASCII(secret)}_{targetTime}"));
            return Convert.ToBase64String(hashBytes);
        }

        [DebuggerStepThrough]
        [DebuggerNonUserCode]
        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        public static bool VerifyWeb(string clientToken, string secret, int allowedSkewMinutes = 1, int allowedFutureSkewMinutes = 1)
        {
            if (string.IsNullOrEmpty(clientToken) || string.IsNullOrEmpty(secret))
                return false;

            try
            {
                using var sha256 = SHA256.Create();

                // Lặp từ phút hiện tại lùi về quá khứ theo số phút cấu hình
                for (int i = -allowedFutureSkewMinutes; i <= allowedSkewMinutes; i++)
                {
                    // Trừ dần từng phút: 0 (hiện tại), 1 (phút trước), 2 (phút trước nữa)...
                    string targetTime = DateTime.UtcNow.AddMinutes(-i).ToString("yyyyMMddHHmm");

                    // Tính mã băm tương ứng
                    byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes($"{ToHash265ASCII(secret)}_{targetTime}"));
                    string computedToken = Convert.ToBase64String(hashBytes);

                    // Chỉ cần khớp bất kỳ phút nào trong khoảng cho phép -> Hợp lệ luôn!
                    if (clientToken == computedToken)
                        return true;
                }
            }
            catch
            {
                // Lỗi hệ thống hoặc lỗi băm
                return false;
            }

            return false; // Duyệt hết vòng lặp mà đéo khớp phút nào -> Token lậu!
        }

        /// <summary>
        /// Dùng Lazy để trì hoãn khởi tạo, đồng thời đảm bảo an toàn đa luồng
        /// </summary>
        private static readonly Lazy<ConfigurationManager<JsonWebKeySet>> _jwksPublicKey =
            new Lazy<ConfigurationManager<JsonWebKeySet>>(() => new ConfigurationManager<JsonWebKeySet>("https://firebaseappcheck.googleapis.com/v1/jwks", new JsonWebKeySetRetriever()));
        
        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        public static async Task<bool> ValidateFirebaseToken(string token, string project_number, string project_id, ICollection<SecurityKey> SigningKeys)
        {
            // Check hạn dùng
            // Đưa đống Public Key vào để .NET tự check chữ ký số
            var tokenHandler = new JwtSecurityTokenHandler();
            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                // Kiểm tra xem Token có đúng thuộc về project ftsvn-app của ông không
                ValidIssuer = $"https://firebaseappcheck.googleapis.com/{project_number}",
                ValidateAudience = true,
                ValidAudience = $"projects/{project_id}",
                ValidateLifetime = true, 
                IssuerSigningKeys = SigningKeys
            };
            tokenHandler.ValidateToken(token, validationParameters, out _);
            return true;
        }

        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        public static async Task<bool> VerifyMobile(string token, string? project_number, string? project_id)
        {
            if (string.IsNullOrEmpty(token)) return false;
            if (string.IsNullOrWhiteSpace(project_number)) return false;
            if (string.IsNullOrWhiteSpace(project_id)) return false;

            try
            {
                var jwks = await _jwksPublicKey.Value.GetConfigurationAsync();

                return await ValidateFirebaseToken(token, project_number, project_id, jwks.GetSigningKeys());
                // 1. Link TỔNG chuẩn của Google App Check (Đã check: Tồn tại 100%, ko bao giờ 404)
                //string jwksUrl = "https://firebaseappcheck.googleapis.com/v1/jwks";

                // Dùng con _httpClient đã được cải trang Chrome ở Constructor để kéo Key về
                //var response = await client.GetStringAsync(jwksUrl);
                //var jwks = new JsonWebKeySet(response);


            }
            catch (SecurityTokenSignatureKeyNotFoundException)
            {
                // 1. Khóa cũ rồi, ép lấy khóa mới từ Google
                _jwksPublicKey.Value.RequestRefresh();
                // 2. Thử lại đúng 1 lần duy nhất với bộ khóa mới
                try
                {
                    var newJwks = await _jwksPublicKey.Value.GetConfigurationAsync();
                    return await ValidateFirebaseToken(token, project_number, project_id, newJwks.GetSigningKeys());
                }
                catch
                {
                    // Nếu vẫn lỗi sau khi làm mới thì chắc chắn token này có vấn đề (hết hạn/fake)
                    return false;
                }
            }
            catch (Exception)
            {
                // Token lậu, token fake hoặc hết hạn sẽ bị xích lại ở đây
                return false;
            }
        }
        
        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        public static string SignatureWin(string secret, string version = "")
        {
            string targetTime = DateTime.UtcNow.ToString("yyyyMMddHHmm");
            string input = $"{ToHash265ASCII(secret)}_Win{version}_{targetTime}";
            using var sha256 = SHA256.Create();
            byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
            return Convert.ToBase64String(hashBytes);
        }

        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        public static bool VerifyWin(string clientToken, string secret, string version = "", int allowedSkewMinutes = 1, int allowedFutureSkewMinutes = 1)
        {
            if (string.IsNullOrEmpty(clientToken) || string.IsNullOrEmpty(secret))
                return false;

            try
            {
                using var sha256 = SHA256.Create();

                // Lặp từ phút hiện tại lùi về quá khứ theo số phút cấu hình
                for (int i = -allowedFutureSkewMinutes; i <= allowedSkewMinutes; i++)
                {
                    // Trừ dần từng phút: 0 (hiện tại), 1 (phút trước), 2 (phút trước nữa)...
                    string targetTime = DateTime.UtcNow.AddMinutes(-i).ToString("yyyyMMddHHmm");
                    string input = $"{ToHash265ASCII(secret)}_Win{version}_{targetTime}";
                    // Tính mã băm tương ứng
                    byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                    string computedToken = Convert.ToBase64String(hashBytes);

                    // Chỉ cần khớp bất kỳ phút nào trong khoảng cho phép -> Hợp lệ luôn!
                    if (clientToken == computedToken)
                        return true;
                }
            }
            catch
            {
                // Lỗi hệ thống hoặc lỗi băm
                return false;
            }

            return false; // Duyệt hết vòng lặp mà đéo khớp phút nào -> Token lậu!
        }
        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        public static string SignatureApi(string secret, string data)
        {
            string targetTime = DateTime.UtcNow.ToString("yyyyMMddHHmm");
            using var sha256 = SHA256.Create();
            byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes($"{ToHash265ASCII(secret)}_{data}_{targetTime}"));
            return Convert.ToBase64String(hashBytes);
        }
        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        public static bool VerifyApi(string clientToken, string secret, string data = "", int allowedSkewMinutes = 1, int allowedFutureSkewMinutes = 1)
        {
            if (string.IsNullOrEmpty(clientToken) || string.IsNullOrEmpty(secret))
                return false;

            try
            {
                using var sha256 = SHA256.Create();

                // Lặp từ phút hiện tại lùi về quá khứ theo số phút cấu hình
                for (int i = -allowedFutureSkewMinutes; i <= allowedSkewMinutes; i++)
                {
                    // Trừ dần từng phút: 0 (hiện tại), 1 (phút trước), 2 (phút trước nữa)...
                    string targetTime = DateTime.UtcNow.AddMinutes(-i).ToString("yyyyMMddHHmm");

                    // Tính mã băm tương ứng
                    byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes($"{ToHash265ASCII(secret)}_{data}_{targetTime}"));
                    string computedToken = Convert.ToBase64String(hashBytes);

                    // Chỉ cần khớp bất kỳ phút nào trong khoảng cho phép -> Hợp lệ luôn!
                    if (clientToken == computedToken)
                        return true;
                }
            }
            catch
            {
                // Lỗi hệ thống hoặc lỗi băm
                return false;
            }

            return false; // Duyệt hết vòng lặp mà đéo khớp phút nào -> Token lậu!
        }

        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        public static string SignatureExternal(string secret, string data)
        {
            string targetTime = DateTime.UtcNow.ToString("yyyyMMddHHmm");
            using var sha256 = SHA256.Create();
            byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes($"{ToHash265ASCII(secret)}_External{data}_{targetTime}"));
            return Convert.ToBase64String(hashBytes);
        }
        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        public static bool VerifyExternal(string clientToken, string secret, string data = "", int allowedSkewMinutes = 1, int allowedFutureSkewMinutes = 1)
        {
            if (string.IsNullOrEmpty(clientToken) || string.IsNullOrEmpty(secret))
                return false;

            try
            {
                using var sha256 = SHA256.Create();

                // Lặp từ phút hiện tại lùi về quá khứ theo số phút cấu hình
                for (int i = -allowedFutureSkewMinutes; i <= allowedSkewMinutes; i++)
                {
                    // Trừ dần từng phút: 0 (hiện tại), 1 (phút trước), 2 (phút trước nữa)...
                    string targetTime = DateTime.UtcNow.AddMinutes(-i).ToString("yyyyMMddHHmm");

                    // Tính mã băm tương ứng
                    byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes($"{ToHash265ASCII(secret)}_External{data}_{targetTime}"));
                    string computedToken = Convert.ToBase64String(hashBytes);

                    // Chỉ cần khớp bất kỳ phút nào trong khoảng cho phép -> Hợp lệ luôn!
                    if (clientToken == computedToken)
                        return true;
                }
            }
            catch
            {
                // Lỗi hệ thống hoặc lỗi băm
                return false;
            }

            return false; // Duyệt hết vòng lặp mà đéo khớp phút nào -> Token lậu!
        }

        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        public static string RandomSecret(int count = 32)
        {
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(count)).Replace("+", "-").Replace("/", "_").TrimEnd('=');
        }

        /// <summary>
        /// Sinh mã Smart OTP dựa trên các tham số truyền vào. CHỨC NĂNG PHÍA CLIENT (Dành cho App Mobile của User)
        /// </summary>
        /// <param name="secretBase64">Secret Key dạng Base64 lưu riêng của user</param>
        /// <param name="transactionData">Thông tin giao dịch để ký. Truyền null hoặc "" nếu không dùng</param>
        /// <param name="period">Chu kỳ hiệu lực của OTP (Mặc định 30 giây)</param>
        /// <param name="deviceTimeOffsetSeconds">Độ lệch giây của thiết bị so với Server (Mặc định = 0) => deviceTimeOffsetSeconds = ServerTimestamp - DeviceTimestamp
        /// </param>
        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        public static string GenerateSmartOtp(string secretBase64, string transactionData = "", int period = 30, long deviceTimeOffsetSeconds = 0)
        {
            if (period <= 0)
                throw new ArgumentException("Period phải lớn hơn 0.", nameof(period));

            // Tính toán timestamp thực tế sau khi đã bù trừ sai lệch thời gian của thiết bị
            long currentTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds() + deviceTimeOffsetSeconds;

            // Xác định chu kỳ thời gian hiện tại (Step)
            long currentStep = currentTimestamp / period;

            // Gọi hàm lõi để sinh mã
            return GenerateOtpForStep(secretBase64, transactionData, currentStep);
        }

        /// <summary>
        /// Xác thực mã OTP bằng cách quét qua các chu kỳ thời gian lân cận dựa trên WindowSize. 
        /// CHỨC NĂNG PHÍA SERVER (Dành cho Hệ thống Backend để Xác thực)
        /// </summary>
        /// <param name="secret">Secret Key dạng Base64 lưu riêng của user</param>
        /// <param name="transactionData">Thông tin giao dịch gốc lưu trên Server. Phải khớp chính xác với lúc Client tạo OTP</param>
        /// <param name="userOtp">Mã OTP do người dùng nhập và gửi lên</param>
        /// <param name="period">Chu kỳ hiệu lực của OTP (Mặc định 30 giây)</param>
        /// <param name="windowSize">Khung quét lệch thời gian (Mặc định là 1: quét t-1, t, t+1)</param>
        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        public static bool VerifySmartOtp(string userOtp, string secret, string transactionData, int period = 30, int windowSize = 1)
        {
            if (string.IsNullOrEmpty(userOtp) || userOtp.Length != 6)
                return false;

            if (period <= 0)
                throw new ArgumentException("Period phải lớn hơn 0.", nameof(period));

            // Lấy chu kỳ thời gian hiện tại của Server
            long serverTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            long currentStep = serverTimestamp / period;

            // Vòng lặp tự động quét qua các chu kỳ dựa trên WindowSize được truyền vào
            for (int i = -windowSize; i <= windowSize; i++)
            {
                long targetStep = currentStep + i;

                // Sinh thử mã OTP của chu kỳ đang quét
                string calculatedOtp = GenerateOtpForStep(secret, transactionData, targetStep);

                // Chỉ cần khớp với 1 trong các chu kỳ thời gian => OTP hợp lệ
                if (calculatedOtp == userOtp)
                {
                    return true;
                }
            }

            // Không có mã nào khớp
            return false;
        }

        /// <summary>
        /// LÕI THUẬT TOÁN NỘI BỘ (Nhận toàn bộ data từ tham số truyền vào)
        /// </summary>
        /// <param name="secret"></param>
        /// <param name="transactionData"></param>
        /// <param name="step"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        private static string GenerateOtpForStep(string secret, string transactionData, long step)
        {
            if (string.IsNullOrEmpty(secret))
                throw new ArgumentNullException(nameof(secret), "Secret key không được để trống.");

            // Bước 1: Chuyển đổi Step thời gian thành mảng 8 bytes (Big-Endian)
            byte[] timeBytes = BitConverter.GetBytes(step);
            if (BitConverter.IsLittleEndian)
            {
                Array.Reverse(timeBytes);
            }

            // Bước 2: Xử lý an toàn thông tin giao dịch (Nếu trống thì tạo mảng byte độ dài bằng 0)
            byte[] txBytes = string.IsNullOrEmpty(transactionData)
                ? Array.Empty<byte>()
                : Encoding.UTF8.GetBytes(transactionData);

            // Bước 3: Trộn dữ liệu thời gian và thông tin giao dịch vào làm một khối Input duy nhất
            byte[] inputBytes = new byte[timeBytes.Length + txBytes.Length];
            Buffer.BlockCopy(timeBytes, 0, inputBytes, 0, timeBytes.Length);
            if (txBytes.Length > 0)
            {
                Buffer.BlockCopy(txBytes, 0, inputBytes, timeBytes.Length, txBytes.Length);
            }

            // Bước 4: Đổi Secret thành mảng byte từ tham số hàm
            byte[] keyBytes = Encoding.UTF8.GetBytes(secret);

            // Bước 5: Ký và băm khối dữ liệu bằng HMAC-SHA256
            using var hmac = new HMACSHA256(keyBytes);
            byte[] hash = hmac.ComputeHash(inputBytes);

            // Bước 6: Kỹ thuật Cắt động (Dynamic Truncation)
            int offset = hash[hash.Length - 1] & 0x0F;

            int binary =
                ((hash[offset] & 0x7F) << 24) |
                ((hash[offset + 1] & 0xFF) << 16) |
                ((hash[offset + 2] & 0xFF) << 8) |
                (hash[offset + 3] & 0xFF);

            // Bước 7: Định dạng chuỗi số OTP có độ dài 6 ký tự
            return (binary % 1_000_000).ToString("D6");
        }
        
        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        public static JwtSecurityToken GenerateJwtToken(JwtTokenOption JwtOptions)
        {
            var expiry = DateTime.UtcNow.AddMinutes(JwtOptions.expiryMinute);
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtOptions.JwtSecret ?? string.Empty));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // 3. Khởi tạo JwtSecurityToken sử dụng trực tiếp tham số truyền vào hàm
            var Token = new JwtSecurityToken(
                JwtOptions.issuer, 
                JwtOptions.audience,
                JwtOptions.claims,
                expires: expiry,
                signingCredentials: creds);

            return Token;
            //muốn lấy string token thì dùng: new JwtSecurityTokenHandler().WriteToken(token);
        }

        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        public static string GRefreshToken()
        {
            return Convert.ToBase64String(
                    RandomNumberGenerator.GetBytes(64))
                .Replace("+", "-")
                .Replace("/", "_")
                .TrimEnd('=');
        }
        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        public static string HRefreshToken(string token)
        {
            return Convert.ToHexString(
                SHA256.HashData(
                    Encoding.UTF8.GetBytes(token)
                )
            );
        }

        
    }
}
