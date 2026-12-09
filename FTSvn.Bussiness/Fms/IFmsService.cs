using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace FTSvn.Bussiness.Fms
{
    public interface IFmsService
    {
        Task<List<object>> ProcessUploadAsync(string module, HttpRequest request);
        Task<FileInfo> ProcessTransmitAsync(string module, HttpRequest request);
        Task<FileInfo> ProcessTransmitAsync(ClaimsPrincipal principal);
    }
    public class FmsService: IFmsService
    {
        private readonly ConcurrentDictionary<string, IFmsHandler> _handlerDict;

        public FmsService(IEnumerable<IFmsHandler> handlers)
        {
            // Khởi tạo Dictionary an toàn luồng từ danh sách các handler được DI inject vào
            _handlerDict = new ConcurrentDictionary<string, IFmsHandler>(
                handlers.ToDictionary(h => h.ModuleName, h => h)
            );
        }
        public async Task<List<object>> ProcessUploadAsync(string module, HttpRequest request)
        {
            // 1. Validate đường dẫn (Chống Path Traversal) và Truy xuất handler tồn tại
            if (string.IsNullOrWhiteSpace(module) || module.Contains("..") || !_handlerDict.TryGetValue(module, out var handler))
            {
                throw new Exception($"Module '{module}' không được hỗ trợ.");
            }
            // Gọi handler thực hiện lưu file
            return await handler.SaveFileAsync(module, request);
        }
        public async Task<FileInfo> ProcessTransmitAsync(string module, HttpRequest request)
        {
            // 1. Validate đường dẫn (Chống Path Traversal) và Truy xuất handler tồn tại
            if (string.IsNullOrWhiteSpace(module) || module.Contains("..") || !_handlerDict.TryGetValue(module, out var handler))
            {
                throw new Exception($"Module '{module}' không được hỗ trợ.");
            }
            // Gọi handler thực hiện lưu file
            return await handler.TransmitFileAsync(module, request);
        }
        public async Task<FileInfo> ProcessTransmitAsync(ClaimsPrincipal principal)
        {
            string? module = principal.FindFirst("module")?.Value;
            // 1. Validate đường dẫn (Chống Path Traversal) và Truy xuất handler tồn tại
            if (string.IsNullOrWhiteSpace(module) || module.Contains("..") || !_handlerDict.TryGetValue(module, out var handler))
            {
                throw new Exception($"Module '{module}' không được hỗ trợ.");
            }
            // Gọi handler thực hiện lưu file
            return await handler.TransmitFileAsync(principal);
        }
    }
}
