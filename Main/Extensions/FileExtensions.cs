using Microsoft.AspNetCore.StaticFiles;
using System;
using System.Collections.Generic;
using System.Text;

namespace Main.Extensions
{
    public static class FileExtensions
    {
        private static readonly FileExtensionContentTypeProvider _provider = new FileExtensionContentTypeProvider();

        public static string GetContentType(this FileInfo fileInfo)
        {
            if (_provider.TryGetContentType(fileInfo.Name, out string? contentType))
            {
                return contentType ?? "application/octet-stream";
            }
            return "application/octet-stream";
        }
    }
}
