using Azure;
using Azure.Core;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Main.Extensions
{
    public static class RangeHeaderExtensions
    {
        public static bool IsValidRange(this IHeaderDictionary headers, long fileLength, int maxMB, out long start, out long end)
        {
            start = 0;
            end = 0;
            long maxBytes = (long)maxMB * 1024 * 1024;

            var rangeHeader = headers["Range"].ToString();
            if (string.IsNullOrEmpty(rangeHeader) || !rangeHeader.StartsWith("bytes="))
                return false;

            var parts = rangeHeader.Substring("bytes=".Length).Split('-');

            if (!long.TryParse(parts[0], out start))
                return false;

            bool hasEnd = parts.Length > 1 && long.TryParse(parts[1], out end);

            // --- LOGIC MỚI THEO YÊU CẦU ---

            // Trường hợp không có end (ví dụ: bytes=0-)
            if (!hasEnd)
            {
                // Nếu file nhỏ hơn hoặc bằng giới hạn -> Cho phép tải hết
                if (fileLength <= maxBytes)
                {
                    end = fileLength - 1;
                    return true;
                }
                // Nếu file lớn hơn giới hạn -> Chặn vì không chỉ định rõ 'end' (không cho tải lửng lơ)
                else
                {
                    return false;
                }
            }

            // Trường hợp có end (ví dụ: bytes=0-5242880)
            long requestSize = end - start;
            if (requestSize > maxBytes || requestSize <= 0)
                return false;

            return true;
        }
        public static (bool IsSuccess, int StatusCode, long Start, long End) ValidateRange(this HttpRequest request, HttpResponse response, long fileLength, int maxMB)
        {
            long maxBytes = (long)maxMB * 1024 * 1024;
            var rangeHeader = request.Headers["Range"].ToString();

            // 1. Cú lừa 206: Nếu không có header Range
            if (string.IsNullOrEmpty(rangeHeader))
            {
                response.Headers.Append("Accept-Ranges", "bytes");
                response.Headers.Append("Content-Length", fileLength.ToString());
                return (false, StatusCodes.Status206PartialContent, 0, 0);
            }

            // 2. Kiểm tra định dạng
            if (!rangeHeader.StartsWith("bytes="))
                return (false, StatusCodes.Status416RequestedRangeNotSatisfiable, 0, 0);

            // 3. Parse Start và End
            long start = 0;
            long end = 0;
            var parts = rangeHeader.Substring("bytes=".Length).Split('-');

            if (!long.TryParse(parts[0], out start))
                return (false, StatusCodes.Status416RequestedRangeNotSatisfiable, 0, 0);

            bool hasEnd = parts.Length > 1 && long.TryParse(parts[1], out end);

            // 4. Logic kiểm tra End
            if (!hasEnd)
            {
                // Không có end (bytes=0-)
                if (fileLength <= maxBytes)
                {
                    end = fileLength - 1;
                    return (true, StatusCodes.Status200OK, start, end);
                }
                else
                {
                    // File quá lớn mà không chỉ định end -> Chặn
                    return (false, StatusCodes.Status416RequestedRangeNotSatisfiable, 0, 0);
                }
            }

            // Trường hợp có end (bytes=0-5242880)
            long requestSize = end - start;
            if (requestSize > maxBytes || requestSize <= 0)
                return (false, StatusCodes.Status416RequestedRangeNotSatisfiable, 0, 0);

            // Trả về thành công kèm theo Start và End đã được gán giá trị
            return (true, StatusCodes.Status200OK, start, end);
        }
        public static (bool IsSuccess, int StatusCode, long Start, long End) ValidateRange(this HttpRequest request, HttpResponse response, long fileLength)
        {
            var rangeHeader = request.Headers["Range"].ToString();
            // 1. Trường hợp không có Range -> "Cú lừa 206"
            if (string.IsNullOrEmpty(rangeHeader))
            {
                response.Headers.Append("Accept-Ranges", "bytes");
                response.Headers.Append("Content-Range", $"bytes */{(long)fileLength}");
                response.ContentLength = (long)fileLength;
                /* Ép buộc trả lỗi 206 (Partial Content) nhưng với size 0 => ép ContentLength = 0 để trình duyệt nhận diện và tự động tải lần 2  
                * Cấm trả ra nội dung, tin nhắn hoặc lỗi bên trong StatusCode => để trình duyệt nhận biết có file tồn tại và truyền Ranges và tự động load lại.
                * Nếu trả ra nội dung vào StatusCode thì file tải xuống sẽ hỏng.
                * Trình duyệt sẽ nhận được thông tin file (tên, size) và hiểu là "Ok, file này có tồn tại"
                * Nhưng nó chưa nhận được 1 byte nào cả!
                */
                return (false, StatusCodes.Status206PartialContent, 0, 0);
            }

            // 2. Kiểm tra format "bytes="
            if (!rangeHeader.StartsWith("bytes="))
                return (false, StatusCodes.Status416RequestedRangeNotSatisfiable, 0, 0);

            // 3. Parse Start & End
            long start = 0;
            long end = fileLength - 1; // Mặc định là hết file
            var parts = rangeHeader.Substring("bytes=".Length).Split('-');

            // Parse Start
            if (!long.TryParse(parts[0], out start) || start < 0 || start >= fileLength)
                return (false, StatusCodes.Status416RequestedRangeNotSatisfiable, 0, 0);

            // Parse End (nếu có)
            if (parts.Length > 1 && !string.IsNullOrEmpty(parts[1]))
            {
                if (!long.TryParse(parts[1], out end) || end < start || end >= fileLength)
                    return (false, StatusCodes.Status416RequestedRangeNotSatisfiable, 0, 0);
            }
            // 4. Trả về thành công với start và end đã xác định
            return (true, StatusCodes.Status200OK, start, end);
        }

    }
}
