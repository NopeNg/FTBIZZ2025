using System.Collections.Generic;
using System.Reflection;

namespace Main.Extensions
{
    public class DynamicComparer<T> : IComparer<T>
    {
        private readonly PropertyInfo _property;
        private readonly bool _descending;

        // Khởi tạo với tên thuộc tính và hướng sắp xếp
        public DynamicComparer(string propertyName, bool descending)
        {
            _property = typeof(T).GetProperty(propertyName)!;
            _descending = descending;

            if (_property == null)
            {
                throw new ArgumentException($"Thuộc tính '{propertyName}' không tồn tại trong kiểu {typeof(T).Name}");
            }
        }

        public int Compare(T? x, T? y)
        {
            // Sử dụng Reflection đơn giản để lấy giá trị thuộc tính
            object? xValue = _property.GetValue(x);
            object? yValue = _property.GetValue(y);

            // Ép kiểu sang IComparer (Ví dụ: string, int đều có IComparer)
            int result = Comparer<object>.Default.Compare(xValue, yValue);

            // Đảo ngược kết quả nếu là sắp xếp giảm dần
            return _descending ? -result : result;
        }
    }
}
