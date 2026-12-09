using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Main.Utilities
{
    public static class ExceptionCache
    {
        private static readonly FieldInfo? _messageField;

        static ExceptionCache()
        {
            try
            {
                // Reflection chỉ chạy ĐÚNG 1 LẦN DUY NHẤT khi khởi động ứng dụng
                _messageField = typeof(Exception).GetField("_message", BindingFlags.Instance | BindingFlags.NonPublic);
            }
            catch
            {
                _messageField = null;
            }
        }

        public static void SetMessage(Exception ex, string newMessage)
        {
            if (_messageField != null && !string.IsNullOrEmpty(newMessage))
            {
                try
                {
                    _messageField.SetValue(ex, newMessage);
                }
                catch { }
            }
        }
    }
}
