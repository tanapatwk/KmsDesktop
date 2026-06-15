using System;
using System.Collections.Generic;
using System.Data;
using KmsDesktop.Models;

namespace KmsDesktop.Services
{
    public class StudentPSM_RefDBManager
    {
        private static readonly string SqlFieldList = 
            "นักศึกษา.`รหัสประจำตัว`, นักศึกษา.`รหัสประจำตัวประชาชน`, นักศึกษา.`คำนำหน้าชื่อ`, " +
            "นักศึกษา.`ชื่อ`, นักศึกษา.`สกุล`, นักศึกษา.`รหัสสถานะภาพนักเรียน`, " +
            "นักศึกษา.`รหัสเพศ`, นักศึกษา.`รหัสคำนำหน้าชื่อ`, รายชื่อนักเรียน.`รหัสชั้นปี`, " +
            "รายชื่อนักเรียน.`ห้อง` ";

        private static readonly string SqlFieldFullList = 
            "นักศึกษา.`รหัสประจำตัว`, นักศึกษา.`รหัสประจำตัวประชาชน`, นักศึกษา.`คำนำหน้าชื่อ`, " +
            "นักศึกษา.`ชื่อ`, นักศึกษา.`สกุล`, นักศึกษา.`รหัสความพิการ`, นักศึกษา.`วัน เดือน ปีเกิด`, " +
            "นักศึกษา.`วันที่รับเข้าเรียน`, นักศึกษา.`สถานศึกษาเดิม`, นักศึกษา.`รหัสจังหวัดสถานศึกษาเดิม`, " +
            "นักศึกษา.`วันที่ออก`, นักศึกษา.`สาเหตุการออก`, นักศึกษา.`รหัสสถานะภาพนักเรียน`, " +
            "นักศึกษา.`เลขทะเบียนคนพิการ`, นักศึกษา.`รหัสเพศ`, นักศึกษา.`รหัสคำนำหน้าชื่อ`, " +
            "นักศึกษา.`รหัสศาสนา`, นักศึกษา.`ที่อยู่ปัจจุบันนักเรียน`, นักศึกษา.`รหัสตำบล`, " +
            "นักศึกษา.`รหัสคำนำหน้าชื่อบิดา`, นักศึกษา.`ชื่อบิดา`, นักศึกษา.`สกุลบิดา`, " +
            "นักศึกษา.`รหัสคำนำหน้าชื่อมารดา`, นักศึกษา.`ชื่อมารดา`, นักศึกษา.`สกุลมารดา`, " +
            "นักศึกษา.`รหัสคำนำหน้าชื่อผู้ปกครอง`, นักศึกษา.`ชื่อผู้ปกครอง`, นักศึกษา.`สกุลผู้ปกครอง`, " +
            "นักศึกษา.`โทรที่อยู่ปัจจุบันนักเรียน`, นักศึกษา.`โทรที่บ้านบิดา`, นักศึกษา.`โทรที่บ้านมารดา`, " +
            "นักศึกษา.`โทรที่อยู่ปัจจุบันผู้ปกครอง`, รายชื่อนักเรียน.`ปีการศึกษา`, " +
            "รายชื่อนักเรียน.`รหัสประจำตัว`, รายชื่อนักเรียน.`รหัสชั้นปี`, รายชื่อนักเรียน.`ห้อง`, " +
            "นักศึกษา.`รหัสไปรษณีย์ที่อยู่ปัจจุบันนักเรียน` ";

        private readonly IDbConnection _connPSM; // Access
        private readonly IDbConnection _connDB;  // MariaDB
        private int _eduYear;
        private readonly ReferenceClassDBFactory _rcf;

        public StudentPSM_RefDBManager(IDbConnection connPSM, IDbConnection connDB)
        {
            _connPSM = connPSM;
            _connDB = connDB;
            _rcf = new ReferenceClassDBFactory(_connDB);
        }

        public void SetEduYear(int eduYear)
        {
            _eduYear = eduYear;
        }

        private Student[] ResultSetToStudent(IDataReader stdRs)
        {
            var stdList = new List<Student>();
            while (stdRs.Read())
            {
                int stdId = Convert.ToInt32(stdRs["รหัสประจำตัว"]);
                var std = new Student(stdId);

                string prefixText = stdRs["คำนำหน้าชื่อ"].ToString();
                var stfPf = _rcf.GetPrefixByFullText(prefixText);
                std.Prefix = stfPf;

                Sex sex = (stfPf != null && stfPf.Thai == "เด็กชาย") ? Sex.MALE : Sex.FEMALE;
                std.Sex = sex;

                std.StdName = stdRs["ชื่อ"].ToString();
                std.StdSurname = stdRs["สกุล"].ToString();
                std.NationId = stdRs["รหัสประจำตัวประชาชน"].ToString();

                int statusVal = Convert.ToInt32(stdRs["รหัสสถานะภาพนักเรียน"]);
                std.StudentStatus = _rcf.GetStdStatusByCode(statusVal);
                std.Classroom = Convert.ToInt32(stdRs["ห้อง"]);

                string gradeCode = stdRs["รหัสชั้นปี"].ToString();
                std.Grade = _rcf.GetGradeByCode(gradeCode);

                std.Flag = Student.StudentFlag.OK;
                stdList.Add(std);
            }
            return stdList.ToArray();
        }

        public Student GetStudentById(int sid)
        {
            try
            {
                using (var cmd = _connPSM.CreateCommand())
                {
                    cmd.CommandText = $"SELECT {SqlFieldList} FROM นักศึกษา INNER JOIN รายชื่อนักเรียน " +
                                     $"ON นักศึกษา.`รหัสประจำตัว` = รายชื่อนักเรียน.`รหัสประจำตัว` " +
                                     $"WHERE รายชื่อนักเรียน.`ปีการศึกษา` = ? AND นักศึกษา.`รหัสประจำตัว` = ?;";
                    
                    var p1 = cmd.CreateParameter();
                    p1.Value = _eduYear.ToString();
                    cmd.Parameters.Add(p1);

                    var p2 = cmd.CreateParameter();
                    p2.Value = sid.ToString();
                    cmd.Parameters.Add(p2);

                    using (var reader = cmd.ExecuteReader())
                    {
                        var list = ResultSetToStudent(reader);
                        if (list.Length > 0) return list[0];
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in StudentPSM_RefDBManager.GetStudentById: " + ex.Message);
            }
            return null;
        }

        public Student GetStudentByPid(string pid)
        {
            try
            {
                using (var cmd = _connPSM.CreateCommand())
                {
                    cmd.CommandText = $"SELECT {SqlFieldList} FROM นักศึกษา INNER JOIN รายชื่อนักเรียน " +
                                     $"ON นักศึกษา.`รหัสประจำตัว` = รายชื่อนักเรียน.`รหัสประจำตัว` " +
                                     $"WHERE รายชื่อนักเรียน.`ปีการศึกษา` = ? AND นักศึกษา.`รหัสประจำตัวประชาชน` = ?;";

                    var p1 = cmd.CreateParameter();
                    p1.Value = _eduYear.ToString();
                    cmd.Parameters.Add(p1);

                    var p2 = cmd.CreateParameter();
                    p2.Value = pid;
                    cmd.Parameters.Add(p2);

                    using (var reader = cmd.ExecuteReader())
                    {
                        var list = ResultSetToStudent(reader);
                        if (list.Length > 0) return list[0];
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in StudentPSM_RefDBManager.GetStudentByPid: " + ex.Message);
            }
            return null;
        }

        public Student[] GetStudentByName(string name, string surName)
        {
            try
            {
                using (var cmd = _connPSM.CreateCommand())
                {
                    cmd.CommandText = $"SELECT {SqlFieldList} FROM นักศึกษา INNER JOIN รายชื่อนักเรียน " +
                                     $"ON นักศึกษา.`รหัสประจำตัว` = รายชื่อนักเรียน.`รหัสประจำตัว` " +
                                     $"WHERE รายชื่อนักเรียน.`ปีการศึกษา` = ? AND นักศึกษา.`ชื่อ` LIKE ? AND นักศึกษา.`สกุล` LIKE ?;";

                    var p1 = cmd.CreateParameter();
                    p1.Value = _eduYear.ToString();
                    cmd.Parameters.Add(p1);

                    var p2 = cmd.CreateParameter();
                    p2.Value = "%" + name + "%";
                    cmd.Parameters.Add(p2);

                    var p3 = cmd.CreateParameter();
                    p3.Value = "%" + surName + "%";
                    cmd.Parameters.Add(p3);

                    using (var reader = cmd.ExecuteReader())
                    {
                        return ResultSetToStudent(reader);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in StudentPSM_RefDBManager.GetStudentByName: " + ex.Message);
            }
            return Array.Empty<Student>();
        }

        public Student[] GetStudentByClass(string classroom, StudentStatus stdStatus)
        {
            string[] cr;
            if (classroom.StartsWith("ตอ."))
            {
                cr = classroom.Split(' ');
            }
            else
            {
                cr = classroom.Split('/');
            }

            if (cr.Length < 2) return Array.Empty<Student>();

            try
            {
                using (var cmd = _connPSM.CreateCommand())
                {
                    if (stdStatus != null)
                    {
                        cmd.CommandText = $"SELECT {SqlFieldList} FROM นักศึกษา INNER JOIN รายชื่อนักเรียน " +
                                         $"ON นักศึกษา.`รหัสประจำตัว` = รายชื่อนักเรียน.`รหัสประจำตัว` " +
                                         $"WHERE รายชื่อนักเรียน.`รหัสชั้นปี` = ? " +
                                         $" AND รายชื่อนักเรียน.`ห้อง` = ? " +
                                         $" AND รายชื่อนักเรียน.`ปีการศึกษา` = ? AND นักศึกษา.`รหัสสถานะภาพนักเรียน` = ?;";

                        var p1 = cmd.CreateParameter();
                        p1.Value = _rcf.GetGradeByCode(cr[0]).PCode;
                        cmd.Parameters.Add(p1);

                        var p2 = cmd.CreateParameter();
                        p2.Value = int.Parse(cr[1]);
                        cmd.Parameters.Add(p2);

                        var p3 = cmd.CreateParameter();
                        p3.Value = _eduYear.ToString();
                        cmd.Parameters.Add(p3);

                        var p4 = cmd.CreateParameter();
                        p4.Value = stdStatus.Code;
                        cmd.Parameters.Add(p4);
                    }
                    else
                    {
                        cmd.CommandText = $"SELECT {SqlFieldList} FROM นักศึกษา INNER JOIN รายชื่อนักเรียน " +
                                         $"ON นักศึกษา.`รหัสประจำตัว` = รายชื่อนักเรียน.`รหัสประจำตัว` " +
                                         $"WHERE รายชื่อนักเรียน.`ปีการศึกษา` = ? " +
                                         $" AND รายชื่อนักเรียน.`รหัสชั้นปี` = ? " +
                                         $" AND รายชื่อนักเรียน.`ห้อง` = ?;";

                        var p1 = cmd.CreateParameter();
                        p1.Value = _eduYear.ToString();
                        cmd.Parameters.Add(p1);

                        var p2 = cmd.CreateParameter();
                        p2.Value = _rcf.GetGradeByCode(cr[0]).PCode;
                        cmd.Parameters.Add(p2);

                        var p3 = cmd.CreateParameter();
                        p3.Value = int.Parse(cr[1]);
                        cmd.Parameters.Add(p3);
                    }

                    using (var reader = cmd.ExecuteReader())
                    {
                        return ResultSetToStudent(reader);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in StudentPSM_RefDBManager.GetStudentByClass: " + ex.Message);
            }
            return Array.Empty<Student>();
        }

        public Student[] GetAllStudent()
        {
            try
            {
                using (var cmd = _connPSM.CreateCommand())
                {
                    cmd.CommandText = $"SELECT {SqlFieldList} FROM นักศึกษา INNER JOIN รายชื่อนักเรียน " +
                                     $"ON นักศึกษา.`รหัสประจำตัว` = รายชื่อนักเรียน.`รหัสประจำตัว` " +
                                     $"WHERE รายชื่อนักเรียน.`ปีการศึกษา` = ?;";

                    var p = cmd.CreateParameter();
                    p.Value = _eduYear.ToString();
                    cmd.Parameters.Add(p);

                    using (var reader = cmd.ExecuteReader())
                    {
                        return ResultSetToStudent(reader);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in StudentPSM_RefDBManager.GetAllStudent: " + ex.Message);
            }
            return Array.Empty<Student>();
        }

        public Student ReadStudentDetail(Student student)
        {
            try
            {
                using (var cmd = _connPSM.CreateCommand())
                {
                    cmd.CommandText = $"SELECT {SqlFieldFullList} FROM นักศึกษา INNER JOIN รายชื่อนักเรียน " +
                                     $"ON นักศึกษา.`รหัสประจำตัว` = รายชื่อนักเรียน.`รหัสประจำตัว` " +
                                     $"WHERE นักศึกษา.`รหัสประจำตัว` = ?;";

                    var p = cmd.CreateParameter();
                    p.Value = student.StdId.ToString();
                    cmd.Parameters.Add(p);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            student.Prefix = _rcf.GetPrefixByFullText(reader["คำนำหน้าชื่อ"].ToString());
                            student.Sex = (student.Prefix != null && student.Prefix.Thai == "เด็กชาย") ? Sex.MALE : Sex.FEMALE;
                            student.StdName = reader["ชื่อ"].ToString();
                            student.StdSurname = reader["สกุล"].ToString();
                            student.NationId = reader["รหัสประจำตัวประชาชน"].ToString();
                            
                            student.BirthDate = reader["วัน เดือน ปีเกิด"] != DBNull.Value ? Convert.ToDateTime(reader["วัน เดือน ปีเกิด"]) : (DateTime?)null;
                            student.AdmissionDate = reader["วันที่รับเข้าเรียน"] != DBNull.Value ? Convert.ToDateTime(reader["วันที่รับเข้าเรียน"]) : (DateTime?)null;
                            student.FromSchool = reader["สถานศึกษาเดิม"] != DBNull.Value ? reader["สถานศึกษาเดิม"].ToString() : "";
                            
                            int originProvCode = reader["รหัสจังหวัดสถานศึกษาเดิม"] != DBNull.Value ? Convert.ToInt32(reader["รหัสจังหวัดสถานศึกษาเดิม"]) : 0;
                            student.AddrCodeFromSchool = _rcf.GetThAddressByCode(originProvCode);
                            
                            student.ResignDate = reader["วันที่ออก"] != DBNull.Value ? Convert.ToDateTime(reader["วันที่ออก"]) : (DateTime?)null;
                            student.ResignResult = reader["สาเหตุการออก"] != DBNull.Value ? reader["สาเหตุการออก"].ToString() : "";

                            int disCode = reader["รหัสความพิการ"] != DBNull.Value ? Convert.ToInt32(reader["รหัสความพิการ"]) : 0;
                            student.DisabilityType = _rcf.GetDisabilityByCode(disCode);
                            student.DisabledNumber = reader["เลขทะเบียนคนพิการ"] != DBNull.Value ? reader["เลขทะเบียนคนพิการ"].ToString() : "";

                            int statusVal = reader["รหัสสถานะภาพนักเรียน"] != DBNull.Value ? Convert.ToInt32(reader["รหัสสถานะภาพนักเรียน"]) : 0;
                            student.StudentStatus = _rcf.GetStdStatusByCode(statusVal);

                            int relCode = reader["รหัสศาสนา"] != DBNull.Value ? Convert.ToInt32(reader["รหัสศาสนา"]) : 0;
                            student.Religion = ReligionExtensions.FromPsmCode(relCode);

                            student.Address = reader["ที่อยู่ปัจจุบันนักเรียน"] != DBNull.Value ? reader["ที่อยู่ปัจจุบันนักเรียน"].ToString() : "";
                            
                            int districtCode = reader["รหัสตำบล"] != DBNull.Value ? Convert.ToInt32(reader["รหัสตำบล"]) : 0;
                            student.AddressCode = _rcf.GetThAddressByCode(districtCode);

                            student.ZipCode = reader["รหัสไปรษณีย์ที่อยู่ปัจจุบันนักเรียน"] != DBNull.Value ? reader["รหัสไปรษณีย์ที่อยู่ปัจจุบันนักเรียน"].ToString() : "";
                            student.PhoneNumber = reader["โทรที่อยู่ปัจจุบันนักเรียน"] != DBNull.Value ? reader["โทรที่อยู่ปัจจุบันนักเรียน"].ToString() : "";

                            student.EquipmentSupport = true;
                            student.BookSupport = true;
                            student.UniformSupport = true;
                            student.ActivitySupport = true;

                            student.FatherName = reader["ชื่อบิดา"] != DBNull.Value ? reader["ชื่อบิดา"].ToString() : "";
                            student.FatherSurname = reader["สกุลบิดา"] != DBNull.Value ? reader["สกุลบิดา"].ToString() : "";
                            student.FatherPhoneNum = reader["โทรที่บ้านบิดา"] != DBNull.Value ? reader["โทรที่บ้านบิดา"].ToString() : "";

                            student.MotherName = reader["ชื่อมารดา"] != DBNull.Value ? reader["ชื่อมารดา"].ToString() : "";
                            student.MotherSurname = reader["สกุลมารดา"] != DBNull.Value ? reader["สกุลมารดา"].ToString() : "";
                            student.MotherPhoneNum = reader["โทรที่บ้านมารดา"] != DBNull.Value ? reader["โทรที่บ้านมารดา"].ToString() : "";

                            student.GurdianName = reader["ชื่อผู้ปกครอง"] != DBNull.Value ? reader["ชื่อผู้ปกครอง"].ToString() : "";
                            student.GurdianSurname = reader["สกุลผู้ปกครอง"] != DBNull.Value ? reader["สกุลผู้ปกครอง"].ToString() : "";
                            student.GurdianPhoneNum = reader["โทรที่อยู่ปัจจุบันผู้ปกครอง"] != DBNull.Value ? reader["โทรที่อยู่ปัจจุบันผู้ปกครอง"].ToString() : "";

                            student.Classroom = Convert.ToInt32(reader["ห้อง"]);
                            student.Grade = _rcf.GetGradeByCode(reader["รหัสชั้นปี"].ToString());
                            student.Flag = Student.StudentFlag.OK;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in StudentPSM_RefDBManager.ReadStudentDetail: " + ex.Message);
            }
            return student;
        }
    }
}
