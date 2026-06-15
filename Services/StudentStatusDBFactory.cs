using System;
using System.Collections.Generic;
using System.Data;
using KmsDesktop.Models;

namespace KmsDesktop.Services
{
    public class StudentStatusDBFactory
    {
        private readonly IDbConnection _conn;

        public StudentStatusDBFactory(IDbConnection conn)
        {
            _conn = conn;
        }

        public StudentStatus ByCode(int code)
        {
            StudentStatus stdStatus = null;
            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    cmd.CommandText = "select * from ref_studentstatus where status_code = ?";
                    var p = cmd.CreateParameter();
                    p.Value = code;
                    cmd.Parameters.Add(p);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string status = reader["status"].ToString();
                            stdStatus = new StudentStatus(code, status);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in StudentStatusDBFactory.ByCode: " + ex.Message);
            }
            return stdStatus;
        }

        public StudentStatus ByText(string status)
        {
            StudentStatus stdStatus = null;
            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    cmd.CommandText = "select * from ref_studentstatus where status = ?";
                    var p = cmd.CreateParameter();
                    p.Value = status;
                    cmd.Parameters.Add(p);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int code = Convert.ToInt32(reader["status_code"]);
                            stdStatus = new StudentStatus(code, status);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in StudentStatusDBFactory.ByText: " + ex.Message);
            }
            return stdStatus;
        }

        public StudentStatus[] GetStudentStatusList()
        {
            var list = new List<StudentStatus>();
            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    cmd.CommandText = "select * from ref_studentstatus";
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int code = Convert.ToInt32(reader["status_code"]);
                            string status = reader["status"].ToString();
                            list.Add(new StudentStatus(code, status));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in StudentStatusDBFactory.GetStudentStatusList: " + ex.Message);
            }
            return list.ToArray();
        }
    }
}
