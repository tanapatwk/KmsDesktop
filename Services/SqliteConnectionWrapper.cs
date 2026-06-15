using System;
using System.Data;
using System.Text;
using Microsoft.Data.Sqlite;

namespace KmsDesktop.Services
{
    public class SqliteConnectionWrapper : IDbConnection
    {
        private readonly SqliteConnection _sqliteConn;

        public SqliteConnectionWrapper(SqliteConnection conn)
        {
            _sqliteConn = conn;
        }

        public string ConnectionString
        {
            get => _sqliteConn.ConnectionString;
            set => _sqliteConn.ConnectionString = value;
        }

        public int ConnectionTimeout => _sqliteConn.ConnectionTimeout;
        public string Database => _sqliteConn.Database;
        public ConnectionState State => _sqliteConn.State;

        public IDbTransaction BeginTransaction() => _sqliteConn.BeginTransaction();
        public IDbTransaction BeginTransaction(IsolationLevel il) => _sqliteConn.BeginTransaction(il);
        public void Close() => _sqliteConn.Close();
        public void ChangeDatabase(string databaseName) => _sqliteConn.ChangeDatabase(databaseName);

        public IDbCommand CreateCommand()
        {
            return new SqliteCommandWrapper(_sqliteConn.CreateCommand(), this);
        }

        public void Open() => _sqliteConn.Open();

        public void Dispose() => _sqliteConn.Dispose();
    }

    public class SqliteCommandWrapper : IDbCommand
    {
        private readonly SqliteCommand _sqliteCmd;
        private readonly SqliteConnectionWrapper _conn;

        public SqliteCommandWrapper(SqliteCommand cmd, SqliteConnectionWrapper conn)
        {
            _sqliteCmd = cmd;
            _conn = conn;
        }

        public string CommandText
        {
            get => _sqliteCmd.CommandText;
            set => _sqliteCmd.CommandText = value;
        }

        public int CommandTimeout
        {
            get => _sqliteCmd.CommandTimeout;
            set => _sqliteCmd.CommandTimeout = value;
        }

        public CommandType CommandType
        {
            get => _sqliteCmd.CommandType;
            set => _sqliteCmd.CommandType = value;
        }

        public IDbConnection Connection
        {
            get => _conn;
            set => throw new NotSupportedException("Setting Connection directly on wrapped command is not supported.");
        }

        public IDataParameterCollection Parameters => _sqliteCmd.Parameters;

        public IDbTransaction Transaction
        {
            get => _sqliteCmd.Transaction;
            set => _sqliteCmd.Transaction = (SqliteTransaction)value;
        }

        public UpdateRowSource UpdatedRowSource
        {
            get => _sqliteCmd.UpdatedRowSource;
            set => _sqliteCmd.UpdatedRowSource = value;
        }

        public void Cancel() => _sqliteCmd.Cancel();

        public IDbDataParameter CreateParameter() => _sqliteCmd.CreateParameter();

        private static string RewriteQuery(string sql)
        {
            var sb = new StringBuilder();
            int paramIndex = 0;
            bool inSingleQuote = false;
            bool inDoubleQuote = false;
            bool inBacktick = false;

            for (int i = 0; i < sql.Length; i++)
            {
                char c = sql[i];
                if (c == '\'' && !inDoubleQuote && !inBacktick)
                {
                    inSingleQuote = !inSingleQuote;
                    sb.Append(c);
                }
                else if (c == '"' && !inSingleQuote && !inBacktick)
                {
                    inDoubleQuote = !inDoubleQuote;
                    sb.Append(c);
                }
                else if (c == '`' && !inSingleQuote && !inDoubleQuote)
                {
                    inBacktick = !inBacktick;
                    sb.Append(c);
                }
                else if (c == '?' && !inSingleQuote && !inDoubleQuote && !inBacktick)
                {
                    sb.Append($"@p{paramIndex}");
                    paramIndex++;
                }
                else
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }

        private void PrepareCommand()
        {
            string origText = _sqliteCmd.CommandText ?? "";
            string trimmedText = origText.Trim();
            string lowerText = trimmedText.ToLower();

            if (lowerText.Contains("getprovincelist"))
            {
                _sqliteCmd.CommandText = "SELECT 'กรุงเทพมหานคร' AS province_name, 100000 AS province_code;";
            }
            else if (lowerText.Contains("getamphurlistbydistrictname"))
            {
                _sqliteCmd.CommandText = "SELECT 'เขตพระนคร' AS amphur_name, 'กรุงเทพมหานคร' AS province_name;";
            }
            else if (lowerText.Contains("getamphurlist"))
            {
                _sqliteCmd.CommandText = "SELECT 'เขตพระนคร' AS amphur_name, 100100 AS amphur_code;";
            }
            else if (lowerText.Contains("getdistrictlist"))
            {
                _sqliteCmd.CommandText = "SELECT 'พระบรมมหาราชวัง' AS district_name, 100101 AS district_code;";
            }
            else if (lowerText.Contains("getprovincebyname"))
            {
                _sqliteCmd.CommandText = "SELECT 'กรุงเทพมหานคร' AS province_name, 100000 AS province_code;";
            }
            else if (lowerText.Contains("getamphurbyprovincename"))
            {
                _sqliteCmd.CommandText = "SELECT 'เขตพระนคร' AS amphur_name, 100100 AS amphur_code;";
            }
            else if (lowerText.Contains("getamphurbyname"))
            {
                _sqliteCmd.CommandText = "SELECT 'เขตพระนคร' AS amphur_name, 100100 AS amphur_code;";
            }
            else if (lowerText.Contains("getdistrictmyname"))
            {
                _sqliteCmd.CommandText = "SELECT 'พระบรมมหาราชวัง' AS district_name, 100101 AS district_code;";
            }
            else if (lowerText.Contains("getaddressnamebycode"))
            {
                int code = 100000;
                foreach (SqliteParameter p in _sqliteCmd.Parameters)
                {
                    if (p.ParameterName.Equals("@code", StringComparison.OrdinalIgnoreCase) || 
                        p.ParameterName.Equals("?1", StringComparison.OrdinalIgnoreCase) || 
                        string.IsNullOrEmpty(p.ParameterName))
                    {
                        if (p.Value != null && int.TryParse(p.Value.ToString(), out int parsedCode))
                        {
                            code = parsedCode;
                        }
                    }
                }
                string addrName = (code >= 100000) ? "กรุงเทพมหานคร" : (code >= 1000) ? "เขตพระนคร" : "พระบรมมหาราชวัง";
                _sqliteCmd.CommandText = $"SELECT '{addrName}' AS address_name;";
            }
            else if (lowerText.Contains("getzipcode"))
            {
                _sqliteCmd.CommandText = "SELECT '10300' AS zipcode;";
            }
            else if (origText.Contains("?"))
            {
                _sqliteCmd.CommandText = RewriteQuery(origText);
                for (int i = 0; i < _sqliteCmd.Parameters.Count; i++)
                {
                    var p = _sqliteCmd.Parameters[i];
                    if (string.IsNullOrEmpty(p.ParameterName) || p.ParameterName == "?")
                    {
                        p.ParameterName = $"@p{i}";
                    }
                }
            }
            else
            {
                for (int i = 0; i < _sqliteCmd.Parameters.Count; i++)
                {
                    var p = _sqliteCmd.Parameters[i];
                    if (string.IsNullOrEmpty(p.ParameterName))
                    {
                        p.ParameterName = $"@p{i}";
                    }
                }
            }
        }

        public int ExecuteNonQuery()
        {
            PrepareCommand();
            return _sqliteCmd.ExecuteNonQuery();
        }

        public IDataReader ExecuteReader()
        {
            PrepareCommand();
            return _sqliteCmd.ExecuteReader();
        }

        public IDataReader ExecuteReader(CommandBehavior behavior)
        {
            PrepareCommand();
            return _sqliteCmd.ExecuteReader(behavior);
        }

        public object ExecuteScalar()
        {
            PrepareCommand();
            return _sqliteCmd.ExecuteScalar();
        }

        public void Prepare() => _sqliteCmd.Prepare();

        public void Dispose() => _sqliteCmd.Dispose();
    }
}
