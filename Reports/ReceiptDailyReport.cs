using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using KmsDesktop.Models;

namespace KmsDesktop.Reports
{
    public class ReceiptDailyReportRow
    {
        public int StdId { get; set; }
        public string StdName { get; set; }
        public string ClassRoom { get; set; }
        public string ReceiptNo { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal SchoolFee { get; set; }
        public decimal LunchFee { get; set; }
        public decimal StationeryFee { get; set; }
        public decimal EngFee { get; set; }
        public decimal CompFee { get; set; }
    }

    public class ReceiptDailyReport : IDocument
    {
        private readonly List<ReceiptDailyReportRow> _rows;
        private readonly DateTime _reportDate;
        private readonly int _eduYear;
        private readonly Setting _setting;

        public ReceiptDailyReport(List<ReceiptDailyReportRow> rows, DateTime reportDate, int eduYear, Setting setting)
        {
            // Configure QuestPDF Community license mode to prevent runtime exceptions
            QuestPDF.Settings.License = LicenseType.Community;

            _rows = rows;
            _reportDate = reportDate;
            _eduYear = eduYear;
            _setting = setting;
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(1, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontFamily("Tahoma").FontSize(10));

                page.Header().Element(ComposeHeader);
                page.Content().Element(ComposeContent);
                page.Footer().Element(ComposeFooter);
            });
        }

        private void ComposeHeader(IContainer container)
        {
            container.Column(column =>
            {
                column.Item().Text("รายงานรับชำระประจำวัน")
                    .FontSize(18).Bold().FontFamily("Tahoma").AlignCenter();
                
                column.Item().Text($"ปีการศึกษา: {_eduYear} | วันที่: {_reportDate:dd/MM/yyyy}")
                    .FontSize(12).FontFamily("Tahoma").AlignCenter();
            });
        }

        private void ComposeContent(IContainer container)
        {
            container.PaddingTop(10).Column(column =>
            {
                column.Item().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(80); // เลขที่ใบเสร็จ
                        columns.ConstantColumn(70); // รหัสประจำตัว
                        columns.RelativeColumn(2);  // ชื่อ - สกุล
                        columns.ConstantColumn(70); // ชั้น/ห้อง
                        columns.RelativeColumn(1);  // ค่าเล่าเรียน
                        columns.RelativeColumn(1);  // ค่าอาหาร
                        columns.RelativeColumn(1);  // ค่าเครื่องเขียน
                        columns.RelativeColumn(1);  // ค่าคอมพิวเตอร์
                        columns.RelativeColumn(1.2f); // ยอดรวม
                    });

                    // Headers
                    table.Header(header =>
                    {
                        header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(5).Text("เลขที่ใบเสร็จ").Bold();
                        header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(5).Text("รหัสประจำตัว").Bold();
                        header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(5).Text("ชื่อ - สกุล").Bold();
                        header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(5).Text("ชั้น/ห้อง").Bold();
                        header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(5).Text("ค่าเล่าเรียน").Bold();
                        header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(5).Text("ค่าอาหาร").Bold();
                        header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(5).Text("เครื่องเขียน").Bold();
                        header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(5).Text("คอมพิวเตอร์").Bold();
                        header.Cell().Border(1).Background(Colors.Grey.Lighten3).Padding(5).Text("ยอดรวม").Bold();
                    });

                    // Rows
                    decimal totalSchool = 0, totalLunch = 0, totalStat = 0, totalComp = 0, totalAll = 0;
                    foreach (var row in _rows)
                    {
                        table.Cell().Border(1).Padding(3).Text(row.ReceiptNo);
                        table.Cell().Border(1).Padding(3).Text(row.StdId.ToString());
                        table.Cell().Border(1).Padding(3).Text(row.StdName);
                        table.Cell().Border(1).Padding(3).Text(row.ClassRoom);
                        table.Cell().Border(1).Padding(3).Text(row.SchoolFee.ToString("N0"));
                        table.Cell().Border(1).Padding(3).Text(row.LunchFee.ToString("N0"));
                        table.Cell().Border(1).Padding(3).Text(row.StationeryFee.ToString("N0"));
                        table.Cell().Border(1).Padding(3).Text(row.CompFee.ToString("N0"));
                        table.Cell().Border(1).Padding(3).Text(row.TotalAmount.ToString("N0")).Bold();

                        totalSchool += row.SchoolFee;
                        totalLunch += row.LunchFee;
                        totalStat += row.StationeryFee;
                        totalComp += row.CompFee;
                        totalAll += row.TotalAmount;
                    }

                    // Total Row
                    table.Cell().ColumnSpan(4).Border(1).Padding(5).Text("ยอดรวมทั้งหมด").Bold().AlignCenter();
                    table.Cell().Border(1).Padding(5).Text(totalSchool.ToString("N0")).Bold();
                    table.Cell().Border(1).Padding(5).Text(totalLunch.ToString("N0")).Bold();
                    table.Cell().Border(1).Padding(5).Text(totalStat.ToString("N0")).Bold();
                    table.Cell().Border(1).Padding(5).Text(totalComp.ToString("N0")).Bold();
                    table.Cell().Border(1).Padding(5).Text(totalAll.ToString("N0")).Bold();
                });
            });
        }

        private void ComposeFooter(IContainer container)
        {
            container.PaddingTop(15).Column(column =>
            {
                column.Item().Row(row =>
                {
                    row.RelativeItem().Column(c =>
                    {
                        c.Item().Text($"ผู้จัดการ: {(_setting != null ? _setting.Manager : "")}").AlignCenter();
                    });
                    row.RelativeItem().Column(c =>
                    {
                        c.Item().Text($"บัญชี: {(_setting != null ? _setting.Account : "")}").AlignCenter();
                    });
                    row.RelativeItem().Column(c =>
                    {
                        c.Item().Text($"ตรวจสอบ: {(_setting != null ? _setting.Audit : "")}").AlignCenter();
                    });
                });
                
                column.Item().AlignRight().Text(x =>
                {
                    x.Span("หน้า ");
                    x.CurrentPageNumber();
                    x.Span(" / ");
                    x.TotalPages();
                });
            });
        }
    }
}
