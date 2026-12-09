using System;
using System.Collections.Generic;
using System.Text;

namespace Main.Extensions
{
    public static class DateTimeExtensions
    {
        // --- CHO KIỂU DATETIME THƯỜNG ---

        /// <summary>
        /// Lấy thời điểm đầu ngày(00:00:00)
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public static DateTime Start(this DateTime date) => date.Date;

        /// <summary>
        /// Lấy thời điểm cuối ngày sát nút (23:59:59.9999999) để vét sạch dữ liệu khi dùng BETWEEN
        /// </summary>
        public static DateTime End(this DateTime date) => date.Date.AddDays(1).AddTicks(-1);


        // --- CHO KIỂU NULLABLE DATETIME? (Phòng hờ dữ liệu có thể null) ---

        /// <summary>
        /// Lấy đầu ngày cho DateTime? (trả về DBNull nếu null)
        /// </summary>
        public static object Start(this DateTime? date)
            => date.HasValue ? date.Value.Date : DBNull.Value;

        /// <summary>
        /// Lấy cuối ngày cho DateTime? (trả về DBNull nếu null)
        /// </summary>
        public static object End(this DateTime? date)
            => date.HasValue ? date.Value.Date.AddDays(1).AddTicks(-1) : DBNull.Value;
    }
}
