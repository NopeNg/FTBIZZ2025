using System;
using System.Collections.Generic;
using System.Text;

namespace FTSvn.Bussiness.Fms
{
    using System.Collections.Concurrent;

    public class FileWatcherService
    {
        private readonly string _rootPath;
        private readonly FileSystemWatcher _watcher;
        // Dùng ConcurrentDictionary để lưu cache (đọc cực nhanh)
        private readonly ConcurrentDictionary<string, byte> _fileCache = new(StringComparer.OrdinalIgnoreCase);
        public string rootDocument => _rootPath;
        public FileWatcherService(string rootPath)
        {
            if (!Directory.Exists(rootPath))
            {
                // Tự tạo folder nếu chưa có
                Directory.CreateDirectory(rootPath);
            }
            _rootPath = rootPath;

            // 1. Warm-up: Quét toàn bộ thư mục một lần duy nhất lúc khởi động
            WarmUp();

            // 2. Setup Watcher: Theo dõi mọi thay đổi trong các thư mục con
            _watcher = new FileSystemWatcher(_rootPath)
            {
                NotifyFilter = NotifyFilters.FileName | NotifyFilters.DirectoryName,
                IncludeSubdirectories = true, // Quan trọng: theo dõi toàn bộ cây thư mục Năm/Tháng
                InternalBufferSize = 65536     // Buffer lớn để tránh mất sự kiện
            };

            // Đăng ký các sự kiện để cập nhật Cache
            _watcher.Created += (s, e) => _fileCache.TryAdd(e.FullPath, 1);
            _watcher.Deleted += (s, e) => _fileCache.TryRemove(e.FullPath, out _);
            _watcher.Renamed += (s, e) => {
                _fileCache.TryRemove(e.OldFullPath, out _);
                _fileCache.TryAdd(e.FullPath, 1);
            };

            _watcher.EnableRaisingEvents = true;
        }

        private void WarmUp()
        {
            // EnumerateFiles giúp liệt kê file hiệu quả hơn GetFiles
            var files = Directory.EnumerateFiles(_rootPath, "*.*", SearchOption.AllDirectories);
            foreach (var file in files)
            {
                _fileCache.TryAdd(file, 1);
            }
        }

        // Hàm API sẽ gọi cái này
        public bool FileExists(string fullPath)
        {
            // Kiểm tra trong RAM (tốc độ nano giây)
            return _fileCache.ContainsKey(fullPath);
        }
    }
}
