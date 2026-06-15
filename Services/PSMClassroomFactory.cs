using System;
using System.Collections.Generic;
using System.Data;
using KmsDesktop.Models;

namespace KmsDesktop.Services
{
    public class PSMClassroomFactory : IDisposable
    {
        private static readonly string SqlClassroomListShowNullAdv = 
            "select `ชั้นปี`.`ชั้นปี`,`ชั้นปี`.`รหัสชั้นปี`,`ห้อง`.`ห้อง`," +
            "`บุคลากร`.`คำนำหน้า`,`บุคลากร`.`ชื่อ`,`บุคลากร`.`สกุล` " +
            "from ชั้นปี inner join (ห้อง left join บุคลากร " +
            "on `ห้อง`.`รหัสครูประจำชั้น` = `บุคลากร`.`รหัสประจำตัว`) " +
            "on `ชั้นปี`.`รหัสชั้นปี` = `ห้อง`.`รหัสชั้นปี` where `ห้อง`.`ปีการศึกษา` = ? " +
            "order by `ชั้นปี`.`รหัสชั้นปี`, `ห้อง`.`ห้อง`; ";

        private static readonly string SqlClassroomList = 
            "select `ชั้นปี`.`ชั้นปี`,`ชั้นปี`.`รหัสชั้นปี`,`ห้อง`.`ห้อง`," +
            "`บุคลากร`.`คำนำหน้า`,`บุคลากร`.`ชื่อ`,`บุคลากร`.`สกุล` " +
            "from ชั้นปี inner join (ห้อง inner join บุคลากร " +
            "on `ห้อง`.`รหัสครูประจำชั้น` = `บุคลากร`.`รหัสประจำตัว`) " +
            "on `ชั้นปี`.`รหัสชั้นปี` = `ห้อง`.`รหัสชั้นปี` where `ห้อง`.`ปีการศึกษา` = ? " +
            "order by `ชั้นปี`.`รหัสชั้นปี`, `ห้อง`.`ห้อง`; ";

        private static readonly string SqlMaxClassNumber = 
            "select count(ห้อง.ห้อง) as classCount " +
            "from ห้อง inner join ชั้นปี on ห้อง.รหัสชั้นปี = ชั้นปี.รหัสชั้นปี " +
            "where ห้อง.ปีการศึกษา = ? and ชั้นปี.ชั้นปี = ?;";

        private readonly IDbConnection _conn;
        private int _eduYear;
        private bool _showNullAdvisor;
        private readonly List<Classroom> _classroomList = new List<Classroom>();

        public PSMClassroomFactory(IDbConnection conn)
        {
            _conn = conn;
        }

        public void ShowNullAdvisorClass(bool showNull)
        {
            _showNullAdvisor = showNull;
        }

        public void SetEduYear(int eduYear)
        {
            _eduYear = eduYear;
        }

        public Classroom[] GetClassroomList()
        {
            _classroomList.Clear();
            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    cmd.CommandText = _showNullAdvisor ? SqlClassroomListShowNullAdv : SqlClassroomList;
                    
                    var p = cmd.CreateParameter();
                    p.Value = _eduYear;
                    cmd.Parameters.Add(p);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var cr = new Classroom
                            {
                                GradeText = reader["ชั้นปี"].ToString(),
                                GradeCode = reader["รหัสชั้นปี"].ToString(),
                                ClassroomNumber = Convert.ToInt32(reader["ห้อง"]),
                                PrefixAdv = reader["คำนำหน้า"] != DBNull.Value ? reader["คำนำหน้า"].ToString() : null,
                                AdvisorName = reader["ชื่อ"] != DBNull.Value ? reader["ชื่อ"].ToString() : null,
                                AdvisorSurname = reader["สกุล"] != DBNull.Value ? reader["สกุล"].ToString() : null
                            };
                            _classroomList.Add(cr);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in PSMClassroomFactory.GetClassroomList: " + ex.Message);
            }
            return _classroomList.ToArray();
        }

        public Classroom GetClassroom(string gradeCode, int classroomNumber)
        {
            foreach (var cs in _classroomList)
            {
                if (cs.GradeCode == gradeCode && cs.ClassroomNumber == classroomNumber)
                {
                    return cs;
                }
            }
            return null;
        }

        public int GetMaxClassroom(string gradeText)
        {
            int classCount = 0;
            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    cmd.CommandText = SqlMaxClassNumber;
                    
                    var p1 = cmd.CreateParameter();
                    p1.Value = _eduYear;
                    cmd.Parameters.Add(p1);

                    var p2 = cmd.CreateParameter();
                    p2.Value = gradeText;
                    cmd.Parameters.Add(p2);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            classCount = Convert.ToInt32(reader["classCount"]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in PSMClassroomFactory.GetMaxClassroom: " + ex.Message);
            }
            return classCount;
        }

        public void Dispose()
        {
            // Nothing special to dispose since connection is managed outside
        }
    }
}
