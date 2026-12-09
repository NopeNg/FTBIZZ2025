using System;
using System.Collections.Generic;
using System.Text;

namespace Share.Utilities
{
    public class FileDeleteRequest
    {
        public string Id { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;   // Đường dẫn đầy đủ trên FTP (Uri)
    }
    public class FileDeleteResult
    {
        public string Id { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;   // Đường dẫn đầy đủ trên FTP (Uri)
        public bool IsDeleted { get; set; }    // Trạng thái xóa thành công hay không
        public string Error { get; set; } = string.Empty;       // Lưu thông báo lỗi nếu có
    }
}
