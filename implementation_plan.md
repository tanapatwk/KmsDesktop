# แผนการย้ายระบบ (Migration Plan) Java Swing -> .NET Desktop (Avalonia UI)

เราจะทำการย้ายระบบ **Klubpet Management System (KMS)** จากภาษา Java 8 + Swing ไปเป็น **.NET Desktop Application (C#)** โดยรักษาหน้าตาหน้าจอ (UI), เมนู, รายงาน และตรรกะการทำงาน (Logic) ทั้งหมดให้เหมือนเดิมทุกประการ

---

## 1. การตัดสินใจด้านเทคโนโลยี (Technology Stack)

* **UI Framework:** **Avalonia UI** (.NET Desktop Framework)
  * *เหตุผล:* ช่วยให้เราสามารถออกแบบหน้าต่างและเมนูต่าง ๆ เลียนแบบ Java Swing เดิมได้ครบถ้วน (เช่น เมนูบาร์, ตารางข้อมูลพร้อมสีแจ้งเตือน) และรองรับการพัฒนา/แก้ไขโปรแกรมบน macOS (ผ่าน Rider) แต่คอมไพล์ไปรันใช้งานจริงบน Windows ได้อย่างสมบูรณ์
* **การเชื่อมต่อฐานข้อมูล (Database Connectivity):**
  * **Access 2003:** ใช้ `System.Data.OleDb` เชื่อมต่อไปยังไฟล์ `.mdb` และ `.mdw` เดิม
  * **MariaDB:** ใช้ `MySqlConnector` เชื่อมต่อไปยัง MariaDB
* **ระบบออกรายงาน (Reporting System):**
  * แทนที่ JasperReports ด้วย **QuestPDF** (ไลบรารี C# สำหรับสร้างรายงาน PDF คุณภาพสูง) เพื่อเขียนโค้ดวาดรูปแบบตารางและสรุปผลให้หน้าตาออกมาเหมือนใบเสร็จและรายงานเดิมแบบ 100%

---

## 2. โครงสร้างและการเปรียบเทียบส่วนประกอบ (Component Mapping)

| ส่วนประกอบเดิม (Java Swing) | ส่วนประกอบใหม่ (.NET / Avalonia) | คำอธิบายการทำงาน |
| :--- | :--- | :--- |
| `com.klubpet.ui.MainFrame` | `Kms.Desktop.Views.MainView` | หน้าจอหลัก แสดงตารางสรุปจำนวนนักเรียนแยกรายห้อง |
| `StudentLimitedWarning` | Row/Cell Styling (Avalonia DataGrid) | เปลี่ยนสีแถวในตารางเป็น แดง/เหลือง/ส้ม ตามเพดานนักเรียนที่กำหนดใน CSV |
| `com.klubpet.database.DatabaseConnectionFactory` | `DatabaseConnectionFactory` | จัดการการเปิด Connection ไปยัง Access 2003 และ MariaDB |
| `com.klubpet.psm.tools.*` | `Kms.Desktop.Services.PsmSyncService` | คลาสย้ายข้อมูลนักเรียน/ห้องเรียนจาก Access เข้า MariaDB ตามช่วงเวลา (Timer) |
| `Reports/*.jrxml` (JasperReports) | `Kms.Desktop.Reports.*` (QuestPDF Document) | คลาสสร้างเอกสารรายงานต่าง ๆ เช่น ใบเสร็จประจำวัน, รายงานยอดค้างชำระ |

---

## 3. รายละเอียดการแปลงหน้าจอหลัก (MainFrame UI)

* **ตารางหน้าแรก (Classroom DataGrid):**
  * จะแสดงคอลัมน์เหมือนเดิม: ห้องเรียน, ครูประจำชั้น, ชาย, หญิง, รวม
  * ทำการดึงข้อมูลและอัปเดตอัตโนมัติ (Auto-refresh) ทุก ๆ N วินาทีตามที่กำหนดในไฟล์ `setting.xml`
  * เมื่อดับเบิ้ลคลิกแถวในตาราง จะเปิดหน้าต่างแสดงรายละเอียดนักเรียนของห้องนั้นขึ้นมา (`ClassroomInfoDialog`)
* **เมนูบาร์ (Menu Bar):**
  * **แฟ้ม (File):** ค้นหาและลบนักเรียน, เตรียมข้อมูลปีการศึกษาใหม่, เปลี่ยนรหัสประจำตัว, นำเข้า/ส่งออกข้อมูล
  * **รายงาน (Reports):** สรุปจำนวนนักเรียนทั้งหมด, รายชื่อนักเรียนไม่ลงทะเบียน, สรุปยอดค้างชำระ, รายงานรับชำระประจำวัน, รายชื่อรถโรงเรียน

---

## 4. แผนการทดสอบและการติดตั้ง (Verification & Deployment Plan)

### ความต้องการของระบบฝั่งผู้ใช้งาน (Deployment Target)
* **OS:** Windows 10 หรือ Windows 11 (32-bit หรือ 64-bit)
* **Runtime:** .NET Runtime 10.0 (จะถูกคอมไพล์รวมไปกับตัวโปรแกรมแบบ Self-contained ทำให้ผู้ใช้ไม่ต้องติดตั้ง .NET เพิ่มเติม)
* **Database Driver:** ติดตั้ง Microsoft Access Database Engine ในเครื่องที่รันโปรแกรม

### ขั้นตอนการตรวจสอบความถูกต้อง (Verification)
1. **การจำลองรันบน Windows:** ทดสอบเปิดเชื่อมต่อไฟล์ Access 2557 (`BM57.mdb`) ดึงตารางนักเรียนออกมาแสดงผลบน Avalonia DataGrid
2. **การทำงานของระบบหลังบ้าน (Data Sync):** ตรวจสอบว่าฟังก์ชันนำเข้า/ส่งออกข้อมูล และการย้ายข้อมูลระหว่าง Access กับ MariaDB ทำงานได้ถูกต้อง
3. **ตรวจสอบรูปแบบรายงาน:** รันการออกรายงาน PDF (เช่น Receipt Daily) และเปรียบเทียบกับเอกสาร PDF เดิมที่พิมพ์จาก JasperReports ว่าจัดหน้าและตัวอักษรตรงกัน
