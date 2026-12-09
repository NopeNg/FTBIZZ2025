using System;
using System.Collections.Generic;
using System.Text;

namespace Main.Extensions
{
    public static class ByteImageExtensions
    {
        public static string GetContentType(this byte[] bytes)
        {
            if (bytes == null || bytes.Length < 4)
                return "image/png";

            // JPEG: bắt đầu bằng FF D8 FF
            if (bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF)
                return "image/jpeg";

            // PNG: bắt đầu bằng 89 50 4E 47
            if (bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47)
                return "image/png";

            // GIF: bắt đầu bằng GIF87a hoặc GIF89a (47 49 46)
            if (bytes[0] == 0x47 && bytes[1] == 0x49 && bytes[2] == 0x46)
                return "image/gif";

            // Bitmap (BMP): bắt đầu bằng BM (42 4D)
            if (bytes[0] == 0x42 && bytes[1] == 0x4D)
                return "image/bmp";

            // Mặc định nếu không khớp thì coi như PNG
            return "image/png";
        }
    }
}
