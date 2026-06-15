using System;
using System.Collections.Generic;
using System.Data;
using KmsDesktop.Models;

namespace KmsDesktop.Services
{
    public class PSMClassroomStudentSumFactory
    {
        private readonly IDbConnection _conn;
        private readonly PSMClassroomFactory _crList;
        private int _eduYear;
        private readonly List<ClassroomStudentSum> _classroomStudentSumList = new List<ClassroomStudentSum>();

        private static readonly string SqlStdInClass =
            "select `รายชื่อนักเรียน`.`รหัสชั้นปี`, `รายชื่อนักเรียน`.`ห้อง`, " +
            "`นักศึกษา`.`รหัสเพศ`, count(`รายชื่อนักเรียน`.`รหัสประจำตัว`) as จำนวน " +
            "from รายชื่อนักเรียน inner join นักศึกษา on `รายชื่อนักเรียน`.`รหัสประจำตัว` = `นักศึกษา`.`รหัสประจำตัว` " +
            "where `รายชื่อนักเรียน`.`ปีการศึกษา` = ? and `นักศึกษา`.`รหัสสถานะภาพนักเรียน` not like '4%' " +
            "group by `รายชื่อนักเรียน`.`รหัสชั้นปี`, `รายชื่อนักเรียน`.`ห้อง`, `นักศึกษา`.`รหัสเพศ`;";

        public PSMClassroomStudentSumFactory(IDbConnection conn)
        {
            _conn = conn;
            _crList = new PSMClassroomFactory(conn);
        }

        public void SetEduYear(int eduYear)
        {
            _eduYear = eduYear;
            _crList.SetEduYear(eduYear);
        }

        public void ShowNullAdvisorClass(bool showNull)
        {
            _crList.ShowNullAdvisorClass(showNull);
        }

        public ClassroomStudentSum[] CreateClassroomInfoList()
        {
            try
            {
                var crl = _crList.GetClassroomList();
                if (_classroomStudentSumList.Count == 0)
                {
                    foreach (var cr in crl)
                    {
                        var sic = new ClassroomStudentSum(cr.GradeText, cr.ClassroomNumber)
                        {
                            GradeCode = cr.GradeCode,
                            EduYear = _eduYear
                        };
                        string advname = cr.AdvisorName ?? "";
                        string advsurname = cr.AdvisorSurname ?? "";
                        sic.setAdvisor($"{advname} {advsurname}".Trim());
                        _classroomStudentSumList.Add(sic);
                    }
                }
                else
                {
                    foreach (var sic in _classroomStudentSumList)
                    {
                        sic.MaleAmount = 0;
                        sic.FemaleAmount = 0;
                    }
                }

                using (var cmd = _conn.CreateCommand())
                {
                    cmd.CommandText = SqlStdInClass;
                    var p = cmd.CreateParameter();
                    p.Value = _eduYear;
                    cmd.Parameters.Add(p);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string grade = reader["รหัสชั้นปี"].ToString();
                            int classroom = Convert.ToInt32(reader["ห้อง"]);
                            int sex = Convert.ToInt32(reader["รหัสเพศ"]);
                            int amount = Convert.ToInt32(reader["จำนวน"]);

                            foreach (var sic in _classroomStudentSumList)
                            {
                                if (sic.GradeCode == grade && sic.Classroom == classroom)
                                {
                                    if (sex == 1)
                                    {
                                        sic.MaleAmount = amount;
                                    }
                                    else
                                    {
                                        sic.FemaleAmount = amount;
                                    }
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in PSMClassroomStudentSumFactory.CreateClassroomInfoList: " + ex.Message);
            }

            return _classroomStudentSumList.ToArray();
        }

        public void UpdateClassroomInfoList()
        {
            foreach (var sic in _classroomStudentSumList)
            {
                sic.MaleAmount = 0;
                sic.FemaleAmount = 0;
            }

            try
            {
                using (var cmd = _conn.CreateCommand())
                {
                    cmd.CommandText = SqlStdInClass;
                    var p = cmd.CreateParameter();
                    p.Value = _eduYear;
                    cmd.Parameters.Add(p);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string grade = reader["รหัสชั้นปี"].ToString();
                            int classroom = Convert.ToInt32(reader["ห้อง"]);
                            int sex = Convert.ToInt32(reader["รหัสเพศ"]);
                            int amount = Convert.ToInt32(reader["จำนวน"]);

                            foreach (var sic in _classroomStudentSumList)
                            {
                                if (sic.GradeCode == grade && sic.Classroom == classroom)
                                {
                                    if (sex == 1)
                                    {
                                        sic.MaleAmount = amount;
                                    }
                                    else
                                    {
                                        sic.FemaleAmount = amount;
                                    }
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in PSMClassroomStudentSumFactory.UpdateClassroomInfoList: " + ex.Message);
            }
        }

        public ClassroomStudentSum GetClassroom(string grade, int classroom)
        {
            foreach (var ci in _classroomStudentSumList)
            {
                if (ci.Grade == grade && ci.Classroom == classroom)
                {
                    return ci;
                }
            }
            return null;
        }

        public ClassroomStudentSum GetClassroom(string classroomName)
        {
            foreach (var ci in _classroomStudentSumList)
            {
                if (ci.Compare(classroomName))
                {
                    return ci;
                }
            }
            return null;
        }
    }
}
