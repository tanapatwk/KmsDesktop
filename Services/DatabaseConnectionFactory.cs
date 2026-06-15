using System;
using System.Data;
using System.Data.OleDb;
using System.Runtime.InteropServices;
using MySqlConnector;
using Microsoft.Data.Sqlite;

namespace KmsDesktop.Services
{
    public static class DatabaseConnectionFactory
    {
        private static IDbConnection GetSqliteConnection()
        {
            var conn = new SqliteConnection("Data Source=KmsTest.db;");
            conn.Open();
            SqliteSeeder.Seed(conn);
            return new SqliteConnectionWrapper(conn);
        }

        public static IDbConnection AccessConnection(string fileName, string user, string password)
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                Console.WriteLine("Non-Windows OS detected. Falling back to SQLite database for testing.");
                return GetSqliteConnection();
            }

            try
            {
                // Connect using ACE OLEDB provider (works on Windows 10/11)
                string connectionString = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={fileName};";
                if (!string.IsNullOrEmpty(user) || !string.IsNullOrEmpty(password))
                {
                    connectionString += $"User Id={user};Password={password};";
                }
                var conn = new OleDbConnection(connectionString);
                conn.Open();
                return conn;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Access OLEDB connection failed: {ex.Message}. Falling back to SQLite database for testing.");
                return GetSqliteConnection();
            }
        }

        public static IDbConnection AccessConnection(string fileName, string mdwFile, string user, string password)
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                Console.WriteLine("Non-Windows OS detected. Falling back to SQLite database for testing.");
                return GetSqliteConnection();
            }

            try
            {
                // Connect using ACE OLEDB provider and MDW system database (workgroup information file)
                string connectionString = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={fileName};Jet OLEDB:System Database={mdwFile};";
                if (!string.IsNullOrEmpty(user) || !string.IsNullOrEmpty(password))
                {
                    connectionString += $"User Id={user};Password={password};";
                }
                else
                {
                    connectionString += "User Id=admin;Password=;";
                }
                var conn = new OleDbConnection(connectionString);
                conn.Open();
                return conn;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Access OLEDB connection failed: {ex.Message}. Falling back to SQLite database for testing.");
                return GetSqliteConnection();
            }
        }

        public static IDbConnection MariaConnection(string url, string user, string password)
        {
            try
            {
                // Reformat Java URL e.g. "//localhost:3306/klubpetdb" to C# Host/Port/Database
                string host = "localhost";
                string port = "3306";
                string database = "klubpetdb";

                string cleanUrl = url.Replace("//", "");
                var parts = cleanUrl.Split('/');
                if (parts.Length > 0)
                {
                    var hostPort = parts[0].Split(':');
                    host = hostPort[0];
                    if (hostPort.Length > 1)
                    {
                        port = hostPort[1];
                    }
                }
                if (parts.Length > 1)
                {
                    database = parts[1];
                }

                string connectionString = $"Server={host};Port={port};Database={database};Uid={user};Pwd={password};CharSet=utf8;";
                var conn = new MySqlConnection(connectionString);
                conn.Open();
                return conn;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"MariaDB connection failed: {ex.Message}. Falling back to SQLite database for testing.");
                return GetSqliteConnection();
            }
        }

        public static IDbConnection MariaConnection()
        {
            // Default configuration matching Java's class defaults
            return MariaConnection("localhost:3306/klubpetdb", "root", "ta1234jor");
        }
    }
}

