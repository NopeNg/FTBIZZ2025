using FTSvn.Data.Entities.Log;
using Main;
using Main.Dtos;
using Main.Extensions;
using Main.Utilities;
using Mapster;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;
using Share.Bridge;
using Share.Constants;
using Share.Utilities;
using System.Collections;
using System.Collections.Concurrent;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Data.Common;
using System.Net;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
//using static axRazor.Components.AxComboBox;
using static FTSvn.Data.Repositories.Hrm.Hr.Hr_Employee_Info_ViewRepository;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FTSvn.Data.Repositories
{
    public class Repository<TEntity> : IRepository<TEntity> where TEntity : class, new()
    {
        protected FTSMain _ftsMain;
        protected string IdField { get; } = default!;
        protected string TableName { get; } = default!;
        IConfiguration IRepository<TEntity>._config => _ftsMain._configuration;
        SystemVar IRepository<TEntity>._systemVar => _ftsMain.systemVar;
        string IRepository<TEntity>.IdField => IdField;
        string IRepository<TEntity>.TableName => TableName;

        #region Bộ RAM Cache Tĩnh Cô Lập Theo Từng Loại TEntity
        // TẬN DỤNG THÊM: Biến static để lưu PropertyInfo của khóa chính 
        // Phục vụ cho khối catch dò lỗi bốc Value siêu tốc sau này nếu cần
        //private readonly PropertyInfo? _pkPropertyInfo;
        private static readonly string _cachedTableName;
        private static readonly string _cachedIdField;
        private static readonly PropertyInfo? _cachedPkPropertyInfo;
        private static Dictionary<string, ColumnMetadata>? _columnMetadataCache;
        private static readonly object _lock = new();
        private static List<string>? _cachedColumnNames; 
        private static readonly PropertyInfo[] _cachedProperties;

        // Static Constructor: Chỉ chạy đúng 1 lần duy nhất trong đời của mỗi TEntity khi ứng dụng khởi chạy
        // Giải quyết triệt để bài toán High Concurrency (nhiều user vào cùng lúc)
        static Repository()
        {
            // 1. Quét tên bảng từ Attribute [Table]
            TableAttribute? tableAttribute = typeof(TEntity).GetCustomAttribute<TableAttribute>();
            _cachedTableName = (tableAttribute != null && !string.IsNullOrEmpty(tableAttribute.Name))
                ? tableAttribute.Name
                : string.Empty;

            // 2. Quét tìm Property của khóa chính dựa trên nhãn [Key]
            _cachedPkPropertyInfo = typeof(TEntity).GetProperties().FirstOrDefault(p => p.GetCustomAttribute<KeyAttribute>() != null);
            _cachedIdField = _cachedPkPropertyInfo != null ? _cachedPkPropertyInfo.Name : string.Empty;
            _cachedProperties = typeof(TEntity).GetProperties(BindingFlags.Public | BindingFlags.Instance);
        }

        #endregion

        public Repository(FTSMain FtsMain)
        {
            _ftsMain = FtsMain;
            // Tất cả các Request sau này của mọi User chỉ tốn chi phí gán biến từ RAM tĩnh sang, KHÔNG quét lại Reflection nữa!
            TableName = _cachedTableName;
            IdField = _cachedIdField;
            //_pkPropertyInfo = _cachedPkPropertyInfo;
        }

        

        #region Cơ chế Cache Tĩnh biệt lập theo từng Entity (O(1) Memory Lock)
        /// <summary>
        /// Lấy danh sách tên thuộc tính (cột) siêu tốc từ vùng nhớ tĩnh RAM
        /// </summary>
        private List<string> GetColumnNames()
        {
            // Nếu bảng này đã từng chạy qua 1 lần, lấy thẳng List tên cột từ RAM ra trong 0.000001 giây
            if (_cachedColumnNames != null) return _cachedColumnNames;

            // Quét Reflection đúng 1 lần duy nhất trong đời của bảng này khi User đầu tiên kích hoạt
            _cachedColumnNames = typeof(TEntity)
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.CanRead)
                .Select(p => p.Name)
                .ToList();

            return _cachedColumnNames;
        }
        

        /// <summary>
        /// Hàm đọc DB thật (Hàm private nội bộ phụ vụ cho hàm Get trên)
        /// </summary>
        private async Task<Dictionary<string, ColumnMetadata>> LoadMetadata()
        {
            var tempCache = new Dictionary<string, ColumnMetadata>(StringComparer.OrdinalIgnoreCase);
            try
            {
                if (string.IsNullOrEmpty(TableName))
                    throw new InvalidOperationException("MSG_TABLE_NAME_INVALID");

                // Quét cấu trúc thực tế của bảng từ sys.columns
                string sql = @"
                    SELECT 
                        c.name AS ColumnName,
                        t.name AS DataType,
                        CASE 
                            WHEN t.name IN ('nvarchar', 'nchar') AND c.max_length != -1 THEN c.max_length / 2
                            ELSE c.max_length
                        END AS MaxLength,
                        c.is_nullable AS IsNullable,
                        d.definition AS DefaultValue
                    FROM sys.columns c
                    INNER JOIN sys.types t ON c.user_type_id = t.user_type_id
                    LEFT JOIN sys.default_constraints d ON c.default_object_id = d.object_id
                    WHERE c.object_id = OBJECT_ID(@TableName);
                ";

                DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
                _ftsMain.DbMain.AddParameter(cmd, "TableName", DbType.String, this.TableName);
                List<ColumnMetadata> entities = await _ftsMain.DbMain.LoadEntitiesAsync<ColumnMetadata>(cmd);

                // 2. Duyệt qua danh sách entities vừa lấy được để nạp vào Dictionary Cache
                if (entities != null)
                {
                    foreach (var row in entities)
                    {
                        // Nếu NVARCHAR(MAX) hoặc VARCHAR(MAX) dưới DB trả về -1 -> Quy ước int.MaxValue
                        if (row.MaxLength == -1) 
                            row.MaxLength = int.MaxValue;

                        if (!string.IsNullOrEmpty(row.DefaultValue))
                        {
                            // Dọn sạch dấu ngoặc ngay tại gốc khi nạp cấu trúc bảng
                            row.DefaultValue = row.DefaultValue.Replace("(", "").Replace(")", "").Replace("'", "").Trim();
                        }
                        tempCache[row.ColumnName] = row;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
            return tempCache;
        }
        /// <summary>
        /// Hàm bốc lẻ từng cột ra xài (Hàm ĐỒNG BỘ thuần túy, tốc độ nano-giây vì chỉ đọc RAM)
        /// </summary>
        public ColumnMetadata? GetColumnMetadata(string columnName)
        {
            if (_columnMetadataCache != null && _columnMetadataCache.TryGetValue(columnName, out var meta))
            {
                return meta;
            }
            return null;
        }
        /// <summary>
        /// Hàm này chỉ bị gọi khi User ấn nút LƯU (Insert/Update) dưới tầng Service.
        /// Lazy Load: Cần mới nạp, nạp 1 lần dùng mãi mãi.
        /// </summary>
        /// <summary>
        /// Hàm bảo đảm Cache đã được nạp đầy đủ. 
        /// Thằng nào gọi cũng được, nếu có rồi thì lướt qua, chưa có thì nạp.
        /// </summary>
        public async Task EnsureMetadata()
        {
            // Lớp bảo vệ 1: RAM đã có hàng rồi thì biến ngay, mất 0 mili-giây
            if (_columnMetadataCache != null && _columnMetadataCache.Count > 0) return;

            bool isFirstThread = false;

            lock (_lock)
            {
                // Double-check bọc lót
                if (_columnMetadataCache != null && _columnMetadataCache.Count > 0) return;

                if (_columnMetadataCache == null || _columnMetadataCache.Count == 0)
                {
                    _columnMetadataCache = new Dictionary<string, ColumnMetadata>(StringComparer.OrdinalIgnoreCase);
                    isFirstThread = true;
                }
            }

            if (isFirstThread)
            {
                try
                {
                    // Đi cày DB đổ vào biến tạm
                    var dbData = await LoadMetadata();

                    lock (_lock)
                    {
                        _columnMetadataCache = dbData;
                    }
                }
                catch (Exception)
                {
                    lock (_lock)
                    {
                        _columnMetadataCache = null; // Toang thì reset để lượt sau nạp lại
                    }
                    throw; // Ném lỗi dừng app
                }
            }
            else
            {
                // Thằng đến sau ngồi đợi thằng đầu tiên nạp xong xuôi rồi mới cho đi tiếp
                int retry = 0;
                while ((_columnMetadataCache == null || _columnMetadataCache.Count == 0) && retry < 50)
                {
                    await Task.Delay(100);
                    retry++;
                }

                if (_columnMetadataCache == null || _columnMetadataCache.Count == 0)
                    throw new Exception($"Không thể nạp Metadata cho bảng [{this.TableName}]!");
            }
        }
        private (List<ColumnMetadata> all, List<ColumnMetadata> target) GetColumnLists(IEnumerable<PropertyInfo> properties, List<string> updateColumns)
        {
            var allDbColumns = new List<ColumnMetadata>();
            var targetUpdateColumns = new List<ColumnMetadata>();

            foreach (var prop in properties)
            {
                ColumnMetadata? meta = GetColumnMetadata(prop.Name);
                if (meta == null) continue;

                allDbColumns.Add(meta);

                if (updateColumns.Contains(prop.Name, StringComparer.OrdinalIgnoreCase) &&
                    !prop.Name.Equals(IdField, StringComparison.OrdinalIgnoreCase))
                {
                    targetUpdateColumns.Add(meta);
                }
            }

            return (allDbColumns, targetUpdateColumns);
        }
        public string GetJsonSchemaWith(List<ColumnMetadata> allDbColumns, List<string>? updateColumns = null)
        {
            var columnsToProcess = (updateColumns != null)
                ? allDbColumns.Where(c => updateColumns.Contains(c.ColumnName, StringComparer.OrdinalIgnoreCase) || c.ColumnName.Equals(this.IdField, StringComparison.OrdinalIgnoreCase)).ToList()
                : allDbColumns;

            return string.Join(",\n\t\t\t\t", columnsToProcess.Select(c =>
            {
                // Trim để tránh trường hợp dữ liệu Metadata có dấu cách thừa
                string dataType = c.DataType.Trim();
                string dtLower = dataType.ToLower();
                string dataTypeWithLength = dataType;

                if (dtLower.Contains("char") || dtLower.Contains("text"))
                {
                    if (dtLower.Contains("text"))
                    {
                        dataTypeWithLength = dtLower.StartsWith("n") ? "nvarchar(MAX)" : "varchar(MAX)";
                    }
                    else if (c.MaxLength == -1 || c.MaxLength > 4000)
                    {
                        dataTypeWithLength = $"{dataType}(MAX)";
                    }
                    else if (c.MaxLength > 0)
                    {
                        dataTypeWithLength = $"{dataType}({c.MaxLength})";
                    }
                }
                else if (dtLower == "image")
                {
                    dataTypeWithLength = "varbinary(MAX)";
                }
                //else if (dtLower == "sql_variant")
                //{
                //    dataTypeWithLength = "nvarchar(MAX)";
                //}
                return $"[{c.ColumnName}] {dataTypeWithLength} '$.{c.ColumnName}'";
            }));
        }
        /// <summary>
        /// Tính toán BatchSize dựa trên số lượng cột thực tế có mặt trong dữ liệu
        /// </summary>
        /// <param name="columnCount">Số lượng cột sẽ được đẩy vào JSON</param>
        /// <returns>BatchSize tối ưu trong khoảng [100 - 5000]</returns>
        private int GetBatchSize(int columnCount)
        {
            // Bảo hiểm: Nếu không có cột nào hoặc list null, trả về giá trị an toàn
            if (columnCount <= 0) return 1000;
            // Tính toán ngưỡng 150.000 cells (tổng ô dữ liệu an toàn cho SQL Server)
            int batchSize = 150000 / columnCount;
            // Giới hạn trong khoảng [100, 5000]
            return Math.Clamp(batchSize, 100, 5000);
        }
        #endregion

        /// <summary>
        /// Hàm trung tạo Transaction
        /// </summary>
        /// <returns></returns>
        public async Task<DbTransaction> BeginTransactionAsync()
        {
            // Gọi DbMain mở transaction lấy lên tầng service
            return await _ftsMain.DbMain.BeginTransactionAsync();
        }

        /// <summary>
        /// Hàm trung chuyển lệnh Commit từ Service xuống DbMain
        /// </summary>
        /// <param name="tran">Đối tượng transaction cục bộ do Service truyền xuống</param>
        public async Task CommitTransactionAsync(DbTransaction tran)
        {
            // Truyền cục trans của Request này vào cho DbMain xử lý commit và giải phóng tài nguyên
            await _ftsMain.DbMain.CommitTransactionAsync(tran);
        }

        /// <summary>
        /// Hàm trung chuyển lệnh Rollback từ Service xuống DbMain
        /// </summary>
        /// <param name="tran">Đối tượng transaction cục bộ do Service truyền xuống</param>
        public async Task RollbackTransactionAsync(DbTransaction tran)
        {
            // Truyền cục trans của Request này vào cho DbMain xử lý hủy thao tác
            await _ftsMain.DbMain.RollbackTransactionAsync(tran);
        }

        #region Hàm liên quan Convert kiểu dữ liệu 
        /// <summary>
        /// Hàm trả về DbType của IdField
        /// </summary>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        protected DbType GetIdFieldDbType()
        {
            // 1. Lấy kiểu Type của thuộc tính (Logic đã có)
            PropertyInfo? property = typeof(TEntity).GetProperty(IdField, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

            if (property == null)
            {
                throw new InvalidOperationException($"The property '{IdField}' was not found in entity '{typeof(TEntity).Name}'.");
            }

            Type type = property.PropertyType;

            // Xử lý kiểu Nullable
            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
            {
                type = Nullable.GetUnderlyingType(type)!;
            }

            // 2. Ánh xạ (Mapping) từ Type C# sang DbType
            return MapTypeToDbType(type);
        }
        /// <summary>
        /// Hàm mapping Type C# sang DbType
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        /// <exception cref="NotSupportedException"></exception>
        private DbType MapTypeToDbType(Type type)
        {
            if (type == typeof(string)) return DbType.String;
            if (type == typeof(int)) return DbType.Int32;
            if (type == typeof(long)) return DbType.Int64;
            if (type == typeof(decimal)) return DbType.Decimal;
            if (type == typeof(double)) return DbType.Double;
            if (type == typeof(float)) return DbType.Single;
            if (type == typeof(DateTime)) return DbType.DateTime;
            if (type == typeof(bool)) return DbType.Boolean;
            if (type == typeof(Guid)) return DbType.Guid;
            // Thêm các kiểu khác nếu cần

            throw new NotSupportedException($"Type '{type.FullName}' is not supported for DbType mapping.");
        }
        /// <summary>
        /// Hàm trả về kiểu dữ liệu SQL tương ứng với kiểu Property trong C#
        /// </summary>
        /// <param name="propertyType"></param>
        /// <returns></returns>
        private static string GetSqlDataType(Type propertyType)
        {
            // Xử lý kiểu Nullable (ví dụ: int? -> int)
            var underlyingType = Nullable.GetUnderlyingType(propertyType) ?? propertyType;
            if (underlyingType == typeof(Guid))
                return "uniqueidentifier";
            if (underlyingType == typeof(Int16))
                return "smallint";
            if (underlyingType == typeof(int))
                return "INT";
            if (underlyingType == typeof(BigInt))
                return "BIGINT";
            if (underlyingType == typeof(string))
                return "NVARCHAR(MAX)"; // Sử dụng MAX cho linh hoạt, hoặc 4000/1000
            if (underlyingType == typeof(decimal))
                return "DECIMAL(18, 2)";
            if (underlyingType == typeof(double))
                return "money";
            if (underlyingType == typeof(float))
                return "FLOAT";
            if (underlyingType == typeof(bool))
                return "BIT";
            if (underlyingType == typeof(DateTime))
                return "DATETIME2";
            // Thêm các kiểu dữ liệu khác tùy theo nhu cầu của bạn

            // Mặc định hoặc báo lỗi nếu không tìm thấy kiểu
            return "NVARCHAR(MAX)";
        }
        #endregion

        #region Hàm CheckRules cho data Repository
        public async Task CheckDataRules(List<TEntity> entities)
        {
            if (entities == null || !entities.Any())
                return;
            if (string.IsNullOrEmpty(TableName))
                throw new InvalidOperationException("MSG_TABLE_NAME_INVALID");
            if (string.IsNullOrEmpty(IdField))
                throw new InvalidOperationException("MSG_ID_FIELD_INVALID");

            // 1. Đảm bảo toàn bộ cấu trúc bảng dưới DB đã được đưa lên RAM Cache
            await EnsureMetadata();

            // 2. Bốc mảng thuộc tính C# đã được cache tĩnh từ trước
            var properties = _cachedProperties;

            foreach (var entity in entities)
            {
                if (_cachedPkPropertyInfo != null)
                {
                    object? pk = _cachedPkPropertyInfo.GetValue(entity);

                    if (pk == null || (pk is string s && string.IsNullOrWhiteSpace(s)))
                        throw new Exception($"MSG_PRIMARY_KEY_REQUIRED_{_cachedIdField}");
                }
                foreach (var prop in properties)
                {
                    // Kiểm tra xem thuộc tính trong Code C# này có tương ứng với cột nào dưới DB không
                    ColumnMetadata? dbMeta = GetColumnMetadata(prop.Name);
                    if (dbMeta == null) continue; // Thuộc tính ảo không mapped với DB -> Bỏ qua

                    // Lấy giá trị thực tế hiện tại của Object truyền từ UI lên
                    var val = prop.GetValue(entity);
                    string? valStr = null;

                    // TỐI ƯU 1: Ép kiểu an toàn bằng "as string" để lấy con trỏ chuỗi có sẵn.
                    // Tuyệt đối không dùng val.ToString() ở đây vì nó đẻ ra object string mới trên Heap.
                    if (prop.PropertyType == typeof(string))
                    {
                        valStr = val as string;
                    }

                    // ==========================================
                    // QUY TẮC 1: XỬ LÝ DỮ LIỆU KHI ĐANG BỊ NULL HOẶC TRỐNG RỖNG
                    // ==========================================
                    // TỐI ƯU 2: Thay string.IsNullOrWhiteSpace(val.ToString()) bằng biến valStr đã ép kiểu an toàn
                    if (val == null || (valStr != null && string.IsNullOrWhiteSpace(valStr)))
                    {
                        // Thằng nào DB cho phép NULL -> Giữ nguyên giá trị null, bỏ qua
                        if (dbMeta.IsNullable) continue;

                        // THẰNG NÀO CẤM NULL (NOT NULL) -> Bắt đầu ép kiểu dữ liệu mặc định hệ thống
                        // Kịch bản A: Thuộc tính kiểu Chuỗi (String) -> Ép thành chuỗi rỗng
                        if (prop.PropertyType == typeof(string))
                        {
                            prop.SetValue(entity, string.Empty);
                            valStr = string.Empty; // Cập nhật luôn để tí xuống Quy tắc 2 xài tiếp
                        }
                        // Kịch bản B: Thuộc tính kiểu Ngày tháng (DateTime)
                        else if (prop.PropertyType == typeof(DateTime) || prop.PropertyType == typeof(DateTime?))
                        {
                            prop.SetValue(entity, DateTime.Now);
                        }
                        // Kịch bản C: Thuộc tính kiểu Số (int, long, decimal, double, short...)
                        else if (IsNumericType(prop.PropertyType))
                        {
                            int numericDefault = 0;

                            // TỐI ƯU 3: Đập bỏ toàn bộ đống .Replace().Trim() sinh rác ở đây!
                            // Vì dbMeta.DefaultValue dưới Repo đã được dọn sạch bong từ trước rồi (ví dụ: chỉ còn chuỗi "0" hoặc "1").
                            if (!string.IsNullOrEmpty(dbMeta.DefaultValue))
                            {
                                int.TryParse(dbMeta.DefaultValue, out numericDefault);
                            }

                            // Ép kiểu động chuẩn xác theo Type của C#
                            object finalNumericValue = Convert.ChangeType(numericDefault, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
                            prop.SetValue(entity, finalNumericValue);
                        }

                        // Cập nhật lại biến val sau khi đã fill dữ liệu mặc định xong xuôi
                        val = prop.GetValue(entity);
                    }

                    // ==========================================
                    // QUY TẮC 2: KIỂM TRA ĐỘ DÀI
                    // ==========================================
                    if (prop.PropertyType == typeof(string))
                    {
                        // Nếu nãy giờ luồng dữ liệu không bị null (không chạy vào Quy tắc 1) thì valStr vẫn đang null.
                        // Ta gán lại bằng ép kiểu an toàn để lấy độ dài.
                        if (valStr == null && val != null)
                        {
                            valStr = val as string;
                        }

                        // Nếu độ dài chuỗi thực tế vượt quá thiết kế của Database -> Bắn lỗi dừng hàm lập tức!
                        if (valStr != null && valStr.Length > dbMeta.MaxLength)
                        {
                            throw new Exception($"MSG_MAX_LENGTH_LIMIT_{prop.Name}_{dbMeta.MaxLength}");
                        }
                    }
                }
            }
        }
        /// <summary>
        /// Hàm phụ trợ kiểm tra xem một Type thuộc tính C# có phải là kiểu số hay không
        /// </summary>
        private bool IsNumericType(Type type)
        {
            Type actualType = Nullable.GetUnderlyingType(type) ?? type;
            switch (Type.GetTypeCode(actualType))
            {
                case TypeCode.Byte:
                case TypeCode.SByte:
                case TypeCode.UInt16:
                case TypeCode.UInt32:
                case TypeCode.UInt64:
                case TypeCode.Int16:
                case TypeCode.Int32:
                case TypeCode.Int64:
                case TypeCode.Decimal:
                case TypeCode.Double:
                case TypeCode.Single:
                    return true;
                default:
                    return false;
            }
        }
        #endregion

        #region Hàm liên quan bật/tắt cờ lệnh SessionContext
        /// <summary>
        /// Hàm gốc giao tiếp với DB
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="tran"></param>
        /// <returns></returns>
        public virtual async Task SetSessionContextAsync(string key, object? value, DbTransaction? tran = null)
        {
            string sql = "EXEC sp_set_session_context @key = @pKey, @value = @pValue;";
            using DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql, CommandType.Text, tran);

            _ftsMain.DbMain.AddParameter(cmd, "@pKey", DbType.String, key);
            _ftsMain.DbMain.AddParameter(cmd, "@pValue", DbType.Object, value ?? DBNull.Value);

            await _ftsMain.DbMain.ExecuteScalarAsync(cmd, tran);
        }
        public virtual async Task SkipTrackerOnAsync(DbTransaction? tran = null)
        {
            await SetSessionContextAsync("SkipTracker", 1, tran);
        }

        // Hàm chuyên dụng tắt cờ SkipTracker (Off)
        public virtual async Task SkipTrackerOffAsync(DbTransaction? tran = null)
        {
            await SetSessionContextAsync("SkipTracker", 0, tran);
        }
        #endregion

        #region Hàm liên quan Insert dữ liệu
        public virtual async Task<int> Insert(TEntity entity, DbTransaction? tran = null)
        {
            if (entity == null) return 0;

            // Gom đối tượng đơn lẻ vào List tạm để xài chung lõi OPENJSON phía dưới
            return await Insert(new List<TEntity> { entity }, tran);
        }
        /// <summary>
        /// Hàm Bulk Insert bằng OPENJSON - Viết gọn bằng dạng chuỗi $@""
        /// </summary>
        public virtual async Task<int> Insert(List<TEntity> entities, DbTransaction? tran = null)
        {
            // 1. KIỂM TRA AN TOÀN ĐẦU VÀO
            if (entities == null || !entities.Any()) return 0;
            int totalInserted = 0;
            try
            {
                await this.CheckDataRules(entities);
                // 2. Lấy toàn bộ danh sách thuộc tính từ RAM Cache tĩnh nội bộ để tính toán batch size
                var properties = _cachedProperties;

                // 3. LẤY METADATA CỦA TOÀN BỘ CỘT ĐỂ DỰNG SCHEMA (Bỏ qua cột ảo)
                var (allDbColumns, _) = GetColumnLists(_cachedProperties, new List<string>());
                if (!allDbColumns.Any()) 
                    throw new InvalidOperationException("Không tìm thấy cấu trúc cột hợp lệ để thực hiện INSERT.");

                // 4. Thuật toán van điều áp: Giữ tổng số ô dữ liệu 1 mẻ quanh mức 150.000 cells
                int batchSize = GetBatchSize(allDbColumns.Count);

                /* 5. DỰNG CẤU TRÚC ĐỊNH NGHĨA KIỂU DỮ LIỆU ĐỂ PHÁ VỠ GIỚI HẠN KÝ TỰ. Kết quả ra dạng: [Ma_KH] NVARCHAR(50) '$.Ma_KH', [GhiChu] NVARCHAR(MAX) '$.GhiChu' */
                string jsonSchemaWith = GetJsonSchemaWith(allDbColumns);
                string targetColumns = string.Join(", ", allDbColumns.Select(c => $"[{c.ColumnName}]"));
                string sourceValues = string.Join(", ", allDbColumns.Select(c => $"[{c.ColumnName}]"));

                string sql = $@"
                    SET NOCOUNT ON;
                    INSERT INTO {TableName} ({targetColumns})
                    SELECT {sourceValues}
                    FROM OPENJSON(@JsonData)
                    WITH (
                        {jsonSchemaWith}
                    );
                    SELECT @@ROWCOUNT;
                ";
                // Gọt sạch toàn bộ xuống dòng và khoảng trắng thụt lề bậy bạ trước khi bắn xuống DB
                sql = System.Text.RegularExpressions.Regex.Replace(sql, @"\s+", " ").Trim();

                for (int i = 0; i < entities.Count; i += batchSize)
                {
                    // Tính toán số lượng bản ghi thực tế còn lại của mẻ này
                    int currentBatchSize = Math.Min(batchSize, entities.Count - i);
                    // SIÊU TỐI ƯU: Bốc thẳng vùng nhớ RAM, không sinh rác bộ nhớ Heap
                    List<TEntity> batch = entities.GetRange(i, currentBatchSize);

                    using DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql, CommandType.Text, tran);
                    string jsonData = batch.SerializeWith<TEntity>();
                    _ftsMain.DbMain.AddParameter(cmd, "@JsonData", DbType.String, jsonData);

                    object? result = await _ftsMain.DbMain.ExecuteScalarAsync(cmd, tran);
                    if (result != null && int.TryParse(result.ToString(), out int count))
                    {
                        totalInserted += count;
                    }
                }
                return totalInserted;
            }
            catch (Exception ex)
            {
                string errorMessage = ex.Message;
                Match match = Regex.Match(errorMessage, @"duplicate key value is \((.*?)\)", RegexOptions.IgnoreCase);
                if (match.Success && match.Groups.Count > 1)
                {
                    throw new Exception($"Lỗi trùng khóa chính! Giá trị '{match.Groups[1].Value}' đã tồn tại trong hệ thống.", ex);
                }
                throw;
            }
        }
        #endregion

        #region Hàm liên quan Update Set dữ liệu
        public virtual async Task<int> Update(TEntity entity, DbTransaction? tran = null)
        {
            if (entity == null) return 0;
            return await Update(new List<TEntity> { entity }, tran);
        }
        /// <summary>
        /// PHIÊN BẢN 1: Hàm Update mặc định (Cập nhật toàn bộ các cột thường của bảng)
        /// Dùng cho các màn hình sửa trọn vẹn cả Form dữ liệu
        /// </summary>
        public virtual async Task<int> Update(List<TEntity> entities, DbTransaction? tran = null)
        {
            // 1. Kiểm tra an toàn đầu vào
            if (entities == null || !entities.Any()) return 0;

            // 2. Lấy toàn bộ danh sách tên cột từ RAM Cache tĩnh đã tối ưu ở Constructor/Static
            List<string> allColumns = GetColumnNames();

            // 3. Lọc bỏ cột khóa chính (IdField), chỉ giữ lại các cột thường để cập nhật
            List<string> normalColumns = allColumns
                .Where(c => !c.Equals(IdField, StringComparison.OrdinalIgnoreCase))
                .ToList();

            // 4. Chuyển tiếp toàn bộ sang hàm Overload chỉ định cột xử lý cuốn chiếu băm mẻ + bắt lỗi khoanh vùng
            return await Update(entities, normalColumns, tran);
        }
        /// <summary>
        /// Hàm Bulk Update Chỉ Định Cột Cụ Thể (Tối ưu hóa, gọn gàng và bắt lỗi theo mẻ)
        /// </summary>
        public virtual async Task<int> Update(List<TEntity> entities, List<string> updateColumns, DbTransaction? tran = null)
        {
            // 1. KIỂM TRA AN TOÀN ĐẦU VÀO
            if (entities == null || !entities.Any()) 
                return 0;
            if (updateColumns == null || !updateColumns.Any()) 
                throw new ArgumentException("MSG_UPDATE_COLUMN_INVALID");

            int totalUpdated = 0;
            try
            {
                await this.CheckDataRules(entities);

                // 2. LỌC RIÊNG DANH SÁCH CỘT ĐƯỢC PHÉP UPDATE (Bỏ qua khóa chính, lấy kèm DataType)
                var (allDbColumns, targetUpdateColumns) = GetColumnLists(_cachedProperties, updateColumns);
                if (!targetUpdateColumns.Any()) 
                    throw new InvalidOperationException("MGS_TARGET_UPDATE_COLUMN_INVALID");

                // 3. Xuất ra list cột updateColumnsExtra chính xác có tồn tại mà không phải cột truyền vào (updateColumns)
                List<string> updateColumnsExtra = targetUpdateColumns.Select(c => c.ColumnName).ToList();
                // 4. Xuất ra list cột extraColumns = targetUpdateColumns + primaryKey
                List<string> extraColumns = new List<string>(updateColumnsExtra);
                if (!extraColumns.Contains(_cachedIdField, StringComparer.OrdinalIgnoreCase))
                {
                    extraColumns.Add(_cachedIdField);
                }
                // 4. Cho phép Gọt bớt dữ liệu nếu số cột extraColumns > 0 VÀ rate < 70%
                bool shouldExtra = extraColumns.Count > 0 && ((double)extraColumns.Count / _cachedProperties.Count()) < 0.7;

                // 5. Thuật toán van điều áp: Giữ tổng số ô dữ liệu 1 mẻ quanh mức 150.000 cells
                int batchSize = GetBatchSize(extraColumns.Count);

                // 6. DỰNG CẤU TRÚC ĐỊNH NGHĨA KIỂU DỮ LIỆU ĐỂ PHÁ VỠ GIỚI HẠN KÝ TỰ
                string jsonSchemaWith = GetJsonSchemaWith(allDbColumns, updateColumnsExtra);

                // 7. Cấu trúc phục vụ UPDATE(Gán và so sánh trực tiếp từ bảng ảo Item đã ép kiểu chuẩn)
                string updateSetFields = string.Join(",\n\t\t\t\t", targetUpdateColumns.Select(c => $"Target.[{c.ColumnName}] = Item.[{c.ColumnName}]"));
                string changeConditions = string.Join("\n\t\t\t\tOR ", targetUpdateColumns.Select(c => $"NOT EXISTS (SELECT Target.[{c.ColumnName}] INTERSECT SELECT Item.[{c.ColumnName}])"));

                string sql = $@"
                    SET NOCOUNT ON;
                    UPDATE Target
                    SET 
                        {updateSetFields}
                    FROM {TableName} AS Target
                    INNER JOIN (
                        SELECT * FROM OPENJSON(@JsonData)
                        WITH (
                            {jsonSchemaWith}
                        )
                    ) AS Item 
                        ON Target.[{IdField}] = Item.[{IdField}]
                    WHERE (
                        {changeConditions}
                    );
                    SELECT @@ROWCOUNT;
                ";
                /* 8. Gọt sạch toàn bộ xuống dòng và khoảng trắng thụt lề bậy bạ trước khi bắn xuống DB */
                //sql = System.Text.RegularExpressions.Regex.Replace(sql, @"\s+", " ").Trim();

                for (int i = 0; i < entities.Count; i += batchSize)
                {
                    // Tính toán số lượng bản ghi thực tế còn lại của mẻ này
                    int currentBatchSize = Math.Min(batchSize, entities.Count - i);
                    // SIÊU TỐI ƯU: Bốc thẳng vùng nhớ RAM, không sinh rác bộ nhớ Heap
                    List<TEntity> batch = entities.GetRange(i, currentBatchSize);
                    try
                    {
                        string jsonData = string.Empty;
                        using DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
                        if(shouldExtra)
                        {
                            //Gọt bớt dữ liệu
                            jsonData = batch.SerializeWith<TEntity>(extraColumns);
                        }
                        else
                        {
                            //Giữ nguyên dữ liệu 
                            jsonData = batch.SerializeWith<TEntity>();
                        }
                        _ftsMain.DbMain.AddParameter(cmd, "@JsonData", DbType.String, jsonData);

                        object? result = await _ftsMain.DbMain.ExecuteScalarAsync(cmd, tran);

                        if (result != null && int.TryParse(result.ToString(), out int count))
                        {
                            totalUpdated += count;
                        }
                    }
                    catch (Exception batchEx)
                    {
                        // XÁC ĐỊNH VỊ TRÍ LỖI THEO ĐOẠN (KHOAN VÙNG ĐỐI TƯỢNG)
                        int fromIndex = i;
                        int toIndex = i + batch.Count - 1;

                        // Tạo thông báo lỗi tùy biến, chỉ rõ mẻ lỗi từ vị trí nào đến vị trí nào trong danh sách truyền vào
                        string customMessage = $"{TableName}'.\n" +
                                               $"- Error from Index:[{fromIndex}] To index [{toIndex}].\n" +
                                               $"- Detail Database: {batchEx.Message}";

                        // Kiểm tra xem SQL Server có trả về chính xác giá trị lỗi trong chuỗi Message không (Ví dụ: value 'ABC')
                        // Nếu có, trích xuất nó ra luôn để hiển thị trực tiếp cho User
                        Match match = Regex.Match(batchEx.Message, @"value '(.*?)'", RegexOptions.IgnoreCase);
                        if (match.Success && match.Groups.Count > 1)
                        {
                            customMessage += $"\n- Error value near: '{match.Groups[1].Value}'";
                        }
                        throw new Exception(customMessage, batchEx);
                    }
                }
                return totalUpdated;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Hàm liên quan cập nhật dữ liệu theo lô: Upsert (gồm cả insert, update)
        public virtual async Task<int> Upsert(TEntity entity, DbTransaction? tran = null)
        {
            if (entity == null) return 0;
            // Gói đối tượng lẻ vào mảng tạm để tái sử dụng lõi phân mẻ động phía dưới
            return await Upsert(new List<TEntity> { entity }, tran);
        }
        /// <summary>
        /// Hàm Bulk Upsert mặc định (Insert đầy đủ nếu chưa có, Update toàn bộ cột thường nếu đã tồn tại)
        /// </summary>
        public virtual async Task<int> Upsert(List<TEntity> entities, DbTransaction? tran = null)
        {
            if (entities == null || !entities.Any()) return 0;

            // Lấy toàn bộ danh sách tên cột từ RAM Cache tĩnh
            List<string> allColumns = GetColumnNames();

            // Lọc bỏ cột khóa chính để làm danh sách cột update mặc định
            List<string> normalColumns = allColumns
                .Where(c => !c.Equals(IdField, StringComparison.OrdinalIgnoreCase))
                .ToList();

            // Chuyển tiếp toàn bộ dữ liệu xuống hàm Overload chỉ định cột bên dưới xử lý
            return await Upsert(entities, normalColumns, tran);
        }
        /// <summary>
        /// Hàm Bulk Upsert nâng cao (Insert đầy đủ nếu chưa có, chỉ UPDATE các cột chỉ định nếu đã tồn tại)
        /// </summary>
        /// <param name="entities">Danh sách các thực thể (Chuẩn kiểu List TEntity)</param>
        /// <param name="updateColumns">Danh sách các cột giới hạn chỉ cho phép sửa ở nhánh UPDATE</param>
        /// <param name="tran">Transaction điều khiển</param>
        public virtual async Task<int> Upsert(List<TEntity> entities, List<string> updateColumns, DbTransaction? tran = null)
        {
            // 1. KIỂM TRA AN TOÀN ĐẦU VÀO
            if (entities == null || !entities.Any()) return 0;
            if (updateColumns == null || !updateColumns.Any()) throw new ArgumentException("MSG_UPDATE_COLUMN_INVALID");
            int totalAffected = 0;
            try
            {
                await this.CheckDataRules(entities);

                // 2. LỌC RIÊNG DANH SÁCH CỘT ĐƯỢC PHÉP UPDATE TRONG NHÁNH MATCHED (Bỏ qua khóa chính)
                var (allDbColumns, targetUpdateColumns) = GetColumnLists(_cachedProperties, updateColumns);
                if (!targetUpdateColumns.Any()) 
                    throw new InvalidOperationException("MGS_TARGET_UPDATE_COLUMN_INVALID");

                // 3. Thuật toán van điều áp: Giữ tổng số ô dữ liệu 1 mẻ quanh mức 150.000 cells
                int batchSize = GetBatchSize(allDbColumns.Count);

                /* 4. Dựng cấu trúc định nghĩa kiểu dữ liệu cho mệnh đề WITH của OPENJSON: [Ma_KH] NVARCHAR(50) '$.Ma_KH', [GhiChu] NVARCHAR(MAX) '$.GhiChu' */
                string jsonSchemaWith = GetJsonSchemaWith(allDbColumns);
                // 5. DỰNG CHUỖI ĐỘNG CHO SQL MERGE (Nhánh Insert giữ nguyên full cột, nhánh Update bị giới hạn)
                // Cấu trúc phục vụ INSERT (Luôn đầy đủ tất cả các cột của bảng)
                string targetColumns = string.Join(", ", allDbColumns.Select(c => $"[{c.ColumnName}]"));
                string sourceValues = string.Join(",\n\t\t\t\t", allDbColumns.Select(c => $"Item.[{c.ColumnName}]"));

                // 6. Cấu trúc phục vụ UPDATE (Chỉ gán và so sánh trên các cột được giới hạn truyền vào)
                string updateSetFields = string.Join(",\n\t\t\t\t", targetUpdateColumns.Select(c => $"Target.[{c.ColumnName}] = Item.[{c.ColumnName}]"));
                // 7. Tích hợp toán học INTERSECT để kiểm tra biến động trên các cột giới hạn đó
                string changeConditions = string.Join("\n\t\t\t\tOR ", targetUpdateColumns.Select(c => $"NOT EXISTS (SELECT Target.[{c.ColumnName}] INTERSECT SELECT Item.[{c.ColumnName}])"));

                // 5. BIÊN SOẠN CÂU LỆNH SQL MERGE GIỚI HẠN CỘT TỐI ƯU
                // WHEN MATCHED --NHÁNH 1: ĐÃ CÓ RỒI + CÓ THAY ĐỔI TRÊN CÁC CỘT GIỚI HẠN->UPDATE
                // WHEN NOT MATCHED -- NHÁNH 2: CHƯA CÓ TRONG HỆ THỐNG -> INSERT DÒNG MỚI (FULL CỘT)
                string sql = $@"
                    SET NOCOUNT ON;
                    MERGE INTO {TableName} AS Target
                    USING (
                        SELECT * FROM OPENJSON(@JsonData)
                        WITH (
                            {jsonSchemaWith}
                        )
                    ) AS Item
                        ON (Target.[{IdField}] = Item.[{IdField}])
            
                    WHEN MATCHED AND (
                        {changeConditions}
                    ) THEN
                        UPDATE SET 
                            {updateSetFields}

                    WHEN NOT MATCHED BY TARGET THEN
                        INSERT ({targetColumns})
                        VALUES ({sourceValues})
                    ;
                    SELECT @@ROWCOUNT;
                ";
                //Gọt sạch toàn bộ xuống dòng và khoảng trắng thụt lề trước khi bắn xuống DB
                //sql = System.Text.RegularExpressions.Regex.Replace(sql, @"\s+", " ").Trim();
                // 6. VÒNG LẶP CUỐN CHIẾU CHẠY THEO TỪNG MẺ (BATCH)
                for (int i = 0; i < entities.Count; i += batchSize)
                {
                    // Tính toán số lượng bản ghi thực tế còn lại của mẻ này
                    int currentBatchSize = Math.Min(batchSize, entities.Count - i);
                    // SIÊU TỐI ƯU: Bốc thẳng vùng nhớ RAM, không sinh rác bộ nhớ Heap
                    List<TEntity> batch = entities.GetRange(i, currentBatchSize);
                    try
                    {
                        using DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
                        string jsonData = batch.SerializeWith<TEntity>();
                        _ftsMain.DbMain.AddParameter(cmd, "@JsonData", DbType.String, jsonData);

                        object? result = await _ftsMain.DbMain.ExecuteScalarAsync(cmd, tran);

                        if (result != null && int.TryParse(result.ToString(), out int count))
                        {
                            totalAffected += count;
                        }
                    }
                    catch (Exception batchEx)
                    {
                        // 7. KHOAN VÙNG LỖI SẠCH SẼ - KHÔNG CHẠY VÒNG LẶP DB TRONG CATCH
                        int fromIndex = i;
                        int toIndex = i + batch.Count - 1;

                        string customMessage = $"[LỖI ĐỒNG BỘ DỮ LIỆU UPSERT] Gặp sự cố tại bảng '{TableName}'.\n" +
                                               $"- Lỗi xảy ra trong đoạn bản ghi từ Index: [{fromIndex}] đến [{toIndex}] của danh sách đầu vào.\n" +
                                               $"- Chi tiết thông báo lỗi từ Database: {batchEx.Message}";

                        throw new Exception(customMessage, batchEx);
                    }
                }

                return totalAffected;
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Hàm liên quan xóa dữ liệu  
        //public async Task<int> Delete(params string[] ids)
        //{
        //    if (ids == null || ids.Length == 0)
        //    {
        //        return 0; // Không có gì để xóa
        //    }
        //    if (string.IsNullOrEmpty(TableName))
        //        throw new InvalidOperationException("MSG_TABLE_NAME_INVALID");
        //    if (string.IsNullOrEmpty(IdField))
        //        throw new InvalidOperationException("MSG_ID_FIELD_INVALID");

        //    string sql = $@"DELETE FROM {TableName} WHERE {IdField} IN (select DataStr from dbo.FUNCSplitToTable(@PR_KEY_STR)) ";
        //    DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
        //    _ftsMain.DbMain.CreateCommand(sql);
        //    _ftsMain.DbMain.AddParameter(cmd, "@PR_KEY_STR", DbType.String, string.Join(",", ids));
        //    return await _ftsMain.DbMain.ExecuteNonQueryAsync(cmd);
        //}
        public virtual async Task<int> Delete(object[] ids, DbTransaction tran = null!)
        {
            if (ids == null || ids.Length == 0)
            {
                return 0; // Không có gì để xóa
            }
            if (string.IsNullOrEmpty(TableName))
                throw new InvalidOperationException("MSG_TABLE_NAME_INVALID");
            if (string.IsNullOrEmpty(IdField))
                throw new InvalidOperationException("MSG_ID_FIELD_INVALID");

            string sql = $@"DELETE FROM {TableName} WHERE {IdField} IN (select DataStr from dbo.FUNCSplitToTable(@PR_KEY_STR)) ";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "@PR_KEY_STR", DbType.String, string.Join(",", ids));
            return await _ftsMain.DbMain.ExecuteNonQueryAsync(cmd, tran);
        }
        #endregion

        #region Hàm update dữ liệu
        public virtual async Task<int> UpdateData<T>(RowModel<T> models, DbTransaction? tran = null)
            where T : class 
        {
            int rsDel = 0;
            int rsUps = 0;
            if (models is not null)
            {

                var deletes = models.GetDeteted().Adapt<List<TEntity>>();
                var upserts = models.GetUpserted().Adapt<List<TEntity>>();
                if (deletes != null && deletes.Any())
                {
                    var prKeyAccessor = AccessorCache.CreatePrimaryKey<TEntity>();
                    var ids = deletes.Select(x => prKeyAccessor.Get(x)?.ToString() ?? string.Empty)
                        .Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToArray();

                    rsDel = await Delete(ids, tran!);
                }
                if (upserts != null && upserts.Any())
                {
                    rsUps = await Upsert(upserts, tran!);
                }
                models.AcceptChanges();
            }
            return rsDel + rsUps;
        }
        #endregion

        #region Hàm liên quan việc load dữ liệu 
        //public virtual async Task<List<TEntity>> NewRowAsync(Dictionary<string, object>? parameters = null)
        //{
        //    return await Task.FromResult(new List<TEntity>
        //    {
        //        new TEntity()
        //    });
        //}
        public string BuildOrderBy<T>(IEnumerable<SortColumn>? sorts, string defaultOrder = "") where T : class
        {
            MetadataModel meta = MetaDataForModel.GetMeta(typeof(T));

            if (string.IsNullOrWhiteSpace(defaultOrder))
            {
                //defaultOrder = _cachedIdField;
                var first = meta.Aliases.First();
                string prefix = !string.IsNullOrEmpty(first.Value) ? $"{first.Value}." : "";
                defaultOrder = $"{prefix}{first.Key}";
            }
            if (sorts == null || !sorts.Any()) return $" ORDER BY {defaultOrder} ";

            // Sử dụng Where để lọc các Field hợp pháp (tồn tại trong Aliases)
            var validSorts = sorts.Where(s => meta.Aliases.ContainsKey(s.Field));

            // Nếu không còn phần tử nào hợp lệ, trả về defaultOrder
            if (!validSorts.Any()) return $" ORDER BY {defaultOrder} ";

            var list = validSorts.Select(s =>
            {
                // Lấy alias, nếu alias là string.Empty thì prefix sẽ là string.Empty
                string alias = meta.Aliases[s.Field];
                string prefix = !string.IsNullOrEmpty(alias) ? $"{alias}." : "";

                return $"{prefix}{s.Field} {s.Dir}";
            });
            return " ORDER BY " + string.Join(", ", list);
        }
        public string BuildOffset(int take, string skipParam = "@SKIP", string takeParam = "@TAKE")
        {
            // Nếu take <= 0, ta trả về chuỗi rỗng hoặc xử lý ở chỗ khác.
            // Đừng trả về điều kiện AND 1=0 ở đây.
            if (take <= 0) return string.Empty;

            return $" OFFSET {skipParam} ROWS FETCH NEXT {takeParam} ROWS ONLY ";
        }
        public string BuildOrderAndPage<T>(GridRequest request, string skipParam = "@SKIP", string takeParam = "@TAKE")
            where T : class
        {
            // 1. Xử lý trường hợp chặn dữ liệu (trả về điều kiện WHERE)
            if (request.Take == 0)
            {
                return " AND 1 = 0 ";
            }

            // 2. Xử lý sắp xếp và phân trang (trả về hậu tố SQL)
            string orderBy = BuildOrderBy<T>(request.Sorts, request.SortDefault);
            string offset = BuildOffset(request.Take, skipParam, takeParam);
            return $"{orderBy} {offset}";
        }
        public virtual async Task<TView> GetById<TView>(string id) where TView: class
        {
            List<TView> entity = new List<TView>();
            if(_cachedPkPropertyInfo == null)
                throw new Exception("IdField PropertyInfo is null");

            if (string.IsNullOrEmpty(TableName) || string.IsNullOrEmpty(IdField))
            {
                throw new Exception("TableName or IdField is not defined in the concrete repository.");
            }
            // 1. Định nghĩa SQL
            string sql = $"SELECT * FROM {TableName} WHERE {IdField} = @PR_KEY_STR ";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            var keyvalue = _cachedPkPropertyInfo.PropertyType == typeof(Guid) ? Guid.Parse(id) : Convert.ChangeType(id, Nullable.GetUnderlyingType(_cachedPkPropertyInfo.PropertyType) ?? _cachedPkPropertyInfo.PropertyType);
            _ftsMain.DbMain.AddParameter(cmd, "@PR_KEY_STR", _cachedPkPropertyInfo.GetDbType(), keyvalue);
            List<TView> entities = await _ftsMain.DbMain.LoadEntitiesAsync<TView>(cmd);
            return entities.FirstOrDefault()!;
        }
        
        public virtual async Task<List<TView>> GetByIdlist<TView>(string idlist) where TView : class
        {
            List<TView> entity = new List<TView>();
            if (string.IsNullOrEmpty(TableName) || string.IsNullOrEmpty(IdField))
            {
                throw new Exception("TableName or IdField is not defined in the concrete repository.");
            }
            // 1. Định nghĩa SQL
            string sql = $"SELECT * FROM {TableName} WHERE {IdField} IN (select DataStr from dbo.FUNCSplitToTable(@PR_KEY_STR)) ";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            _ftsMain.DbMain.AddParameter(cmd, "@PR_KEY_STR", DbType.String, idlist);
            List<TView> entities = await _ftsMain.DbMain.LoadEntitiesAsync<TView>(cmd);
            return entities;
        }
        public virtual async Task<List<TView>> GetByIdlist<TView>(params string[] ids) where TView : class
            => await this.GetByIdlist<TView>(string.Join(",", ids));
        public virtual async Task<RowModel<TView>> GetModelByIdlist<TView>(params string[] ids) where TView : class
            => new RowModel<TView>([IdField], await this.GetByIdlist<TView>(ids));
        
        public virtual async Task<List<TView>> GetAll<TView>(Dictionary<string, object>? parameters = null) where TView : class
        {
            var entities = new List<TView>();
            if (string.IsNullOrEmpty(TableName))
            {
                throw new Exception("TableName is not defined.");
            }
            // 1. Định nghĩa SQL
            string sql = $"SELECT * FROM {TableName}";
            DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
            entities = await _ftsMain.DbMain.LoadEntitiesAsync<TView>(cmd);
            return entities;
        }
        public virtual string GetSqlIdList(string idlist)
        {
            string sqlJoinlist = string.Empty;
            //Inner Join danh sách PR_KEY
            if (!string.IsNullOrEmpty(idlist))
            {
                sqlJoinlist = $@" Inner Join dbo.FUNCSplitToTable(@PR_KEY_STR) pr_key_str on {TableName}.{IdField} = pr_key_str.DataStr ";
            }
            return sqlJoinlist;
        }
        protected virtual Task<(string sqlClause, DbCommand cmd)> GetConditions(Dictionary<string, object>? parameters)
        {
            string sqlClause = string.Empty;
            DbCommand cmd = _ftsMain.DbMain.CreateCommand("");
            if (parameters != null && parameters.Count > 0)
            {
                int Skip = (parameters.TryGetValue("Skip", out object? skip) && skip is int valueskip)
                ? valueskip
                : -1;
                int Take = (parameters.TryGetValue("Take", out object? take) && take is int valuetake)
                ? valuetake
                : -1;
                string idlist = (parameters.TryGetValue("idlist", out object? prkey_list) && prkey_list != null)
                    ? prkey_list.ToString()!
                    : string.Empty;
                string values = (parameters.TryGetValue("values", out object? value_list) && value_list != null)
                    ? value_list.ToString()!
                    : string.Empty;
                sqlClause = @$" 
                    {this.GetSqlIdList(idlist)}
                    WHERE 1=1 
                ";

                _ftsMain.DbMain.AddParameter(cmd, "SKIP", DbType.Int32, Skip);
                _ftsMain.DbMain.AddParameter(cmd, "TAKE", DbType.Int32, Take);
                if (!string.IsNullOrEmpty(idlist))
                {
                    _ftsMain.DbMain.AddParameter(cmd, "PR_KEY_STR", DbType.String, idlist);
                }
                if (!string.IsNullOrEmpty(values))
                {
                    _ftsMain.DbMain.AddParameter(cmd, "PR_KEY_VALUE", DbType.String, values);
                }
            }
            return Task.FromResult((sqlClause, cmd));
        }
        //protected virtual Task<SqlDbCommand> GetConditions<TView>(GridRequest request, Action<SqlDbCommand>? func = null) 
        //    where TView : class
        //{
        //    string sqlClause = string.Empty;
        //    DbCommand cmd = _ftsMain.DbMain.CreateCommand("");
        //    string idlist = request.Param.GetValue<string>("idlist", string.Empty);
        //    string values = request.Param.GetValue<string>("values", string.Empty);
            
        //    if (func != null)
        //    {
        //        /* Tự override bên ngoài func */
        //        sqlClause = string.Empty;
        //    }
        //    else
        //    {
        //        sqlClause = @$" {this.GetSqlIdList(idlist)} 
        //            {request.Filters.BuildFilters<TView>(_ftsMain, cmd, FilterWhere.WhereAll)} ";
        //    }

        //    if (request.Skip >= 0)
        //        _ftsMain.DbMain.AddParameter(cmd, "SKIP", DbType.Int32, request.Skip);
        //    if (request.Take > 0)
        //        _ftsMain.DbMain.AddParameter(cmd, "TAKE", DbType.Int32, request.Take);
        //    if (!string.IsNullOrEmpty(idlist))
        //    {
        //        _ftsMain.DbMain.AddParameter(cmd, "PR_KEY_STR", DbType.String, idlist);
        //    }
        //    if (!string.IsNullOrEmpty(values))
        //    {
        //        _ftsMain.DbMain.AddParameter(cmd, "PR_KEY_VALUE", DbType.String, values);
        //    }
        //    SqlDbCommand sqlCommand = new()
        //    {
        //        cmd = cmd,
        //        sqlClause = sqlClause
        //    };
        //    // Nếu bên ngoài có hàm tùy chỉnh, ném cả sqlClause cũ lẫn cmd vào, rồi hứng lấy chuỗi mới trả về.
        //    // Kiểu string sẽ không thay đổi trong Action void hoặc
        //    if (func != null)
        //    {
        //        func(sqlCommand);
        //    }
        //    return Task.FromResult(sqlCommand);
        //}
        public virtual async Task<int> GetTotaltAsync(Dictionary<string, object>? parameters = null)
        {
            int count = 0;
            if (string.IsNullOrEmpty(TableName))
            {
                throw new Exception("TableName is not defined.");
            }
            var getCommand = await GetConditions(parameters);
            string countSql = $"SELECT COUNT(*) FROM {TableName} {getCommand.sqlClause}";
            DbCommand cmd = getCommand.cmd;
            cmd.CommandText = countSql;
            object? value = await _ftsMain.DbMain.ExecuteScalarAsync(cmd);
            if (value != DBNull.Value && value != null)
            {
                int.TryParse(value.ToString(), out count);
            }
            return count;
        }
        //public virtual async Task<int> GetTotaltAsync<TView>(GridRequest request, SqlDbCommand? command = null, Action<SqlDbCommand>? func = null) 
        //    where TView : class
        //{
        //    int count = 0;
        //    if (string.IsNullOrEmpty(TableName))
        //    {
        //        throw new Exception("TableName is not defined.");
        //    }
        //    SqlDbCommand sqlCommand = command ?? await request.Where<TView>(_ftsMain);

        //    DbCommand cmd = _ftsMain.DbMain.Clone(sqlCommand.cmd);

        //    cmd.CommandText = $"SELECT COUNT(*) FROM {TableName} {sqlCommand.sqlClause}";

        //    if (func != null)
        //    {
        //        func(new SqlDbCommand { cmd = cmd, sqlClause = sqlCommand.sqlClause });
        //    }
        //    object? value = await _ftsMain.DbMain.ExecuteScalarAsync(cmd);
        //    if (value != DBNull.Value && value != null)
        //    {
        //        int.TryParse(value.ToString(), out count);
        //    }
        //    return count;
        //}
        public virtual async Task<List<TView>> GetPagingAsync<TView>(Dictionary<string, object>? parameters = null) where TView: class
        {
            try
            {
                int Skip = parameters?.GetValue<int>("Skip", -1) ?? -1;
                int Take = parameters?.GetValue<int>("Take", -1) ?? -1;
                List<TView> entities = new List<TView>();
                if (string.IsNullOrEmpty(TableName))
                {
                    throw new Exception("TableName is not defined.");
                }
                var getCommand = await GetConditions(parameters);
                // 1. Định nghĩa SQL
                string sql = @$" SELECT * FROM {TableName} ";
                // 2. Thực hiện Phân trang và Lấy dữ liệu
                // SQL OFFSET/FETCH (Cần có ORDER BY để hoạt động)
                string orderByClause = $" ORDER BY {IdField} ASC ";
                string pagingSql = @$"{sql} {getCommand.sqlClause} {(Take == 0 ? $" AND 1 = 0 " : $" {orderByClause} OFFSET @SKIP ROWS FETCH NEXT @TAKE ROWS ONLY ")} ";
                DbCommand cmd = getCommand.cmd;
                cmd.CommandText = pagingSql;
                // Tải dữ liệu bằng hàm chung
                entities = await _ftsMain.DbMain.LoadEntitiesAsync<TView>(cmd);
                return entities;
            }
            catch (Exception)
            {
                throw;
            }
        }
        //public virtual async Task<List<TView>> GetPagingAsync<TView>(GridRequest request, SqlDbCommand? command = null, Action<SqlDbCommand>? func = null) where TView : class
        //{
        //    try
        //    {
        //        List<TView> entities = new List<TView>();
        //        if (string.IsNullOrEmpty(TableName))
        //        {
        //            throw new Exception("TableName is not defined.");
        //        }
        //        SqlDbCommand sqlCommand = command ?? await request.Where<TView>(_ftsMain);

        //        /* Clone 1 DbCommand mới để có thể chạy song song 2 câu lệnh khi truyền command vào tránh bị trùng connection */

        //        DbCommand cmd = _ftsMain.DbMain.Clone(sqlCommand.cmd);
        //        // 2. Thực hiện Phân trang và Lấy dữ liệu
        //        // SQL OFFSET/FETCH (Cần có ORDER BY để hoạt động)
        //        if (command == null)
        //        {
        //            cmd.CommandText = $" SELECT * FROM {TableName} {sqlCommand.sqlClause} {this.BuildOrderAndPage<TView>(request)} ";
        //        }
        //        if (func != null)
        //        {
        //            func(new SqlDbCommand { cmd = cmd, sqlClause = sqlCommand.sqlClause });
        //        }
        //        // Tải dữ liệu bằng hàm chung
        //        return await _ftsMain.DbMain.LoadEntitiesAsync<TView>(cmd);
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}
        public virtual async Task<PageView<TView>> GetAllPagingAsync<TView>(Dictionary<string, object>? parameters = null) where TView : class
        {
            try
            {
                List<TView> entities = new List<TView>();
                if (string.IsNullOrEmpty(TableName))
                {
                    throw new Exception("TableName is not defined.");
                }
                int TotalRecord = await GetTotaltAsync(parameters);
                List<TView> Items = await GetPagingAsync<TView>(parameters);
                return new PageView<TView>
                {
                    Total = TotalRecord,
                    Items = Items
                };
            }
            catch (Exception)
            {
                throw;
            }
        }
        public virtual async Task<PageView<TView>> GetAllPagingAsync<TView>(GridRequest request) where TView : class
        {
            try
            {
                List<TView> entities = new List<TView>();
                if (string.IsNullOrEmpty(TableName))
                {
                    throw new Exception("TableName is not defined.");
                }
                int TotalRecord = await request.CountAsync<TView>(_ftsMain);
                List<TView> Items = await request.PagingAsync<TView>(_ftsMain);
                return new PageView<TView>
                {
                    Total = TotalRecord,
                    Items = Items
                };
            }
            catch (Exception)
            {
                throw;
            }
        }

        public virtual async Task<PageView<TView>> GetAllDataAsync<TView>(Dictionary<string, object>? parameters = null) where TView : class
        {
            try
            {
                List<TView> entities = new List<TView>();
                if (string.IsNullOrEmpty(TableName))
                {
                    throw new Exception("TableName is not defined.");
                }
                var getCommand = await GetConditions(parameters);
                // 1. Định nghĩa SQL
                string sql = @$" SELECT * FROM {TableName} ";
                // 2. Thực hiện Phân trang và Lấy dữ liệu
                // SQL OFFSET/FETCH (Cần có ORDER BY để hoạt động)
                string orderByClause = $" ORDER BY {IdField} ASC ";
                string pagingSql = $"{sql} {getCommand.sqlClause} {orderByClause} ";
                DbCommand cmd = getCommand.cmd;
                cmd.CommandText = pagingSql;
                // Tải dữ liệu bằng hàm chung
                entities = await _ftsMain.DbMain.LoadEntitiesAsync<TView>(cmd);
                return new PageView<TView>
                {
                    Total = entities.Count,
                    Items = entities
                };
            }
            catch (Exception)
            {
                throw;
            }
        }
        public virtual async Task<List<TView>> GetSelectItemAsync<TView>(Dictionary<string, object>? parameters = null) where TView : class
        {
            try
            {
                List<TView> SelectedItems = new List<TView>();
                if (string.IsNullOrEmpty(TableName))
                {
                    throw new Exception("TableName is not defined.");
                }
                string Values = string.Empty;
                if (parameters != null && parameters.Count > 0)
                {
                    Values = (parameters.TryGetValue("Value", out object? value_list) && value_list != null)
                        ? value_list.ToString()!
                        : string.Empty;

                }
                if (!string.IsNullOrEmpty(Values))
                {
                    string sql = @$" SELECT * FROM {TableName} ";
                    string sqlClause = $@" 
                    WHERE EXISTS (
                        SELECT 1 FROM dbo.FUNCSplitToTable(@PR_KEY_VALUE) pk WHERE pk.DataStr = {TableName}.{IdField}
                    ) ";
                    string pagingSql = $"{sql} {sqlClause} ";
                    DbCommand cmd = _ftsMain.DbMain.CreateCommand(pagingSql);
                    _ftsMain.DbMain.AddParameter(cmd, "PR_KEY_VALUE", DbType.String, Values);

                    // Tải dữ liệu bằng hàm chung
                    SelectedItems = await _ftsMain.DbMain.LoadEntitiesAsync<TView>(cmd);
                }
                return SelectedItems;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public virtual async Task<PageView<TView>> GetPagingItemsAsync<TView>(Dictionary<string, object>? parameters = null) where TView : class
        {
            try
            {
                List<TView> entities = new List<TView>();
                if (string.IsNullOrEmpty(TableName))
                {
                    throw new Exception("TableName is not defined.");
                }
                int TotalRecord = await GetTotaltAsync(parameters);
                List<TView> SelectedItems = await GetSelectItemAsync<TView>(parameters);
                List<TView> Items = await GetPagingAsync<TView>(parameters);
                return new PageView<TView>
                {
                    Total = TotalRecord,
                    SelectedItems = SelectedItems,
                    Items = Items
                };
            }
            catch (Exception)
            {
                throw;
            }

        }
        public virtual async Task<PageView<TView>> GetAllItemAsync<TView>(Dictionary<string, object>? parameters = null) where TView : class
        {
            try
            {
                List<TView> entities = new List<TView>();
                if (string.IsNullOrEmpty(TableName))
                {
                    throw new Exception("TableName is not defined.");
                }
                var getCommand = await GetConditions(parameters);
                // 1. Định nghĩa SQL
                string sql = @$" SELECT * FROM {TableName} ";
                // 2. Thực hiện Phân trang và Lấy dữ liệu
                // SQL OFFSET/FETCH (Cần có ORDER BY để hoạt động)
                string orderByClause = $" ORDER BY {IdField} ASC ";
                string pagingSql = $"{sql} {getCommand.sqlClause} {orderByClause} ";
                DbCommand cmd = getCommand.cmd;
                cmd.CommandText = pagingSql;
                // Tải dữ liệu bằng hàm chung
                entities = await _ftsMain.DbMain.LoadEntitiesAsync<TView>(cmd);

                List<TView> SelectedItems = await GetSelectItemAsync<TView>(parameters);
                return new PageView<TView>
                {
                    Total = entities.Count,
                    SelectedItems = SelectedItems,
                    Items = entities
                };
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Các hàm static gọi trong Funtions
        /// <summary>
        /// Hàm sinh tự động Pr_key
        /// </summary>
        /// <param name="tableName">Hàm phải truyền value: tên bảng vào. dùng cho TH nhiều gọi bảng khác nhau trong Service</param>
        /// <returns></returns>
        public decimal GetPr_key(string tableName) => Functions.GetPr_key(tableName, _ftsMain);
        /// <summary>
        /// Hàm sinh tự động Pr_key
        /// Hàm truyền tên bảng mặc định của repository. Dùng cho TH chỉ update 1 bảng mặc định this.TableName
        /// </summary>
        /// <returns></returns>
        public decimal GetPr_key() => Functions.GetPr_key(this.TableName, _ftsMain);
        #endregion

        #region Các hàm Loggin
        public async Task ErrorLoggingAsync<TErrorLog>(TErrorLog errorlog) where TErrorLog : class
        {
            try
            {
                if(errorlog is Error_Log log)
                {
                    string sql = $@"
                    INSERT INTO ERROR_LOG (PR_KEY,ERROR_ID,ERROR_DATE,ERROR_TRAN,ERROR_MESSAGE,USER_ID)
                    values(@PR_KEY,@ERROR_ID,@ERROR_DATE,@ERROR_TRAN,@ERROR_MESSAGE,@USER_ID) ";

                    DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
                    _ftsMain.DbMain.AddParameter(cmd, "PR_KEY", DbType.Guid, log.PR_KEY);
                    _ftsMain.DbMain.AddParameter(cmd, "ERROR_ID", DbType.String, log.ERROR_ID);
                    _ftsMain.DbMain.AddParameter(cmd, "ERROR_DATE", DbType.DateTime, log.ERROR_DATE);
                    _ftsMain.DbMain.AddParameter(cmd, "ERROR_TRAN", DbType.String, log.ERROR_TRAN);
                    _ftsMain.DbMain.AddParameter(cmd, "ERROR_MESSAGE", DbType.String, log.ERROR_MESSAGE);
                    _ftsMain.DbMain.AddParameter(cmd, "USER_ID", DbType.String, log.USER_ID);
                    int result = await _ftsMain.DbMain.ExecuteNonQueryAsync(cmd);
                }
            }
            catch { }
        }
        public async Task ActionLoggingAsync<TLogging>(TLogging logging) where TLogging : class
        {
            try
            {
                if(logging is Logging log)
                {
                    string sql = $@" INSERT INTO LOGGING(USER_ID,ACTION_TYPE,ACTION_DATETIME,DESCRIPTION) VALUES(@USER_ID, @ACTION_TYPE, @ACTION_DATETIME, @DESCRIPTION) ";

                    DbCommand cmd = _ftsMain.DbMain.CreateCommand(sql);
                    _ftsMain.DbMain.AddParameter(cmd, "USER_ID", DbType.String, log.USER_ID);
                    _ftsMain.DbMain.AddParameter(cmd, "ACTION_TYPE", DbType.String, log.ACTION_TYPE);
                    _ftsMain.DbMain.AddParameter(cmd, "ACTION_DATETIME", DbType.DateTime, DateTime.Now);
                    _ftsMain.DbMain.AddParameter(cmd, "DESCRIPTION", DbType.String, log.DESCRIPTION);
                    int result = await _ftsMain.DbMain.ExecuteNonQueryAsync(cmd);
                }
                

            }
            catch{}
        }
        #endregion

        #region Hàm lấy phần dịch ngôn ngữ
        public string TranslateSys(string valId, string text = "")
            => AppBridge.TranslateSys(valId, !string.IsNullOrWhiteSpace(text) ? text : SysErrors.GetDefaultMessage(valId));
        public string Translate(string frmId, string valId, string text = "")
             => AppBridge.Translate(frmId, valId, text);
        #endregion
    }
}
