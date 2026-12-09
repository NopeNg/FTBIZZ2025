/*
 * Date Created: 27/11/2025
 * Created By: bao.nguyen
 * Email: bao.nguyen@ftsvn.com
 */
using Main.Extensions;
using Main.Utilities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;
using System.Collections.Concurrent;
using System.Data;
using System.Data.Common;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.JavaScript;

namespace Main
{
    public class DbMainBase
    {
        protected readonly DbProviderFactory _factory;
        protected readonly string _connectionString;
        public readonly bool IsMultiSite;
        public readonly int WorkStationId;
        

        // Constructor
        public DbMainBase(IConfiguration configuration, string configDb)
        {
            IConfigurationSection dbMainSection = configuration.GetSection(configDb);
            if (!dbMainSection.Exists())
            {
                throw new InvalidOperationException($"Cấu hình {configDb} không tồn tại.");
            }
            // Chọn DbProviderFactory dựa trên DbType
            string DbType = dbMainSection["DbType"] ?? "SqlServer";
            _factory = DbType switch
            {
                "SqlServer" => Microsoft.Data.SqlClient.SqlClientFactory.Instance,
                "Oracle" => DbProviderFactories.GetFactory("Oracle.ManagedDataAccess.Client"),
                "MySql" => DbProviderFactories.GetFactory("MySql.Data.MySqlClient"),
                "PostgreSQL" => DbProviderFactories.GetFactory("Npgsql"),
                _ => throw new InvalidOperationException($"DbType '{DbType}' không được hỗ trợ.")
            };
            // Tạo chuỗi kết nối
            string serverName = dbMainSection["SERVERNAME"] ?? string.Empty;
            string databaseName = dbMainSection["DATABASE"] ?? string.Empty;
            string userId = dbMainSection["USERID"] ?? string.Empty;
            string password = dbMainSection["PASSWORD"] ?? string.Empty;
            _connectionString = $"Server={serverName};Database={databaseName};User Id={userId};Password={Functions.Decrypt(password)};TrustServerCertificate=True;";
            
            /* 2 trường IsMultiSite, WorkStationId chưa biết dùng làm gì lên mặc định và kệ nó  */
            IsMultiSite = false;
            WorkStationId = 0;

            //_connectionString = configuration.GetConnectionString(configDb) ?? throw new ArgumentNullException(nameof(configuration), "Connection string cannot be null.");

        }
        /// <summary>
        /// Chống lỗi và Ngăn injector với tên côt, tên bảng
        /// </summary>
        /// <param name="name"></param>
        /// <param name="quoteChar"></param>
        /// <returns></returns>
        public string QuoteName(string name, char quoteChar = '[')
        {
            if (string.IsNullOrWhiteSpace(name))
                return string.Empty;

            // Xác định ký tự mở và đóng dựa vào ký tự truyền vào
            char openQuote = quoteChar;
            char closeQuote = quoteChar;

            if (quoteChar == '[')
            {
                closeQuote = ']';
            }
            else if (quoteChar == '(')
            {
                closeQuote = ')';
            }
            else if (quoteChar == '{')
            {
                closeQuote = '}';
            }
            else if (quoteChar == '<')
            {
                closeQuote = '>';
            }

            // Chống lỗi nếu bên trong tên đối tượng lỡ có chứa ký tự đóng (ví dụ dấu ']')
            // Trong SQL Server, nếu muốn escape dấu ']' thì phải nhân đôi thành ']]'
            string escapedName = name.Replace(closeQuote.ToString(), new string(closeQuote, 2));

            return $"{openQuote}{escapedName}{closeQuote}";
        }

        /// <summary>
        /// Hàm khởi tạo và trả về Transaction. 
        /// Vì trả về trực tiếp nên an toàn khi FTSMain là Singleton.
        /// </summary>
        public async Task<DbTransaction> BeginTransactionAsync()
        {
            // 1. Tạo connection mới tinh cho riêng Request này
            DbConnection conn = _factory.CreateConnection()
                ?? throw new InvalidOperationException("Failed to create a database connection.");
            conn.ConnectionString = _connectionString;

            try
            {
                // 2. Mở kết nối
                await conn.OpenAsync();

                // 3. Khởi tạo Transaction từ kết nối này và return ra ngoài
                return await conn.BeginTransactionAsync();
            }
            catch (Exception)
            {
                // Nếu lỗi trong quá trình mở hoặc tạo trans, đóng kết nối ngay để tránh leak
                if (conn != null)
                {
                    await conn.DisposeAsync();
                }
                throw;
            }
        }

        /// <summary>
        /// Hàm Xác nhận và Lưu toàn bộ thay đổi dữ liệu của Transaction
        /// </summary>
        /// <param name="tran">Đối tượng transaction cần commit</param>
        public async Task CommitTransactionAsync(DbTransaction tran)
        {
            if (tran == null)
            {
                throw new ArgumentNullException(nameof(tran), "Transaction cung cấp không được null.");
            }

            try
            {
                // 1. Thực hiện commit xuống database
                await tran.CommitAsync();
            }
            catch (Exception)
            {
                // Nếu quá trình commit bị lỗi hệ thống, tự động rollback để bảo vệ dữ liệu
                try
                {
                    if (tran.Connection != null)
                    {
                        await tran.RollbackAsync();
                    }
                }
                catch
                {
                    // Nuốt lỗi rollback phụ nếu kết nối đã chết hẳn để ném lỗi commit chính ra ngoài
                }
                throw;
            }
            finally
            {
                // 2. Gọi hàm phụ trợ để đóng kết nối và giải phóng bộ nhớ sạch sẽ
                await ClearTransactionResourcesAsync(tran);
            }
        }

        /// <summary>
        /// Hàm Hủy bỏ toàn bộ thay đổi dữ liệu khi xảy ra lỗi
        /// </summary>
        /// <param name="tran">Đối tượng transaction cần hủy</param>
        public async Task RollbackTransactionAsync(DbTransaction tran)
        {
            // Nếu transaction đã null (hoặc đã bị hủy trước đó), bỏ qua để không làm crash luồng catch chính
            if (tran == null) return;

            try
            {
                // Kiểm tra nếu kết nối tới DB vẫn còn sống thì mới ra lệnh Rollback
                if (tran.Connection != null && tran.Connection.State == ConnectionState.Open)
                {
                    await tran.RollbackAsync();
                }
            }
            catch (Exception)
            {
                // Đọc ghi log nếu cần, tránh throw lỗi ở đây làm mất dấu vết (Stack Trace) của lỗi chính ở tầng nghiệp vụ
            }
            finally
            {
                // Đảm bảo luôn luôn giải phóng kết nối dù rollback thành công hay thất bại
                await ClearTransactionResourcesAsync(tran);
            }
        }

        /// <summary>
        /// Hàm phụ trợ dùng chung (Private) để dọn dẹp, đóng kết nối an toàn sau khi kết thúc Transaction
        /// </summary>
        private async Task ClearTransactionResourcesAsync(DbTransaction tran)
        {
            if (tran == null) return;

            // Lấy kết nối được đính kèm ngầm bên trong đối tượng transaction ra để dọn dẹp
            DbConnection? conn = tran.Connection;

            // 1. Giải phóng đối tượng Transaction trước
            await tran.DisposeAsync();

            // 2. Đóng và giải phóng kết nối gốc dưới Database để trả về Connection Pool
            if (conn != null)
            {
                if (conn.State == ConnectionState.Open)
                {
                    await conn.CloseAsync();
                }
                await conn.DisposeAsync();
            }
        }

        /// <summary>
        /// CreateCommand: Tạo DbCommand
        /// </summary>
        /// <param name="query">Câu lệnh: Cho phép rỗng để gán ở ngoài hàm</param>
        /// <param name="commandType">Loại câu lệnh</param>
        /// <param name="tran">Transaction</param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public DbCommand CreateCommand(string query, CommandType commandType = CommandType.Text, DbTransaction? tran = null)
        {
            // Fix for CS8600: Ensure that the result of _factory.CreateCommand() is not null before assigning it to a non-nullable variable.
            DbCommand command = _factory.CreateCommand() ?? throw new InvalidOperationException("Failed to create a database command.");
            command.CommandText = query;
            command.CommandType = commandType;
            if (tran != null)
            {
                // Bắt buộc command phải dùng chung Connection và Transaction từ ngoài truyền vào
                command.Connection = tran.Connection ?? throw new InvalidOperationException("Transaction does not have an associated connection.");
                command.Transaction = tran;
            }
            else
            {
                // Fix for CS8600: Ensure that the result of _factory.CreateConnection() is not null before assigning it to a non-nullable variable.
                DbConnection connection = _factory.CreateConnection() ?? throw new InvalidOperationException("Failed to create a database connection.");
                connection.ConnectionString = _connectionString;
                command.Connection = connection;
            }
            return command;
        }
        public DbCommand Clone(DbCommand cmd)
        {
            DbCommand command = this.CreateCommand(cmd.CommandText, cmd.CommandType);
            // Copy từng tham số sang command mới
            foreach (DbParameter p in cmd.Parameters)
            {
                DbParameter parameter = _factory.CreateParameter() ?? throw new InvalidOperationException("Failed to create a database parameter.");
                parameter.ParameterName = p.ParameterName;
                parameter.Value = p.Value ?? DBNull.Value;
                parameter.DbType = p.DbType;
                parameter.Direction = p.Direction;
                parameter.Size = p.Size;
                command.Parameters.Add(parameter);
            }
            return command;
        }

        // Thêm tham số cho DbCommand
        public void AddParameter(DbCommand command, string name, DbType dbType, object value, ParameterDirection direction = ParameterDirection.Input)
        {
            if (command == null)
                throw new ArgumentException("Command cannot be null.");
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Parameter name cannot be empty.");

            // Kiểm tra giá trị đầu vào để ngăn chặn các ký tự nguy hiểm
            //if (value is string stringValue && ContainsDangerousCharacters(stringValue))
            //    throw new ArgumentException("Parameter value contains invalid characters.");

            //Nếu Parameter đã tồn tại trong Command rồi, chỉ gán đè Value chứ không tạo mới
            if (command.Parameters.Contains(name))
            {
                command.Parameters[name].Value = value ?? DBNull.Value;
                command.Parameters[name].DbType = dbType;
                command.Parameters[name].Direction = direction;
                return; // Xong việc, cút luôn không chạy xuống đoạn tạo mới dưới nữa!
            }

            // Fix for CS8600: Ensure that the result of _factory.CreateParameter() is not null before assigning it to a non-nullable variable.
            DbParameter parameter = _factory.CreateParameter() ?? throw new InvalidOperationException("Failed to create a database parameter.");
            parameter.ParameterName = name;
            parameter.Value = value ?? DBNull.Value;
            parameter.DbType = dbType;
            parameter.Direction = direction;
            command.Parameters.Add(parameter);
        }

        // Kiểm tra các ký tự nguy hiểm trong chuỗi
        private bool ContainsDangerousCharacters(string input)
        {
            if (string.IsNullOrEmpty(input)) return false;
            string[] dangerousPatterns = { ";", "--", "/*", "*/" };
            foreach (var pattern in dangerousPatterns)
            {
                if (input.Contains(pattern))
                    return true;
            }
            return false;
        }
        /// <summary>
        /// Hàm thực thi câu lệnh truy vấn trả về 1 giá trị đơn
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        /// <exception cref="Exception"></exception>
        public object? ExecuteScalar(DbCommand command)
        {
            if (command == null)
                throw new ArgumentException("Command cannot be null.");

            try
            {
                if (command.Connection == null)
                {
                    command.Connection = _factory.CreateConnection() ?? throw new InvalidOperationException("Failed to create a database connection.");
                    command.Connection.ConnectionString = _connectionString;
                }

                if (command.Connection.State != ConnectionState.Open)
                {
                    command.Connection.Open();
                }

                // Execute the command and return the first column of the first row
                object? result = command.ExecuteScalar();
                return result;
            }
            catch (Exception ex)
            {
                //LogError(ex);
                throw new Exception("Error executing scalar query. Please contact the administrator.", ex);
            }
            finally
            {
                if (command.Connection != null && command.Connection.State == ConnectionState.Open)
                {
                    command.Connection.Close();
                }
            }
        }
        /// <summary>
        /// Hàm thực thi câu lệnh truy vấn trả về 1 giá trị đơn bất đồng bộ
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        /// <exception cref="DataException"></exception>
        public async Task<object?> ExecuteScalarAsync(DbCommand command, DbTransaction? tran = null)
        {
            object? result;
            if (command == null)
                throw new ArgumentException("Command cannot be null.");

            try
            {
                // 1. NẾU CÓ TRANSACTION TRUYỀN VÀO
                if (tran != null)
                {
                    // Bắt buộc command phải dùng chung Connection và Transaction từ ngoài truyền vào
                    command.Connection = tran.Connection ?? throw new InvalidOperationException("Transaction does not have an associated connection.");
                    command.Transaction = tran;
                    // KHÔNG gọi OpenAsync ở đây nữa vì bản chất Transaction hoạt động thì Connection đã phải Open sẵn từ tầng Service rồi.
                }
                else
                {
                    if (command.Connection == null)
                    {
                        command.Connection = _factory.CreateConnection() ?? throw new InvalidOperationException("Failed to create a database connection.");
                        command.Connection.ConnectionString = _connectionString;
                    }

                    if (command.Connection.State != ConnectionState.Open)
                    {
                        await command.Connection.OpenAsync();
                    }
                }

                // Execute the command and return the first column of the first row
                result = await command.ExecuteScalarAsync();

                /*
                * khởi tạo Transaction, Commit Và Rollback phải viết ở tầng service
                */

            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                // CHỈ ĐÓNG kết nối nếu lệnh này chạy ĐƠN LẺ (không có transaction)
                if (tran == null && command.Connection != null && command.Connection.State == ConnectionState.Open)
                {
                    await command.Connection.CloseAsync();
                }
            }
            return result;
        }
        /// <summary>
        /// Hàm thực thi câu lệnh không truy vấn (INSERT, UPDATE, DELETE)
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        /// <exception cref="DataException"></exception>
        public int ExecuteNonQuery(DbCommand command)
        {
            if (command == null)
                throw new ArgumentException("Command cannot be null.");
            try
            {
                if (command.Connection == null)
                {
                    command.Connection = _factory.CreateConnection() ?? throw new InvalidOperationException("Failed to create a database connection.");
                    command.Connection.ConnectionString = _connectionString;
                }

                if (command.Connection.State != ConnectionState.Open)
                {
                    command.Connection.Open();
                }
                return command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new DataException("Error executing non-query command (INSERT, UPDATE, DELETE).", ex);
            }
            finally
            {
                if (command.Connection != null && command.Connection.State == ConnectionState.Open)
                {
                    command.Connection.Close();
                }
            }
        }
        /// <summary>
        /// Hàm thực thi câu lệnh không truy vấn (INSERT, UPDATE, DELETE) bất đồng bộ
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        /// <exception cref="DataException"></exception>
        public async Task<int> ExecuteNonQueryAsync(DbCommand command, DbTransaction? tran = null)
        {
            if (command == null)
                throw new ArgumentNullException("Command cannot be null.");
            try
            {
                // 1. NẾU CÓ TRANSACTION TRUYỀN VÀO
                if (tran != null)
                {
                    // Bắt buộc command phải dùng chung Connection và Transaction từ ngoài truyền vào
                    command.Connection = tran.Connection ?? throw new InvalidOperationException("Transaction does not have an associated connection.");
                    command.Transaction = tran;
                    // KHÔNG gọi OpenAsync ở đây nữa vì bản chất Transaction hoạt động thì Connection đã phải Open sẵn từ tầng Service rồi.
                }
                else
                {
                    if (command.Connection == null)
                    {
                        command.Connection = _factory.CreateConnection() ?? throw new InvalidOperationException("Failed to create a database connection.");
                        command.Connection.ConnectionString = _connectionString;
                    }

                    if (command.Connection.State != ConnectionState.Open)
                    {
                        await command.Connection.OpenAsync();
                    }
                }
                
                return await command.ExecuteNonQueryAsync();
            }
            finally
            {
                if (tran == null && command.Connection != null && command.Connection.State == ConnectionState.Open)
                {
                    await command.Connection.CloseAsync();
                }
            }
        }
        public async Task<List<TEntity>> LoadEntitiesAsync<TEntity>(DbCommand command)
        {
            if (command == null)
                throw new ArgumentException("Command cannot be null.");
            var entities = new List<TEntity>();

            try
            {
                if (command.Connection == null)
                {
                    command.Connection = _factory.CreateConnection() ?? throw new InvalidOperationException("Failed to create a database connection.");
                }
                command.Connection.ConnectionString = _connectionString;

                if (command.Connection.State != ConnectionState.Open)
                {
                    await command.Connection.OpenAsync();
                }

                // === 2. Thực thi và Ánh xạ (Mapping) ===
                using (DbDataReader reader = await command.ExecuteReaderAsync())
                {
                    string colSign = reader.GetColumnSignature();
                    // Lặp qua kết quả và ánh xạ thủ công/reflection
                    while (await reader.ReadAsync())
                    {
                        // Gọi hàm ánh xạ từ Repository<TEntity> (MapWithReflection hoặc MapWithCache)
                        entities.Add(reader.MapWithCache<TEntity>(colSign));
                    }
                }
            }
            finally
            {
                if (command.Connection != null && command.Connection.State == ConnectionState.Open)
                {
                    await command.Connection.CloseAsync();
                }
            }

            return entities;
        }

        // Load dữ liệu vào DataTable từ DbCommand
        public DataTable LoadDataTable(DbCommand command, string tableName)
        {
            if (command == null)
                throw new ArgumentException("Command cannot be null.");
            if (string.IsNullOrWhiteSpace(tableName))
                throw new ArgumentException("Table name cannot be empty.");

            DataTable dataTable = new DataTable(tableName);

            try
            {
                if (command.Connection == null)
                {
                    command.Connection = _factory.CreateConnection() ?? throw new InvalidOperationException("Failed to create a database connection.");
                }
                command.Connection.ConnectionString = _connectionString;

                if (command.Connection.State != ConnectionState.Open)
                {
                    command.Connection.Open();
                }

                using (DbDataAdapter adapter = _factory.CreateDataAdapter() ?? throw new InvalidOperationException("Failed to create a database adapter."))
                {
                    adapter.SelectCommand = command;
                    adapter.Fill(dataTable);
                }
            }
            catch (Exception ex)
            {
                LogError(ex);
                throw new Exception("Error loading data into DataTable. Please contact the administrator.", ex);
            }
            finally
            {
                if (command.Connection != null && command.Connection.State == ConnectionState.Open)
                {
                    command.Connection.Close();
                }
            }

            return dataTable;
        }

        // Load dữ liệu vào DataSet
        // Load dữ liệu vào DataSet từ DbCommand
        // Load dữ liệu vào DataSet từ DbCommand
        public void LoadDataSet(DbCommand command, DataSet dataSet, string tableName)
        {
            if (command == null)
                throw new ArgumentException("Command cannot be null.");
            if (dataSet == null)
                throw new ArgumentException("DataSet cannot be null.");
            if (string.IsNullOrWhiteSpace(tableName))
                throw new ArgumentException("Table name cannot be empty.");

            try
            {
                if (command.Connection == null)
                {
                    command.Connection = _factory.CreateConnection();
                    // Fix for CS8602: Ensure that the `Connection` property is not null before accessing it.
                    if (command.Connection == null)
                    {
                        command.Connection = _factory.CreateConnection() ?? throw new InvalidOperationException("Failed to create a database connection.");
                    }
                    command.Connection.ConnectionString = _connectionString;
                }

                if (command.Connection.State != ConnectionState.Open)
                {
                    command.Connection.Open();
                }

                // Tạo DataTable tạm thời để lấy dữ liệu
                DataTable tempTable = new DataTable(tableName);

                using (DbDataAdapter adapter = _factory.CreateDataAdapter() ?? throw new InvalidOperationException("Failed to create a database adapter."))
                {
                    adapter.SelectCommand = command;
                    adapter.Fill(tempTable);
                }

                // Nếu bảng đã tồn tại trong DataSet, gộp dữ liệu với kiểm tra trùng lặp
                if (dataSet.Tables.Contains(tableName))
                {
                    // Fix for CS8600: Ensure that the result of dataSet.Tables[tableName] is not null before assigning it to a non-nullable variable.
                    DataTable? existingTable = dataSet.Tables[tableName];
                    if (existingTable == null)
                    {
                        throw new InvalidOperationException($"Table '{tableName}' does not exist in the DataSet.");
                    }
                    // Đảm bảo bảng có Primary Key (giả định cột đầu tiên là khóa chính)
                    if (existingTable.PrimaryKey.Length == 0 && existingTable.Columns.Count > 0)
                    {
                        existingTable.PrimaryKey = new DataColumn[] { existingTable.Columns[0] };
                    }

                    // Gộp dữ liệu với tùy chọn Upsert (giữ dòng duy nhất nếu trùng)
                    existingTable.Load(tempTable.CreateDataReader(), LoadOption.Upsert);
                }
                else
                {
                    // Nếu bảng chưa tồn tại, thêm vào DataSet
                    if (tempTable.Columns.Count > 0)
                    {
                        tempTable.PrimaryKey = new DataColumn[] { tempTable.Columns[0] }; // Giả định cột đầu tiên là khóa chính
                    }
                    dataSet.Tables.Add(tempTable.Copy());
                }
            }
            catch (Exception ex)
            {
                LogError(ex);
                throw new Exception("Error loading data into DataSet. Please contact the administrator.", ex);
            }
            finally
            {
                if (command.Connection != null && command.Connection.State == ConnectionState.Open)
                {
                    command.Connection.Close();
                }
            }
        }

        // Cập nhật dữ liệu từ DataTable vào cơ sở dữ liệu
        public void UpdateTable(DataTable dataTable, string tableName, string IdField, int commandTimeout = 30)
        {
            if (dataTable == null)
                throw new ArgumentException("DataTable cannot be null.");
            if (string.IsNullOrWhiteSpace(tableName))
                throw new ArgumentException("Table name cannot be empty.");

            using (DbConnection connection = _factory.CreateConnection() ?? throw new InvalidOperationException("Failed to create a database connection."))
            {
                connection.ConnectionString = _connectionString;
                connection.Open();

                // Bắt đầu transaction
                using (DbTransaction tran = connection.BeginTransaction())
                {
                    try
                    {
                        using (DbDataAdapter adapter = _factory.CreateDataAdapter() ?? throw new InvalidOperationException("Failed to create a database adapter."))
                        {
                            // Tạo DbCommandBuilder để tự động tạo các lệnh SQL
                            using (DbCommandBuilder builder = _factory.CreateCommandBuilder() ?? throw new InvalidOperationException("Failed to create a database command builder."))
                            {
                                builder.DataAdapter = adapter;
                                builder.SetAllValues = true; // Đảm bảo tất cả cột được cập nhật
                                adapter.TableMappings.Add("Table", tableName);

                                if (dataTable.Columns.Contains(IdField))
                                {
                                    DataColumn? columnid = dataTable.Columns[IdField];
                                    if (columnid == null)
                                        throw new ArgumentException($"The specified IdField '{IdField}' does not exist in the DataTable.", nameof(IdField));
                                    dataTable.PrimaryKey = new DataColumn[] { columnid };
                                }
                                else
                                {
                                    throw new ArgumentException($"The specified IdField '{IdField}' does not exist in the DataTable.", nameof(IdField));
                                }

                                // Tạo các lệnh SQL cho INSERT, UPDATE, DELETE
                                adapter.InsertCommand = builder.GetInsertCommand();
                                adapter.UpdateCommand = builder.GetUpdateCommand();
                                adapter.DeleteCommand = builder.GetDeleteCommand();

                                // Gán transaction cho các lệnh
                                adapter.InsertCommand.Transaction = tran;
                                adapter.UpdateCommand.Transaction = tran;
                                adapter.DeleteCommand.Transaction = tran;

                                // Thiết lập CommandTimeout
                                adapter.InsertCommand.CommandTimeout = commandTimeout;
                                adapter.UpdateCommand.CommandTimeout = commandTimeout;
                                adapter.DeleteCommand.CommandTimeout = commandTimeout;

                                // Cập nhật dữ liệu vào cơ sở dữ liệu
                                adapter.Update(dataTable);

                                // Commit transaction nếu mọi thứ thành công
                                tran.Commit();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Rollback transaction nếu có lỗi
                        try
                        {
                            tran.Rollback();
                        }
                        catch (Exception rollbackEx)
                        {
                            LogError(rollbackEx);
                            // Ghi log lỗi rollback nhưng không ném ra ngoài để tránh che lấp lỗi gốc
                        }

                        LogError(ex);
                        throw new Exception("Error updating data to database. Please contact the administrator.", ex);
                    }
                }
            }
        }

        public void UpdateTable(DataTable dataTable, string tableName, string IdField, DbTransaction tran, int commandTimeout = 30)
        {
            // Kiểm tra các tham số đầu vào
            if (dataTable == null)
                throw new ArgumentException("DataTable cannot be null.", nameof(dataTable));
            if (string.IsNullOrWhiteSpace(tableName))
                throw new ArgumentException("Table name cannot be empty.", nameof(tableName));
            if (tran == null)
                throw new ArgumentException("Transaction cannot be null.", nameof(tran));

            // Sử dụng DbConnection từ transaction
            DbConnection connection = tran.Connection ?? throw new InvalidOperationException("Transaction's connection is null.");

            // Sử dụng DbDataAdapter và DbCommandBuilder
            using (DbDataAdapter adapter = _factory.CreateDataAdapter() ?? throw new InvalidOperationException("Failed to create a database adapter."))
            {
                using (DbCommandBuilder builder = _factory.CreateCommandBuilder() ?? throw new InvalidOperationException("Failed to create a database command builder."))
                {
                    builder.DataAdapter = adapter;
                    builder.SetAllValues = true;
                    adapter.TableMappings.Add("Table", tableName);

                    if (dataTable.Columns.Contains(IdField))
                    {
                        DataColumn? columnid = dataTable.Columns[IdField];
                        if (columnid == null)
                            throw new ArgumentException($"The specified IdField '{IdField}' does not exist in the DataTable.", nameof(IdField));
                        dataTable.PrimaryKey = new DataColumn[] { columnid };
                    }
                    else
                    {
                        throw new ArgumentException($"The specified IdField '{IdField}' does not exist in the DataTable.", nameof(IdField));
                    }

                    // Lấy các lệnh INSERT, UPDATE, DELETE và gán transaction cho chúng
                    adapter.InsertCommand = builder.GetInsertCommand();
                    adapter.UpdateCommand = builder.GetUpdateCommand();
                    adapter.DeleteCommand = builder.GetDeleteCommand();

                    // Gán transaction và connection cho các lệnh
                    adapter.InsertCommand.Connection = connection;
                    adapter.UpdateCommand.Connection = connection;
                    adapter.DeleteCommand.Connection = connection;

                    adapter.InsertCommand.Transaction = tran;
                    adapter.UpdateCommand.Transaction = tran;
                    adapter.DeleteCommand.Transaction = tran;

                    // Thiết lập CommandTimeout
                    adapter.InsertCommand.CommandTimeout = commandTimeout;
                    adapter.UpdateCommand.CommandTimeout = commandTimeout;
                    adapter.DeleteCommand.CommandTimeout = commandTimeout;

                    try
                    {
                        // Cập nhật dữ liệu vào cơ sở dữ liệu
                        adapter.Update(dataTable);
                    }
                    catch (Exception ex)
                    {
                        // Hướng dẫn người dùng xử lý rollback ở hàm gọi
                        throw new Exception("Error updating data to database. Rollback should be handled by the caller.", ex);
                    }
                }
            }
        }

        // Ghi log lỗi
        private void LogError(Exception ex)
        {
            string logMessage = $"{DateTime.Now}: {ex.Message}\nStackTrace: {ex.StackTrace}\n";
            File.AppendAllText("error.log", logMessage); // Ghi vào tệp log
        }
    }
}
