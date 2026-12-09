#region
using Main.Dtos;
using Main.Extensions;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.IO.Compression;
using System.Linq;
//using System.Linq.Dynamic.Core.Tokenizer;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

#endregion

namespace Main.Utilities
{
    public class Functions
    {
        /// <summary>
        /// Hàm tạo password cũ
        /// </summary>
        /// <param name="length"></param>
        /// <returns></returns>
        public static string CreateNewPassWord(int length)
        {
            Random random = new Random();
            string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            return new string(Enumerable.Repeat(chars, length).Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public static decimal GetPr_key(string tableName, FTSMain FtsMain)
        {
            decimal key;

            DbCommand cmd = FtsMain.DbMain.CreateCommand("select last_num from sys_key where table_name = @table_name");
            FtsMain.DbMain.AddParameter(cmd, "@table_name", DbType.String, tableName);
            object? obj = FtsMain.DbMain.ExecuteScalar(cmd);
            if (obj != null && obj != DBNull.Value)
            {
                cmd = FtsMain.DbMain.CreateCommand("update sys_key set last_num=last_num+1 where table_name = @table_name");
                FtsMain.DbMain.AddParameter(cmd, "@table_name", DbType.String, tableName);
                FtsMain.DbMain.ExecuteNonQuery(cmd);
                if (FtsMain.IsMultiSite)
                {
                    return Convert.ToDecimal(obj) * Convert.ToDecimal(FtsMain.systemVar.list.GetValue<string>("NUMBER_WORKSTATION")) +
                           Convert.ToDecimal(FtsMain.WorkStationId);
                }
                else
                {
                    return Convert.ToDecimal(obj);
                }
            }
            cmd = FtsMain.DbMain.CreateCommand("insert into sys_key values(@table_name, 2)");
            FtsMain.DbMain.AddParameter(cmd, "@table_name", DbType.String, tableName.ToUpper());
            FtsMain.DbMain.ExecuteNonQuery(cmd);
            key = new decimal(1);
            if (FtsMain.IsMultiSite)
            {
                return key * Convert.ToDecimal(FtsMain.systemVar.list.GetValue<string>("NUMBER_WORKSTATION")) +
                       Convert.ToDecimal(FtsMain.WorkStationId);
            }
            else
            {
                return key;
            }
        }
        public static async Task<decimal> GetPr_key(string tableName, FTSMain FtsMain, DbTransaction tran)
        {
            decimal key;

            DbCommand cmd = FtsMain.DbMain.CreateCommand("select last_num from sys_key where table_name = @table_name");
            FtsMain.DbMain.AddParameter(cmd, "@table_name", DbType.String, tableName);
            object? obj = FtsMain.DbMain.ExecuteScalar(cmd);
            if ((obj != null) && (obj != DBNull.Value))
            {
                cmd = FtsMain.DbMain.CreateCommand("update sys_key set last_num=last_num+1 where table_name = @table_name");
                if (tran != null)
                {
                    FtsMain.DbMain.AddParameter(cmd, "@table_name", DbType.String, tableName);
                    await FtsMain.DbMain.ExecuteNonQueryAsync(cmd, tran);
                }
                else
                {
                    FtsMain.DbMain.AddParameter(cmd, "@table_name", DbType.String, tableName);
                    FtsMain.DbMain.ExecuteNonQuery(cmd);
                }
                if (FtsMain.IsMultiSite)
                {
                    return Convert.ToDecimal(obj) * Convert.ToDecimal(FtsMain.systemVar.list.GetValue<string>("NUMBER_WORKSTATION")) +
                           Convert.ToDecimal(FtsMain.WorkStationId);
                }
                else
                {
                    return Convert.ToDecimal(obj);
                }
            }
            cmd = FtsMain.DbMain.CreateCommand("insert into sys_key values(@table_name,2)");
            FtsMain.DbMain.AddParameter(cmd, "@table_name", DbType.String, tableName.ToUpper());
            if (tran != null)
            {
                await FtsMain.DbMain.ExecuteNonQueryAsync(cmd, tran);
            }
            else
            {
                FtsMain.DbMain.ExecuteNonQuery(cmd);
            }
            key = new decimal(1);
            if (FtsMain.IsMultiSite)
            {
                return key * Convert.ToDecimal(FtsMain.systemVar.list.GetValue<string>("NUMBER_WORKSTATION")) +
                       Convert.ToDecimal(FtsMain.WorkStationId);
            }
            else
            {
                return key;
            }
        }

        /// <summary>
        /// Mã hoá mật khẩu
        /// </summary>
        /// <param name="plainText"></param>
        /// <returns></returns>
        public static string Encrypt(string plainText)
        {
            return FtsvnCrypto.Encrypt(plainText);
        }

        /// <summary>
        /// Giải mã mât khẩu
        /// </summary>
        /// <param name="cipherText"></param>
        /// <returns></returns>
        public static string Decrypt(string cipherText)
        {
            return FtsvnCrypto.Decrypt(cipherText);
        }

        public static string PopulateString(string str)
        {
            // Thay FunctionsBase.ParseString bằng Split
            string[] list = string.IsNullOrEmpty(str) ? new string[0] : str.Split(',');
            if (list.Length == 0)
            {
                return "('abcd_1234')";
            }
            StringBuilder result = new StringBuilder();
            int j = 0;
            for (int i = 0; i < list.Length; i++)
            {
                if (list[i].Trim().Length != 0)
                {
                    if (j == 0)
                    {
                        result.Append("('").Append(list[i].Trim());
                    }
                    else
                    {
                        result.Append("','").Append(list[i].Trim());
                    }
                    j++;
                }
            }
            if (result.Length > 0)
            {
                result.Append("')");
            }
            else
            {
                result.Append("('abcd_1234')");
            }

            return result.ToString();
        }
        public static string EncryptRfc2898(string text)
        {
            // Bước 1: Chuyển đổi chuỗi văn bản thành byte
            byte[] originalBytes = Encoding.UTF8.GetBytes(text);
            // Bước 2: Mã hóa dữ liệu đã nén bằng cách gọi hàm Encrypt
            byte[] encryptedBytes = EncryptRfc2898(originalBytes);

            // Bước 3: Chuyển chuỗi byte đã mã hóa thành chuỗi Base64
            return Convert.ToBase64String(encryptedBytes);
        }
        public static string DecryptRfc2898(string encodedText)
        {
            // Giải mã chuỗi Base64 thành byte
            byte[] compressedBytes = DecryptRfc2898(encodedText, null);

            return Encoding.UTF8.GetString(compressedBytes);
        }
        public static byte[] EncryptRfc2898(byte[] dataToEncrypt, string? p = null)
        {
            return FtsvnCrypto.EncryptRfc2898(dataToEncrypt, p);
        }
        public static byte[] DecryptRfc2898(string encodedText, string? p = null)
        {
            return FtsvnCrypto.DecryptRfc2898(encodedText, p);
        }
        public static string Compress(string text, string? p = null)
        {
            // Chuyển đổi chuỗi văn bản thành byte
            byte[] originalBytes = Encoding.UTF8.GetBytes(text);

            // Bước 1: Nén dữ liệu với Brotli
            byte[] compressedBytes;
            using (var memoryStream = new MemoryStream())
            {
                using (var brotliStream = new BrotliStream(memoryStream, CompressionLevel.SmallestSize, true))
                {
                    brotliStream.Write(originalBytes, 0, originalBytes.Length);
                }
                compressedBytes = memoryStream.ToArray();
            }

            // Bước 2: Mã hóa dữ liệu đã nén bằng cách gọi hàm Encrypt
            byte[] encryptedBytes = EncryptRfc2898(compressedBytes, p);

            // Bước 3: Chuyển chuỗi byte đã mã hóa thành chuỗi Base64
            return Convert.ToBase64String(encryptedBytes);
        }
        public static string Decompress(string compressedText, string? p = null)
        {
            byte[] compressedBytes = DecryptRfc2898(compressedText, p);

            using (var compressedStream = new MemoryStream(compressedBytes))
            using (var brotliStream = new BrotliStream(compressedStream, CompressionMode.Decompress))
            using (var resultStream = new MemoryStream())
            {
                // Giải nén dữ liệu và ghi vào một luồng khác
                brotliStream.CopyTo(resultStream);

                // Chuyển byte đã giải nén thành chuỗi văn bản
                byte[] decompressedBytes = resultStream.ToArray();
                return Encoding.UTF8.GetString(decompressedBytes);
            }
        }
        public static void EncryptConfigToFile(FtsvnTenant tenant, string outputFilePath, string? k = null)
        {
            FtsvnCrypto.Ectf(tenant, outputFilePath, k);
        }
        public static FtsvnTenant DecryptConfigFromFile(string filePath, string? k = null)
        {
            return FtsvnCrypto.Dcff(filePath, k);
        }
        public static string Hash265ASCII(string key)
        {
            return FtsvnCrypto.ToHash265ASCII(key);
        }
        public static string Hash512UTF8(string key)
        {
            return FtsvnCrypto.ToHash512UTF8(key);
        }
        public static string CreateSignature(
            string timestamp,
            string nonce,
            string token,
            string deviceId,
            string bodyJson)
        {
            return FtsvnCrypto.ToSignature(timestamp, nonce, token, deviceId, bodyJson);
        }

        /// <summary>
        /// Hàm tạo chữ ký xác thực web
        /// </summary>
        /// <param name="clientToken"></param>
        /// <param name="secret"></param>
        /// <param name="allowedSkewMinutes"></param>
        /// <returns></returns>
        public static string ToSignatureWeb(string secret)
        {
            return FtsvnCrypto.SignatureWeb(secret);
        }
        /// <summary>
        /// Kiểm tra token động theo phút xem có đúng là request từ Web Server chính chủ gửi sang không
        /// </summary>
        /// <param name="clientToken">Mã token lấy từ Header "X-Web-AppCheck"</param>
        /// <param name="secret">Secret Key dùng chung giữa Web và API</param>
        /// <param name="allowedSkewMinutes">Số phút tối đa cho phép lệch giữa 2 server (Mặc định là 1 phút)</param>
        public static bool IsVerifyWeb(string clientToken, string secret, int allowedSkewMinutes = 1)
        {
            return FtsvnCrypto.VerifyWeb(clientToken, secret, allowedSkewMinutes);
        }
        /// <summary>
        /// Hàm tạo chữ ký win
        /// </summary>
        /// <param name="secret"></param>
        /// <param name="version"></param>
        /// <returns></returns>
        public static string ToSignatureWin(string secret, string version = "")
        {
            return FtsvnCrypto.SignatureWin(secret, version);
        }
        /// <summary>
        /// Hàm xác thực chữ ký Win
        /// </summary>
        /// <param name="clientToken"></param>
        /// <param name="secret"></param>
        /// <param name="version"></param>
        /// <param name="allowedSkewMinutes"></param>
        /// <returns></returns>
        public static bool IsVerifyWin(string clientToken, string secret, string version = "", int allowedSkewMinutes = 1)
        {
            return FtsvnCrypto.VerifyWin(clientToken, secret, version, allowedSkewMinutes);
        }
        /// <summary>
        /// Tạo chữ ký khách vãng lai
        /// </summary>
        /// <param name="secret"></param>
        /// <param name="version"></param>
        /// <returns></returns>
        public static string ToSignatureExternal(string secret, string version = "")
        {
            return FtsvnCrypto.SignatureExternal(secret, version);
        }
        /// <summary>
        /// Xác thực chữ ký khách vãng lai
        /// </summary>
        /// <param name="clientToken"></param>
        /// <param name="secret"></param>
        /// <param name="version"></param>
        /// <param name="allowedSkewMinutes"></param>
        /// <returns></returns>
        public static bool IsVerifyExternal(string clientToken, string secret, string version = "", int allowedSkewMinutes = 1)
        {
            return FtsvnCrypto.VerifyExternal(clientToken, secret, version, allowedSkewMinutes);
        }
        /// <summary>
        /// Hàm xác thực chữ ký App mobile chính chủ Firebase
        /// </summary>
        /// <param name="client"></param>
        /// <param name="token"></param>
        /// <param name="project_number"></param>
        /// <param name="project_id"></param>
        /// <returns></returns>
        public static async Task<bool> IsVerifyMobile(string token, string? project_number, string? project_id)
        {
            return await FtsvnCrypto.VerifyMobile(token, project_number, project_id);
        }
        /// <summary>
        /// Hàm tạo chữ ký Api chung
        /// </summary>
        /// <param name="secret"></param>
        /// <param name="version"></param>
        /// <returns></returns>
        public static string ToSignatureApi(string secret, string data = "")
        {
            return FtsvnCrypto.SignatureApi(secret, data);
        }
        /// <summary>
        /// Hàm xác thực chữ ký Win
        /// </summary>
        /// <param name="clientToken"></param>
        /// <param name="secret"></param>
        /// <param name="version"></param>
        /// <param name="allowedSkewMinutes"></param>
        /// <returns></returns>
        public static bool IsVerifyApi(string clientToken, string secret, string data = "", int allowedSkewMinutes = 1)
        {
            return FtsvnCrypto.VerifyApi(clientToken, secret, data, allowedSkewMinutes);
        }
        /// <summary>
        /// Hàm tạo mã bảo mật cho TOTP
        /// </summary>
        /// <param name="count">Số lượng ký tự</param>
        /// <returns></returns>
        public static string GeneratorSecret(int count = 32)
        {
            return FtsvnCrypto.RandomSecret(count);
        }
        
        public static string GenerateTOTP(string secretBase64, string transactionData = "", int period = 30, long deviceTimeOffsetSeconds = 0)
        {
            return FtsvnCrypto.GenerateSmartOtp(secretBase64, transactionData, period, deviceTimeOffsetSeconds);
        }
        public static bool VerifyTOTP(string userOtp, string secret, string transactionData, int period = 30, int windowSize = 1)
        {
            return FtsvnCrypto.VerifySmartOtp(userOtp, secret, transactionData, period, windowSize);
        }
        public static JwtSecurityToken CreateJwtToken(JwtTokenOption JwtOptions)
        {
            return FtsvnCrypto.GenerateJwtToken(JwtOptions);
        }
        public static string GenerateRefreshToken()
        {
            return FtsvnCrypto.GRefreshToken();
        }
        public static string HashRefreshToken(string token)
        {
            return FtsvnCrypto.HRefreshToken(token);
        }
        public static void IgnoreDebug()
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
        public static string RemoveDiacritics(string? text)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;

            var normalized = text.Trim().Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(normalized.Length);

            foreach (var c in normalized)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            }

            return sb.ToString()
                     .Normalize(NormalizationForm.FormC)
                     .Replace('đ', 'd')
                     .Replace('Đ', 'D')
                     .ToLowerInvariant();
        }

        #region ==============|| Lấy ngày bắt đầu, ngày kết thúc kỳ dữ liệu ||================
        /// <summary>
        /// Khi truyền 1 ngày bất kỳ thì lấy ra ngày bắt đầu kỳ trong tháng đó
        /// </summary>
        /// <param name="ftsmain"></param>
        /// <param name="date"></param>
        /// <param name="start"></param>
        /// <returns></returns>
        public static DateTime PeriodStart(DateTime inputDate, int sysDayStart = 1, int sysMonthStart = 1, int isFixEnd = 0)
        {
            if (inputDate.Year == 1)
            {
                inputDate = DateTime.Now;
            }

            if (sysDayStart <= 0 || sysDayStart > 31) sysDayStart = 1;
            if (sysMonthStart <= 0 || sysMonthStart > 12) sysMonthStart = 1;

            int yearBack = (sysDayStart == 1 || sysMonthStart == 1) ? 0 : -1;

            DateTime dateCurrentYear = new DateTime(inputDate.Year, 1, 1);

            DateTime baseDate;
            DateTime startMonth;
            DateTime endMonth;

            int monthOffset;

            if (isFixEnd == 0)
            {
                baseDate = dateCurrentYear.AddYears(yearBack);

                monthOffset = ((inputDate.Year - baseDate.Year) * 12) + inputDate.Month - baseDate.Month;

                startMonth = baseDate.AddMonths(monthOffset).AddDays(sysDayStart - 1);

                if (startMonth > inputDate)
                    startMonth = startMonth.AddMonths(-1);

                endMonth = startMonth.AddMonths(1).AddDays(-1);
            }
            else
            {
                baseDate = dateCurrentYear;

                monthOffset = ((inputDate.Year - baseDate.Year) * 12) + inputDate.Month - baseDate.Month;

                endMonth = baseDate.AddMonths(monthOffset).AddDays(sysDayStart - 1);

                if (endMonth < inputDate)
                    endMonth = endMonth.AddMonths(1);

                startMonth = endMonth.AddMonths(-1).AddDays(1);
            }

            return startMonth;
        }
        /// <summary>
        /// Khi truyền 1 ngày bất kỳ thì lấy ra ngày kết thúc kỳ trong tháng đó
        /// </summary>
        /// <param name="ftsmain"></param>
        /// <param name="date"></param>
        /// <param name="start"></param>
        /// <returns></returns>
        public static DateTime PeriodEnd(DateTime inputDate, int sysDayStart = 1, int sysMonthStart = 1, int isFixEnd = 0)
        {
            if (inputDate.Year == 1)
            {
                inputDate = DateTime.Now;
            }
            if (sysDayStart <= 0 || sysDayStart > 31) sysDayStart = 1;
            if (sysMonthStart <= 0 || sysMonthStart > 12) sysMonthStart = 1;

            int yearBack = (sysDayStart == 1 || sysMonthStart == 1) ? 0 : -1;

            DateTime dateCurrentYear = new DateTime(inputDate.Year, 1, 1);

            DateTime baseDate;
            DateTime startMonth;
            DateTime endMonth;

            int monthOffset;

            if (isFixEnd == 0)
            {
                baseDate = dateCurrentYear.AddYears(yearBack);

                monthOffset = (inputDate.Year - baseDate.Year) * 12 + inputDate.Month - baseDate.Month;

                startMonth = baseDate.AddMonths(monthOffset).AddDays(sysDayStart - 1);

                if (startMonth > inputDate)
                    startMonth = startMonth.AddMonths(-1);

                endMonth = startMonth.AddMonths(1).AddDays(-1);
            }
            else
            {
                baseDate = dateCurrentYear;

                monthOffset = (inputDate.Year - baseDate.Year) * 12 + inputDate.Month - baseDate.Month;

                endMonth = baseDate.AddMonths(monthOffset).AddDays(sysDayStart - 1);

                if (endMonth < inputDate)
                    endMonth = endMonth.AddMonths(1);

                startMonth = endMonth.AddMonths(-1).AddDays(1);
            }

            return endMonth;
        }
        /// <summary>
        /// Khi truyền 1 ngày bất kỳ thì lấy ra tháng kỳ lương đó
        /// </summary>
        /// <param name="inputDate"></param>
        /// <param name="inStart"></param>
        /// <returns></returns>
        public static int PeriodMonth(DateTime inputDate, int sysDayStart = 1, int sysMonthStart = 1, int isFixEnd = 0)
        {
            // 1. Xử lý lấy năm từ ngày làm việc (Tương đương SET @YearView = YEAR(@DateWork))
            if (inputDate.Year == 1) inputDate = DateTime.Now;
            int yearCurrent = inputDate.Year;

            // 2. Logic tìm kiếm xuyên năm (Năm hiện tại -> Năm sau -> Năm trước)
            // Giống hệt các khối IF (@Day_Start_Month IS NULL) trong SQL để xử lý kỳ gối đầu năm/cuối năm
            int[] yearsToSearch = { yearCurrent, yearCurrent + 1, yearCurrent - 1 };

            foreach (int yearView in yearsToSearch)
            {
                // Khởi tạo các biến tính toán cho từng năm (Mô phỏng FUNCGetListDayMonth)
                DateTime dateCurrentYear = new DateTime(yearView, 1, 1);
                int yearBack = (sysDayStart == 1 || sysMonthStart == 1) ? 0 : -1;

                // Vòng lặp WHILE (@Index < 13) trong SQL
                for (int index = 1; index <= 12; index++)
                {
                    DateTime startMonth, endMonth;

                    if (isFixEnd == 0)
                    {
                        // Logic: IF IS_PR_FIXDAYEND = 0 (Cố định ngày bắt đầu kỳ)
                        startMonth = dateCurrentYear.AddYears(yearBack);
                        startMonth = startMonth.AddMonths(index + sysMonthStart - 2);
                        startMonth = startMonth.AddDays(sysDayStart - 1);

                        endMonth = startMonth.AddMonths(1).AddDays(-1);
                    }
                    else
                    {
                        // Logic: ELSE (Cố định ngày kết thúc kỳ)
                        endMonth = dateCurrentYear;
                        endMonth = endMonth.AddMonths(index + sysMonthStart - 2);
                        endMonth = endMonth.AddDays(sysDayStart - 1);

                        startMonth = endMonth.AddMonths(-1).AddDays(1);
                    }

                    // 3. So sánh @DateWork BETWEEN DAY_START AND DAY_END
                    if (inputDate >= startMonth && inputDate <= endMonth)
                    {
                        // Trả về Index tương ứng với INT_MONTH trong SQL (MonthView)
                        return index;
                    }
                }
            }

            // Nếu không khớp kỳ nào (cấu hình lỗi), trả về tháng thực tế của ngày nhập
            return inputDate.Month;
        }
        /// <summary>
        /// Khi truyền 1 ngày bất kỳ thì lấy ra năm kỳ lương đó
        /// </summary>
        /// <param name="inputDate"></param>
        /// <param name="inStart"></param>
        /// <returns></returns>
        public static int PeriodYear(DateTime inputDate, int sysDayStart = 1, int sysMonthStart = 1, int isFixEnd = 0)
        {
            // 1. Xử lý lấy năm gốc (Tương đương SET @YearView = YEAR(@DateWork))
            if (inputDate.Year == 1) inputDate = DateTime.Now;
            int yearCurrent = inputDate.Year;

            // 2. Duyệt qua 3 năm để tìm kỳ lương phù hợp (Hiện tại -> Sau -> Trước)
            // Điều này cực kỳ quan trọng vì một ngày cuối năm 2025 có thể thuộc kỳ của năm 2026
            int[] yearsToSearch = { yearCurrent, yearCurrent + 1, yearCurrent - 1 };

            foreach (int yearView in yearsToSearch)
            {
                // Tái lập logic tạo danh sách 12 kỳ của FUNCGetListDayMonth(@YearView)
                DateTime dateCurrentYear = new DateTime(yearView, 1, 1);
                int yearBack = (sysDayStart == 1 || sysMonthStart == 1) ? 0 : -1;

                for (int index = 1; index <= 12; index++)
                {
                    DateTime startMonth, endMonth;

                    if (isFixEnd == 0) // IS_PR_FIXDAYEND = 0
                    {
                        startMonth = dateCurrentYear.AddYears(yearBack);
                        startMonth = startMonth.AddMonths(index + sysMonthStart - 2);
                        startMonth = startMonth.AddDays(sysDayStart - 1);

                        endMonth = startMonth.AddMonths(1).AddDays(-1);
                    }
                    else // IS_PR_FIXDAYEND != 0
                    {
                        endMonth = dateCurrentYear;
                        endMonth = endMonth.AddMonths(index + sysMonthStart - 2);
                        endMonth = endMonth.AddDays(sysDayStart - 1);

                        startMonth = endMonth.AddMonths(-1).AddDays(1);
                    }

                    // 3. So sánh xem inputDate có nằm trong kỳ này không
                    if (inputDate >= startMonth && inputDate <= endMonth)
                    {
                        // Nếu tìm thấy, trả về yearView (Năm của kỳ lương - tương đương @YearView trong SQL)
                        return yearView;
                    }
                }
            }

            // Nếu không tìm thấy (lỗi cấu hình), trả về năm thực tế
            return inputDate.Year;
        }
        public static Dictionary<int, PeriodItem> Periodlist(int year, int sysDayStart = 1, int sysMonthStart = 1, int isFixEnd = 0)
        {
            // Khởi tạo Dictionary để chứa kết quả
            Dictionary<int, PeriodItem> dict = new Dictionary<int, PeriodItem>();

            DateTime dateCurrentYear = new DateTime(year, 1, 1);
            int yearBack = (sysDayStart == 1 || sysMonthStart == 1) ? 0 : -1;

            for (int index = 1; index <= 12; index++)
            {
                DateTime startMonth, endMonth;

                if (isFixEnd == 0) // IS_PR_FIXDAYEND = 0
                {
                    startMonth = dateCurrentYear.AddYears(yearBack);
                    startMonth = startMonth.AddMonths(index + sysMonthStart - 2);
                    startMonth = startMonth.AddDays(sysDayStart - 1);

                    endMonth = startMonth.AddMonths(1).AddDays(-1);
                }
                else // IS_PR_FIXDAYEND != 0
                {
                    endMonth = dateCurrentYear;
                    endMonth = endMonth.AddMonths(index + sysMonthStart - 2);
                    endMonth = endMonth.AddDays(sysDayStart - 1);

                    startMonth = endMonth.AddMonths(-1).AddDays(1);
                }

                // Thêm vào Dictionary với Key là index (INT_MONTH)
                dict.Add(index, new PeriodItem
                {
                    INT_MONTH = index,
                    DAY_START = startMonth,
                    DAY_END = endMonth,
                });
            }

            return dict;
        }
        public static PeriodViewResult PeriodView(DateTime inputDate, int sysDayStart = 1, int sysMonthStart = 1, int isFixEnd = 0)
        {
            if (inputDate.Year == 1) inputDate = DateTime.Now;

            int yearOfDate = inputDate.Year;
            // Thứ tự tìm kiếm giống SQL: Năm hiện tại (1.2.2), Năm sau (1.2.3), Năm trước (1.2.4)
            int[] yearsToSearch = { yearOfDate, yearOfDate + 1, yearOfDate - 1 };

            foreach (int yearView in yearsToSearch)
            {
                // Lấy danh sách 12 kỳ của năm đang xét (sử dụng hàm PeriodSource đã viết ở bước trước)
                var periods = Periodlist(yearView, sysDayStart, sysMonthStart, isFixEnd);

                // Tìm kỳ mà inputDate nằm giữa Day_Start và Day_End
                var currentPeriod = periods.Values.FirstOrDefault(p => inputDate >= p.DAY_START && inputDate <= p.DAY_END);

                if (currentPeriod != null)
                {
                    // Nếu tìm thấy kỳ phù hợp, lấy thêm ngày bắt đầu Kỳ 1 và kết thúc Kỳ 12 của năm đó (1.2.5)
                    return new PeriodViewResult
                    {
                        YearView = yearView,
                        MonthView = currentPeriod.INT_MONTH,
                        Day_Start_Month = currentPeriod.DAY_START,
                        Day_End_Month = currentPeriod.DAY_END,
                        Day_Start_Year = periods[1].DAY_START, // Ngày bắt đầu INT_MONTH = 1
                        Day_End_Year = periods[12].DAY_END     // Ngày kết thúc INT_MONTH = 12
                    };
                }
            }

            return null!; // Hoặc ném Exception nếu không tìm thấy cấu hình phù hợp
        }

        /// <summary>
        /// Hàm đổi năm của ngày truyền vào. TH năm không có ngày thì lấy ngày lớn nhất
        /// </summary>
        /// <param name="source">Ngày truyền vào</param>
        /// <param name="newYear">Năm đổi</param>
        /// <returns></returns>
        public static DateTime ChangeYearSmart(DateTime source, int newYear)
        {
            int safeDay = Math.Min(
                source.Day,
                DateTime.DaysInMonth(newYear, source.Month)
            );

            return new DateTime(newYear, source.Month, safeDay);
        }
        #endregion

        #region  ==============|| Hàm Join Array to String ||================
        public static string Join(string c, params string[][] args)
        {
            string rs = string.Empty;
            int length = 0;
            for (int i = 0; i < args.Length; i++)
            {
                length += args[i].Length;
            }
            string[] result = new string[length];
            int now = 0;
            for (int i = 0; i < args.Length; i++)
            {
                string[] arg = args[i];
                System.Array.Copy(arg, 0, result, now, arg.Length);
                now += arg.Length;
            }
            string[] newArray = result.Where(x => !string.IsNullOrEmpty(x)).Distinct().ToArray();
            return string.Join(c, newArray);
        }
        public static string[] Merge(params string[][] args)
        {
            string rs = string.Empty;
            int length = 0;
            for (int i = 0; i < args.Length; i++)
            {
                length += args[i].Length;
            }
            string[] result = new string[length];
            int now = 0;
            for (int i = 0; i < args.Length; i++)
            {
                string[] arg = args[i];
                System.Array.Copy(arg, 0, result, now, arg.Length);
                now += arg.Length;
            }
            string[] newArray = result.Where(x => !string.IsNullOrEmpty(x)).Distinct().ToArray();
            return newArray;
        }
        public static string MergeIdColumn(DataTable dt, string[] Columns)
        {
            string[] Arraylist = new string[] { };
            foreach (string column in Columns)
            {
                string[] values = dt.AsEnumerable().Where(x => x[column] != null && !string.IsNullOrEmpty(x[column].ToString())).Select(x => x[column].ToString()!).Distinct().ToArray();
                Arraylist = Functions.Merge(Arraylist, values);
            }
            string strlist = string.Join(",", Arraylist);
            strlist = strlist.Replace(":", ",");
            string[] ArrayDistinct = strlist.Split(',').Where(x => x != null && !string.IsNullOrEmpty(x)).Select(x => x.Trim()).Distinct().ToArray();
            return string.Join(",", ArrayDistinct);
        }
        #endregion
    }
}