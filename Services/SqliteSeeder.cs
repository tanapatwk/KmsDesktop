using System;
using System.Data;

namespace KmsDesktop.Services
{
    public static class SqliteSeeder
    {
        public static void Seed(IDbConnection conn)
        {
            using (var cmd = conn.CreateCommand())
            {
                // 1. Create tables if not exists
                cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS [ชั้นปี] (
                        [รหัสชั้นปี] TEXT PRIMARY KEY,
                        [ชั้นปี] TEXT,
                        [ชั้นปีเต็ม] TEXT,
                        [รหัสระดับการศึกษา] TEXT
                    );";
                cmd.ExecuteNonQuery();

                cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS [ห้อง] (
                        [ปีการศึกษา] INTEGER,
                        [รหัสชั้นปี] TEXT,
                        [ห้อง] INTEGER,
                        [รหัสครูประจำชั้น] TEXT,
                        PRIMARY KEY ([ปีการศึกษา], [รหัสชั้นปี], [ห้อง])
                    );";
                cmd.ExecuteNonQuery();

                cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS [บุคลากร] (
                        [รหัสประจำตัว] TEXT PRIMARY KEY,
                        [คำนำหน้า] TEXT,
                        [ชื่อ] TEXT,
                        [สกุล] TEXT
                    );";
                cmd.ExecuteNonQuery();

                cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS [นักศึกษา] (
                        [รหัสประจำตัว] INTEGER PRIMARY KEY,
                        [รหัสประจำตัวประชาชน] TEXT,
                        [คำนำหน้าชื่อ] TEXT,
                        [ชื่อ] TEXT,
                        [สกุล] TEXT,
                        [รหัสความพิการ] INTEGER,
                        [วัน เดือน ปีเกิด] TEXT,
                        [วันที่รับเข้าเรียน] TEXT,
                        [สถานศึกษาเดิม] TEXT,
                        [รหัสจังหวัดสถานศึกษาเดิม] INTEGER,
                        [วันที่ออก] TEXT,
                        [สาเหตุการออก] TEXT,
                        [รหัสสถานะภาพนักเรียน] INTEGER,
                        [เลขทะเบียนคนพิการ] TEXT,
                        [รหัสเพศ] INTEGER,
                        [รหัสคำนำหน้าชื่อ] INTEGER,
                        [รหัสศาสนา] INTEGER,
                        [ที่อยู่ปัจจุบันนักเรียน] TEXT,
                        [รหัสตำบล] INTEGER,
                        [รหัสคำนำหน้าชื่อบิดา] INTEGER,
                        [ชื่อบิดา] TEXT,
                        [สกุลบิดา] TEXT,
                        [รหัสคำนำหน้าชื่อมารดา] INTEGER,
                        [ชื่อมารดา] TEXT,
                        [สกุลมารดา] TEXT,
                        [รหัสคำนำหน้าชื่อผู้ปกครอง] INTEGER,
                        [ชื่อผู้ปกครอง] TEXT,
                        [สกุลผู้ปกครอง] TEXT,
                        [โทรที่อยู่ปัจจุบันนักเรียน] TEXT,
                        [โทรที่บ้านบิดา] TEXT,
                        [โทรที่บ้านมารดา] TEXT,
                        [โทรที่อยู่ปัจจุบันผู้ปกครอง] TEXT,
                        [รหัสไปรษณีย์ที่อยู่ปัจจุบันนักเรียน] TEXT
                    );";
                cmd.ExecuteNonQuery();

                cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS [รายชื่อนักเรียน] (
                        [ปีการศึกษา] INTEGER,
                        [รหัสประจำตัว] INTEGER,
                        [รหัสชั้นปี] TEXT,
                        [ห้อง] INTEGER,
                        PRIMARY KEY ([ปีการศึกษา], [รหัสประจำตัว])
                    );";
                cmd.ExecuteNonQuery();

                cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS [ref_prefix] (
                        [prefixCode] INTEGER PRIMARY KEY,
                        [prefixShort] TEXT,
                        [prefixText] TEXT
                    );";
                cmd.ExecuteNonQuery();

                cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS [ref_studentstatus] (
                        [status_code] INTEGER PRIMARY KEY,
                        [status] TEXT
                    );";
                cmd.ExecuteNonQuery();

                cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS [ref_disability] (
                        [disCode] INTEGER PRIMARY KEY,
                        [disText] TEXT
                    );";
                cmd.ExecuteNonQuery();

                // 2. Check if already seeded, if so, return
                cmd.CommandText = "SELECT COUNT(*) FROM [ชั้นปี];";
                long count = Convert.ToInt64(cmd.ExecuteScalar());
                if (count > 0) return;

                // 3. Seed ref_prefix
                cmd.CommandText = "INSERT INTO [ref_prefix] VALUES (1, 'ด.ช.', 'เด็กชาย');"; cmd.ExecuteNonQuery();
                cmd.CommandText = "INSERT INTO [ref_prefix] VALUES (2, 'ด.ญ.', 'เด็กหญิง');"; cmd.ExecuteNonQuery();
                cmd.CommandText = "INSERT INTO [ref_prefix] VALUES (3, 'นาย', 'นาย');"; cmd.ExecuteNonQuery();
                cmd.CommandText = "INSERT INTO [ref_prefix] VALUES (4, 'นางสาว', 'นางสาว');"; cmd.ExecuteNonQuery();

                // 4. Seed ref_studentstatus
                cmd.CommandText = "INSERT INTO [ref_studentstatus] VALUES (10, 'ปกติ');"; cmd.ExecuteNonQuery();
                cmd.CommandText = "INSERT INTO [ref_studentstatus] VALUES (40, 'จำหน่าย/ลาออก');"; cmd.ExecuteNonQuery();

                // 5. Seed ref_disability
                cmd.CommandText = "INSERT INTO [ref_disability] VALUES (0, 'ปกติ');"; cmd.ExecuteNonQuery();
                cmd.CommandText = "INSERT INTO [ref_disability] VALUES (1, 'การเห็น');"; cmd.ExecuteNonQuery();
                cmd.CommandText = "INSERT INTO [ref_disability] VALUES (2, 'การได้ยิน');"; cmd.ExecuteNonQuery();

                // 6. Seed ชั้นปี (รหัสระดับการศึกษา < '05' is expected by GradeDBFactory)
                cmd.CommandText = "INSERT INTO [ชั้นปี] VALUES ('01', 'อ.1', 'อนุบาล 1', '01');"; cmd.ExecuteNonQuery();
                cmd.CommandText = "INSERT INTO [ชั้นปี] VALUES ('02', 'อ.2', 'อนุบาล 2', '01');"; cmd.ExecuteNonQuery();
                cmd.CommandText = "INSERT INTO [ชั้นปี] VALUES ('03', 'อ.3', 'อนุบาล 3', '01');"; cmd.ExecuteNonQuery();
                cmd.CommandText = "INSERT INTO [ชั้นปี] VALUES ('11', 'ป.1', 'ประถมศึกษาปีที่ 1', '02');"; cmd.ExecuteNonQuery();
                cmd.CommandText = "INSERT INTO [ชั้นปี] VALUES ('12', 'ป.2', 'ประถมศึกษาปีที่ 2', '02');"; cmd.ExecuteNonQuery();
                cmd.CommandText = "INSERT INTO [ชั้นปี] VALUES ('13', 'ป.3', 'ประถมศึกษาปีที่ 3', '02');"; cmd.ExecuteNonQuery();
                cmd.CommandText = "INSERT INTO [ชั้นปี] VALUES ('14', 'ป.4', 'ประถมศึกษาปีที่ 4', '02');"; cmd.ExecuteNonQuery();
                cmd.CommandText = "INSERT INTO [ชั้นปี] VALUES ('15', 'ป.5', 'ประถมศึกษาปีที่ 5', '02');"; cmd.ExecuteNonQuery();
                cmd.CommandText = "INSERT INTO [ชั้นปี] VALUES ('16', 'ป.6', 'ประถมศึกษาปีที่ 6', '02');"; cmd.ExecuteNonQuery();

                // 7. Seed บุคลากร
                cmd.CommandText = "INSERT INTO [บุคลากร] VALUES ('T001', 'นาง', 'สมศรี', 'ดีใจ');"; cmd.ExecuteNonQuery();
                cmd.CommandText = "INSERT INTO [บุคลากร] VALUES ('T002', 'นาง', 'สมหมาย', 'มุ่งมั่น');"; cmd.ExecuteNonQuery();
                cmd.CommandText = "INSERT INTO [บุคลากร] VALUES ('T003', 'นาย', 'ประเสริฐ', 'เลิศดี');"; cmd.ExecuteNonQuery();
                cmd.CommandText = "INSERT INTO [บุคลากร] VALUES ('T004', 'นางสาว', 'สมจิตร', 'รักเรียน');"; cmd.ExecuteNonQuery();
                cmd.CommandText = "INSERT INTO [บุคลากร] VALUES ('T005', 'นาย', 'อำพล', 'พลศึกษา');"; cmd.ExecuteNonQuery();

                // 8. Seed ห้อง for years 2558, 2564, 2565
                int[] years = { 2558, 2564, 2565 };
                foreach (int y in years)
                {
                    cmd.CommandText = $"INSERT INTO [ห้อง] VALUES ({y}, '01', 1, 'T001');"; cmd.ExecuteNonQuery();
                    cmd.CommandText = $"INSERT INTO [ห้อง] VALUES ({y}, '01', 2, 'T002');"; cmd.ExecuteNonQuery();
                    cmd.CommandText = $"INSERT INTO [ห้อง] VALUES ({y}, '11', 1, 'T003');"; cmd.ExecuteNonQuery();
                    cmd.CommandText = $"INSERT INTO [ห้อง] VALUES ({y}, '11', 2, 'T004');"; cmd.ExecuteNonQuery();
                    cmd.CommandText = $"INSERT INTO [ห้อง] VALUES ({y}, '16', 1, 'T005');"; cmd.ExecuteNonQuery();
                }

                // 9. Seed นักศึกษา & รายชื่อนักเรียน
                string[] firstNames = { "สมชาย", "มานะ", "วิชัย", "ปิติ", "สุรพล", "ชาติชาย", "อภิชาติ", "เกียรติ", "อนันต์", "วีระ",
                                        "สมศรี", "รักเรียน", "ดวงใจ", "นงลักษณ์", "พัชรา", "วรรณิกา", "สุจิตรา", "อรทัย", "ศิริพร", "อุมา" };
                string[] lastNames = { "รักดี", "มุ่งมั่น", "เลิศล้ำ", "ใจงาม", "สร้างสรรค์", "ยอดเยี่ยม", "ขยันเรียน", "เพียรพยายาม", "สุวรรณ", "ดีเลิศ",
                                       "รักษาธรรม", "ใจบุญ", "รักสงบ", "งามงอน", "สมบัติ", "เจริญจิต", "ตั้งมั่น", "สุขสำราญ", "พิพัฒน์", "บุญเรือง" };

                int stdId = 10001;
                for (int i = 0; i < 30; i++)
                {
                    string fName = firstNames[i % firstNames.Length];
                    string lName = lastNames[i % lastNames.Length];
                    int sexCode = (i % 2 == 0) ? 1 : 2; // Male / Female
                    string prefixStr = (sexCode == 1) ? "เด็กชาย" : "เด็กหญิง";
                    int prefixCode = sexCode;

                    // Distribute across grades: '01', '11', '16'
                    string gradeCode = "01";
                    int roomNum = 1;
                    if (i >= 10 && i < 20)
                    {
                        gradeCode = "11";
                        roomNum = (i % 2 == 0) ? 1 : 2;
                    }
                    else if (i >= 20)
                    {
                        gradeCode = "16";
                        roomNum = 1;
                    }
                    else
                    {
                        roomNum = (i % 2 == 0) ? 1 : 2;
                    }

                    // Insert student
                    cmd.CommandText = $@"
                        INSERT INTO [นักศึกษา] (
                            [รหัสประจำตัว], [รหัสประจำตัวประชาชน], [คำนำหน้าชื่อ], [ชื่อ], [สกุล],
                            [รหัสความพิการ], [วัน เดือน ปีเกิด], [วันที่รับเข้าเรียน], [สถานศึกษาเดิม],
                            [รหัสจังหวัดสถานศึกษาเดิม], [รหัสสถานะภาพนักเรียน], [รหัสเพศ], [รหัสคำนำหน้าชื่อ], [รหัสศาสนา],
                            [ที่อยู่ปัจจุบันนักเรียน], [รหัสตำบล], [รหัสไปรษณีย์ที่อยู่ปัจจุบันนักเรียน]
                        ) VALUES (
                            {stdId}, '110010012345{i}', '{prefixStr}', '{fName}', '{lName}',
                            0, '2010-05-12 00:00:00', '2016-05-16 00:00:00', 'โรงเรียนเดิมอนุบาล',
                            10, 10, {sexCode}, {prefixCode}, 1,
                            '123/45 ถนนราชดำเนิน', 100101, '10300'
                        );";
                    cmd.ExecuteNonQuery();

                    // Enroll student in all years to ensure they show up in any test year
                    foreach (int y in years)
                    {
                        cmd.CommandText = $"INSERT INTO [รายชื่อนักเรียน] VALUES ({y}, {stdId}, '{gradeCode}', {roomNum});";
                        cmd.ExecuteNonQuery();
                    }

                    stdId++;
                }
            }
        }
    }
}
