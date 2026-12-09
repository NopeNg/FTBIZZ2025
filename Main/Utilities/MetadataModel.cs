using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;
using System.Text;

namespace Main.Utilities
{
    public class PropertyExtra
    {
        public string Name { get; set; } = string.Empty;
        public string PropertyType { get; set; } = string.Empty;
        public string FullTypeName { get; set; } = string.Empty;
        public bool IsReadOnly { get; set; }
        public Type Type { get; set; } = typeof(string);
        public string? Alias { get; set; }
        public bool IsKey { get; set; }
    }
    public class MetadataModel
    {
        public string ModelName { get; set; } = string.Empty;
        public string TableName { get; set; } = string.Empty;
        public List<PropertyExtra> Properties { get; set; } = new List<PropertyExtra>();
        public Dictionary<string, PropertyExtra> PropertyMap { get; set; } = new();
        public Dictionary<string, string> Aliases { get; set; } = new();
    }

    public static class MetaDataForModel
    {
        // Đổi kiểu cache thành lưu thẳng MetadataModel luôn, thay vì chỉ lưu List<PropertyExtra>
        private static readonly ConcurrentDictionary<Type, MetadataModel> _metadataCache = new();
        public static MetadataModel GetMeta(Type type)
        {
            return _metadataCache.GetOrAdd(type, t =>
            {
                // Mọi thứ tính toán nặng nhọc chỉ chạy ĐÚNG 1 LẦN DUY NHẤT ở đây:
                var properties = (from p in t.GetProperties(BindingFlags.Instance | BindingFlags.Public)
                                  select new PropertyExtra
                                  {
                                      Name = p.Name,
                                      PropertyType = p.PropertyType.Name,
                                      FullTypeName = (p.PropertyType.FullName ?? ""),
                                      IsReadOnly = !p.CanWrite,
                                      Type = p.PropertyType,
                                      Alias = p.GetCustomAttribute<AliasAttribute>()?.Alias,
                                      IsKey = p.GetCustomAttribute<KeyAttribute>() != null
                                  }).ToList();

                var propMap = properties.ToDictionary(p => p.Name, p => p, StringComparer.OrdinalIgnoreCase);
                var aliases = properties.ToDictionary(
                    p => p.Name,
                    p => p.Alias ?? string.Empty,
                    StringComparer.OrdinalIgnoreCase
                );

                return new MetadataModel
                {
                    ModelName = t.Name,
                    TableName = t.GetCustomAttribute<TableAttribute>()?.Name ?? string.Empty,
                    Properties = properties,
                    PropertyMap = propMap,
                    Aliases = aliases
                };
            });
        }
        public static Type? GetPropertyType(this MetadataModel meta, string columnName)
        {
            return meta.PropertyMap.TryGetValue(columnName, out var propExtra) ? propExtra.Type : null;
        }
        public static Type? GetPropertyType(Type type, string columnName)
        {
            return GetMeta(type).GetPropertyType(columnName);
        }

        //private static readonly ConcurrentDictionary<Type, List<PropertyExtra>> _metadataTModel = new();
        //public static MetadataModel GetMeta(Type type)
        //{
        //    List<PropertyExtra> orAdd = _metadataTModel.GetOrAdd(type, (Type t) => (from p in t.GetProperties(BindingFlags.Instance | BindingFlags.Public)
        //        select new PropertyExtra
        //        {
        //            Name = p.Name,
        //            PropertyType = p.PropertyType.Name,
        //            FullTypeName = (p.PropertyType.FullName ?? ""),
        //            IsReadOnly = !p.CanWrite,
        //            Type = p.PropertyType,
        //            Alias = p.GetCustomAttribute<AliasAttribute>()?.Alias,
        //            IsKey = p.GetCustomAttribute<KeyAttribute>() != null
        //        }).ToList());
        //    // Tạo Dictionary từ List để phục vụ tra cứu O(1)
        //    var propMap = orAdd.ToDictionary(p => p.Name, p => p, StringComparer.OrdinalIgnoreCase);
        //    return new MetadataModel
        //    {
        //        ModelName = type.Name,
        //        TableName = type.GetCustomAttribute<TableAttribute>()?.Name ?? string.Empty,
        //        Properties = orAdd,
        //        PropertyMap = propMap,
        //        Aliases = orAdd.ToDictionary(
        //            p => p.Name,
        //            p => p.Alias ?? string.Empty,
        //            StringComparer.OrdinalIgnoreCase
        //        )
        //    };
        //}
    }

}
