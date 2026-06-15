using System;
using System.Collections.Generic;
using System.Data;
using KmsDesktop.Models;

namespace KmsDesktop.Services
{
    public class GradeDBFactory
    {
        private readonly List<Grade> _gradeList = new List<Grade>();

        public GradeDBFactory(IDbConnection conn)
        {
            GetData(conn);
        }

        private void GetData(IDbConnection conn)
        {
            try
            {
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT * FROM ชั้นปี WHERE ชั้นปี.รหัสระดับการศึกษา < '05'";
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string fullText = reader["ชั้นปีเต็ม"].ToString();
                            int classify = Convert.ToInt32(reader["รหัสระดับการศึกษา"]);
                            string gradeCode = reader["ชั้นปี"].ToString();
                            string psmCode = reader["รหัสชั้นปี"].ToString();
                            var gd = new Grade(gradeCode, psmCode, fullText, classify);
                            _gradeList.Add(gd);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in GradeDBFactory.GetData: " + ex.Message);
            }
        }

        public Grade ByCode(string gradeCode)
        {
            foreach (var grade in _gradeList)
            {
                if (grade.GCode == gradeCode)
                {
                    return grade;
                }
            }
            return null;
        }

        public Grade ByPSMCode(string psmGradeCode)
        {
            foreach (var grade in _gradeList)
            {
                if (grade.PCode == psmGradeCode)
                {
                    return grade;
                }
            }
            return null;
        }

        public Grade[] ByGClassify(int classify)
        {
            var result = new List<Grade>();
            foreach (var grade in _gradeList)
            {
                if (grade.GClassify == classify)
                {
                    result.Add(grade);
                }
            }
            return result.ToArray();
        }

        public Grade ByFullName(string fullName)
        {
            foreach (var grade in _gradeList)
            {
                if (grade.GFullText == fullName)
                {
                    return grade;
                }
            }
            return null;
        }

        public Grade[] GradeList()
        {
            return _gradeList.ToArray();
        }

        public string[] GetGCode()
        {
            var list = new List<string>();
            foreach (var grade in _gradeList)
            {
                list.Add(grade.GCode);
            }
            return list.ToArray();
        }
    }
}
