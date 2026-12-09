using Azure.Core;
using Main.Utilities;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Data;
using System.Data.Common;

namespace Main.Extensions
{
    public static class FilterExtensions
    {
        public static string BuildFilters<T>(this IEnumerable<Filter>? filters, FTSMain ftsMain, DbCommand cmd, FilterWhere fw = FilterWhere.None, FilterLogic logic = FilterLogic.And, UssingAlias filterAlias = UssingAlias.Off)
            where T : class
        {
            string startEmpty = fw switch
            {
                FilterWhere.AndEmpty => " AND 1=0 ",
                FilterWhere.AndAll => " AND 1 = 1 ",
                FilterWhere.WhereEmpty => " WHERE 1 = 0 ",
                FilterWhere.WhereAll => " WHERE 1 = 1 ",
                _ => ""
            };
            string startNotEmpty = fw switch
            {
                FilterWhere.AndEmpty => " AND ",
                FilterWhere.AndAll => " AND ",
                FilterWhere.WhereEmpty => " WHERE ",
                FilterWhere.WhereAll => " WHERE ",
                _ => " AND "
            };

            if (filters == null || !filters.Any())
                return startEmpty;

            MetadataModel meta = MetaDataForModel.GetMeta(typeof(T));

            // Gọi hàm đệ quy để build toàn bộ cây điều kiện (mặc định gốc là AND)
            string innerSql = BuildFilterRecursive(ftsMain, cmd, filters, meta, logic, filterAlias);

            if (string.IsNullOrWhiteSpace(innerSql))
                return startEmpty;

            return startNotEmpty + innerSql;
        }

        public static string BuildFilters<T>(this GridRequest request, FTSMain ftsMain, DbCommand cmd, FilterWhere fw = FilterWhere.None, FilterLogic logic = FilterLogic.And, UssingAlias filterAlias = UssingAlias.Off)
            where T : class => BuildFilters<T>(request.Filters, ftsMain, cmd, fw, logic, filterAlias);

        // Hàm đệ quy xử lý phân cấp AND / OR và giữ nguyên 100% logic bên trong của bạn
        private static string BuildFilterRecursive(FTSMain ftsMain, DbCommand cmd, IEnumerable<Filter> filters, MetadataModel meta, FilterLogic parentLogic, UssingAlias filterAlias)
        {
            var list = new List<string>();

            foreach (var s in filters)
            {
                // 1. TRƯỜNG HỢP LÀ NHÓM ĐIỀU KIỆN CON (CÓ CHỨA DANH SÁCH Filters BÊN TRONG)
                if (s.Filters != null && s.Filters.Any())
                {
                    string subSql = BuildFilterRecursive(ftsMain, cmd, s.Filters, meta, s.Logic, filterAlias);
                    if (!string.IsNullOrWhiteSpace(subSql))
                    {
                        // Bọc trong cặp ngoặc đơn để giữ đúng độ ưu tiên logic SQL
                        list.Add($"({subSql})");
                    }
                    continue;
                }

                // 2. TRƯỜNG HỢP ĐIỀU KIỆN ĐƠN (Logic gốc của bạn)
                if (string.IsNullOrEmpty(s.Field) || !meta.Aliases.ContainsKey(s.Field))
                    continue;

                string alias = meta.Aliases[s.Field];
                Type type = meta.PropertyMap[s.Field].Type;
                DbType dbType = TypeMapper.GetDbType(type);
                string prefix = (filterAlias == UssingAlias.On && !string.IsNullOrEmpty(alias)) ? $"{alias}." : "";

                // Dùng GUID nhỏ để tránh trùng tên Parameter khi đệ quy nhiều nhánh lồng nhau
                string paramGuid = Guid.NewGuid().ToString("N")[..6];
                string param = (filterAlias == UssingAlias.On && !string.IsNullOrEmpty(alias)) ? $"@{alias}_{s.Field}_{paramGuid}" : $"@{s.Field}_{paramGuid}";

                object? value = s.Value?.ToString();

                if (value == null || value is DBNull)
                {
                    string? nullSql = s.Opera switch
                    {
                        Operator.Equal => $"{prefix}{s.Field} IS NULL",
                        Operator.NotEqual => $"{prefix}{s.Field} IS NOT NULL",
                        _ => null
                    };
                    if (nullSql != null) list.Add(nullSql);
                    continue;
                }

                string? strOperator = s.Opera switch
                {
                    Operator.Equal => $" {prefix}{s.Field} = {param} ",
                    Operator.NotEqual => $" {prefix}{s.Field} != {param} ",
                    Operator.GreaterThan => $" {prefix}{s.Field} > {param} ",
                    Operator.GreaterThanOrEqual => $" {prefix}{s.Field} >= {param} ",
                    Operator.LessThan => $" {prefix}{s.Field} < {param} ",
                    Operator.LessThanOrEqual => $" {prefix}{s.Field} <= {param} ",
                    Operator.In => $" {prefix}{s.Field} IN (SELECT DataStr from FUNCSplitToTable({param})) ",
                    Operator.Like => $" {prefix}{s.Field} LIKE {param} ",
                    _ => null
                };

                if (strOperator == null)
                    continue;

                if (s.Opera == Operator.In)
                {
                    string valueStr = string.Join(",", value.GetArray());
                    ftsMain.DbMain.AddParameter(cmd, param, TypeMapper.GetDbType(type), valueStr);
                }
                else if (s.Opera == Operator.Like)
                {
                    if (s.Comma == 1)
                        ftsMain.DbMain.AddParameter(cmd, param, TypeMapper.GetDbType(type), $"%{value}%");
                    else
                        ftsMain.DbMain.AddParameter(cmd, param, TypeMapper.GetDbType(type), $"%,{value},%");
                }
                else
                {
                    ftsMain.DbMain.AddParameter(cmd, param, TypeMapper.GetDbType(type), value);
                }

                list.Add(strOperator);
            }

            if (!list.Any())
                return string.Empty;

            // Xác định từ khóa nối dựa trên Logic của nhóm hiện tại (AND hoặc OR)
            string separator = parentLogic == FilterLogic.Or ? " OR " : " AND ";
            return string.Join(separator, list);
        }

        public static string BuildOrderBy<T>(IEnumerable<SortColumn>? sorts, string defaultOrder = "", UssingAlias filterAlias = UssingAlias.Off) where T : class
        {
            MetadataModel meta = MetaDataForModel.GetMeta(typeof(T));
            if (string.IsNullOrWhiteSpace(defaultOrder))
            {

                var first = meta.Aliases.First();
                string prefix = filterAlias == UssingAlias.On && !string.IsNullOrEmpty(first.Value) ? $"{first.Value}." : "";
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
                string prefix = filterAlias == UssingAlias.On && !string.IsNullOrEmpty(alias) ? $"{alias}." : "";

                return $"{prefix}{s.Field} {s.Dir}";
            });
            return " ORDER BY " + string.Join(", ", list);
        }
        public static string BuildOffset(int take, string skipParam = "@SKIP", string takeParam = "@TAKE")
        {
            // Nếu take <= 0, ta trả về chuỗi rỗng hoặc xử lý ở chỗ khác.
            // Đừng trả về điều kiện AND 1=0 ở đây.
            if (take <= 0) return string.Empty;

            return $" OFFSET {skipParam} ROWS FETCH NEXT {takeParam} ROWS ONLY ";
        }
        public static string BuildOrderAndPage<T>(this GridRequest request, string skipParam = "@SKIP", string takeParam = "@TAKE")
            where T : class
        {
            // 1. Xử lý trường hợp chặn dữ liệu (trả về điều kiện WHERE)
            if (request.Take == 0)
            {
                return " AND 1 = 0 ";
            }

            // 2. Xử lý sắp xếp và phân trang (trả về hậu tố SQL)
            string orderBy = BuildOrderBy<T>(request.Sorts, request.SortDefault, request.filterAlias);
            string offset = BuildOffset(request.Take, skipParam, takeParam);
            return $"{orderBy} {offset}";
        }
        public static string InnerJoinSplit<TView>(this GridRequest request, string idlist, string alias = "", string field = "") where TView : class
        {
            if (!string.IsNullOrWhiteSpace(alias) && !string.IsNullOrWhiteSpace(field))
                return InnerJoinSplit(idlist, alias, field);

            // 1. Lấy metadata của TView
            MetadataModel meta = MetaDataForModel.GetMeta(typeof(TView));
            // 2. Tìm property có [Key], nếu không có thì lấy property đầu tiên trong danh sách
            var targetProp = meta.Properties.FirstOrDefault(p => p.IsKey) ?? meta.Properties.FirstOrDefault();
            // Nếu không tìm thấy property nào thì trả về chuỗi rỗng
            if (targetProp == null) return string.Empty;
            // 3. Lấy tên field từ Property (Name)
            field = targetProp.Name;
            // 4. Lấy alias tương ứng từ dictionary Aliases của meta
            alias = meta.Aliases.TryGetValue(field, out var a) ? a : string.Empty;

            if (string.IsNullOrWhiteSpace(alias))
            {
                alias = request.Table;
            }
            return InnerJoinSplit(idlist, alias, field);
        }
        public static string InnerJoinSplit(string idlist, string alias, string field)
        {
            string sqlJoinlist = string.Empty;
            //Inner Join danh sách PR_KEY
            if (!string.IsNullOrEmpty(idlist) && !string.IsNullOrEmpty(field) && !string.IsNullOrEmpty(alias))
            {
                sqlJoinlist = $@" Inner Join dbo.FUNCSplitToTable(@PR_KEY_STR) pr_key_str on {alias}.{field} = pr_key_str.DataStr ";                    
            }
            return sqlJoinlist;
        }
        public static async Task<SqlDbCommand> Where<TView>(this GridRequest request, FTSMain _ftsMain, Action<SqlDbCommand>? func = null)
            where TView : class
        {
            string sqlClause = string.Empty;
            DbCommand cmd = _ftsMain.DbMain.CreateCommand("");
            string idlist = request.Param.GetValue<string>("idlist", string.Empty);
            string values = request.Param.GetValue<string>("values", string.Empty);

            if (func != null)
            {
                /* Tự override bên ngoài func */
                sqlClause = string.Empty;
            }
            else
            {
                sqlClause = @$" {request.InnerJoinSplit<TView>(idlist)} 
                    {request.BuildFilters<TView>(_ftsMain, cmd, FilterWhere.WhereAll)} ";
            }

            if (request.Skip >= 0)
                _ftsMain.DbMain.AddParameter(cmd, "SKIP", DbType.Int32, request.Skip);
            if (request.Take > 0)
                _ftsMain.DbMain.AddParameter(cmd, "TAKE", DbType.Int32, request.Take);
            if (!string.IsNullOrEmpty(idlist))
            {
                _ftsMain.DbMain.AddParameter(cmd, "PR_KEY_STR", DbType.String, idlist);
            }
            if (!string.IsNullOrEmpty(values))
            {
                _ftsMain.DbMain.AddParameter(cmd, "PR_KEY_VALUE", DbType.String, values);
            }
            SqlDbCommand sqlCommand = new()
            {
                cmd = cmd,
                sqlClause = sqlClause
            };
            // Nếu bên ngoài có hàm tùy chỉnh, ném cả sqlClause cũ lẫn cmd vào, rồi hứng lấy chuỗi mới trả về.
            // Kiểu string sẽ không thay đổi trong Action void hoặc
            if (func != null)
            {
                func(sqlCommand);
            }
            return sqlCommand;
        }

        public static async Task<int> CountAsync<TView>(this GridRequest request, FTSMain _ftsMain, SqlDbCommand? command = null, Action<SqlDbCommand>? func = null)
            where TView : class
        {
            int count = 0;

            string tableName = !string.IsNullOrWhiteSpace(request.Table) ? request.Table : "TABLE_ABC";
            SqlDbCommand sqlCommand = command ?? await request.Where<TView>(_ftsMain);
            /* Clone 1 DbCommand mới để có thể chạy song song 2 câu lệnh khi truyền command vào tránh bị trùng connection */
            DbCommand cmd = _ftsMain.DbMain.Clone(sqlCommand.cmd);

            cmd.CommandText = $"SELECT COUNT(*) FROM {_ftsMain.DbMain.QuoteName(tableName)} {sqlCommand.sqlClause}";

            if (func != null)
            {
                func(new SqlDbCommand { cmd = cmd, sqlClause = sqlCommand.sqlClause });
            }
            object? value = await _ftsMain.DbMain.ExecuteScalarAsync(cmd);
            if (value != DBNull.Value && value != null)
            {
                int.TryParse(value.ToString(), out count);
            }
            return count;
        }
        public static async Task<List<TView>> PagingAsync<TView>(this GridRequest request, FTSMain _ftsMain, SqlDbCommand? command = null, Action<SqlDbCommand>? func = null) where TView : class
        {
            try
            {
                List<TView> entities = new List<TView>();

                string tableName = !string.IsNullOrWhiteSpace(request.Table) ? request.Table : "TABLE_ABC";
                SqlDbCommand sqlCommand = command ?? await request.Where<TView>(_ftsMain);

                /* Clone 1 DbCommand mới để có thể chạy song song 2 câu lệnh khi truyền command vào tránh bị trùng connection */

                DbCommand cmd = _ftsMain.DbMain.Clone(sqlCommand.cmd);
                // 2. Thực hiện Phân trang và Lấy dữ liệu
                // SQL OFFSET/FETCH (Cần có ORDER BY để hoạt động)
                if (func != null)
                {
                    func(new SqlDbCommand { cmd = cmd, sqlClause = sqlCommand.sqlClause });
                }
                else
                {
                    cmd.CommandText = $" SELECT * FROM {_ftsMain.DbMain.QuoteName(tableName)} {sqlCommand.sqlClause} {request.BuildOrderAndPage<TView>()} ";
                }
                // Tải dữ liệu bằng hàm chung
                return await _ftsMain.DbMain.LoadEntitiesAsync<TView>(cmd);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
