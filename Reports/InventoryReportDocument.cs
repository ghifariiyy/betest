
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using WarehouseAPI.ViewModels;

namespace WarehouseAPI.Reports
{
    public class InventoryReportDocument : IDocument
    {
        private readonly List<InventoryReportRowViewModel> _model;
        private readonly byte[] _headerImage;
        private readonly List<DateTime> _monthHeaders;

        public InventoryReportDocument(List<InventoryReportRowViewModel> model, byte[] headerImage, DateTime startDate, DateTime endDate)
        {
            _model = model;
            _headerImage = headerImage;
            _monthHeaders = GetMonthRange(startDate, endDate);
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            container
                .Page(page =>
                {
                    page.DefaultTextStyle(x => x.FontFamily("Arial"));
                    
                    page.Margin(30);
                    page.Header().Element(ComposeHeader);
                    page.Content().Element(ComposeContent);
                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Halaman ");
                        x.CurrentPageNumber();
                    });
                });
        }

        void ComposeHeader(IContainer container)
        {
            container.Column(column =>
            {
                column.Item().Image(_headerImage).FitWidth();
                column.Item().PaddingBottom(8);
            });
        }

        void ComposeContent(IContainer container)
        {
            container.Column(column =>
            {
                column.Item().Element(ComposeTable);

                if (!_model.Any())
                {
                    column.Item().PaddingTop(20).AlignCenter().Text("Tidak ada data untuk ditampilkan pada periode yang dipilih.");
                }
            });
        }

        void ComposeTable(IContainer container)
        {
            container.Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.ConstantColumn(30);
                    columns.RelativeColumn(3);
                    columns.RelativeColumn(2.5f);
                    
                    foreach (var _ in _monthHeaders)
                    {
                        columns.RelativeColumn(1);
                    }
                    
                    columns.RelativeColumn(1.5f);
                    columns.ConstantColumn(100);
                });

                table.Header(header =>
                {
                    header.Cell().Border(1).BorderColor(Colors.Black).Background(Colors.Black).Padding(5).DefaultTextStyle(x => x.FontColor(Colors.White)).AlignCenter().AlignMiddle().Text("No.");
                    header.Cell().Border(1).BorderColor(Colors.Black).Background(Colors.Black).Padding(5).DefaultTextStyle(x => x.FontColor(Colors.White)).AlignCenter().AlignMiddle().Text("Nama Perangkat");
                    header.Cell().Border(1).BorderColor(Colors.Black).Background(Colors.Black).Padding(5).DefaultTextStyle(x => x.FontColor(Colors.White)).AlignCenter().AlignMiddle().Text("Keterangan");

                    foreach (var month in _monthHeaders)
                    {
                        header.Cell().Border(1).BorderColor(Colors.Black).Background(Colors.Black).Padding(5).DefaultTextStyle(x => x.FontColor(Colors.White)).AlignCenter().AlignMiddle().Text(month.ToString("MMM yyyy", new CultureInfo("id-ID")));
                    }

                    header.Cell().Border(1).BorderColor(Colors.Black).Background(Colors.Black).Padding(5).DefaultTextStyle(x => x.FontColor(Colors.White)).AlignCenter().AlignMiddle().Text("Status");
                    header.Cell().Border(1).BorderColor(Colors.Black).Background(Colors.Black).Padding(5).DefaultTextStyle(x => x.FontColor(Colors.White)).AlignCenter().AlignMiddle().Text("Dokumentasi");
                });
                
                int index = 1;
                foreach (var item in _model)
                {
                    table.Cell().Border(1).BorderColor(Colors.Black).Padding(4).AlignCenter().AlignMiddle().Text((index++).ToString());
                    
                    table.Cell().Border(1).BorderColor(Colors.Black).Padding(4).AlignMiddle().AlignLeft().Text(item.Name ?? "N/A");
                    table.Cell().Border(1).BorderColor(Colors.Black).Padding(4).AlignMiddle().AlignLeft().Text(item.Ownership ?? "N/A");

                    foreach (var month in _monthHeaders)
                    {
                        var cell = table.Cell().Border(1).BorderColor(Colors.Black).Padding(4).AlignCenter().AlignMiddle();
                        if (item.MonthlyCounts.TryGetValue(month, out var count))
                        {
                            cell.Text(count.ToString());
                        }
                        else
                        {
                            cell.Text(""); 
                        }
                    }

                    table.Cell().Border(1).BorderColor(Colors.Black).Padding(4).AlignMiddle().AlignLeft().Text(item.Location ?? "N/A");
                    
                    var docCell = table.Cell().Border(1).BorderColor(Colors.Black).Padding(4).AlignCenter().AlignMiddle();
                    if (item.DocumentationImage != null && item.DocumentationImage.Length > 0)
                    {
                        docCell.Height(60).Width(90).Image(item.DocumentationImage).FitArea();
                    }
                    else
                    {
                        docCell.Text("No Image");
                    }
                }
            });
        }

        private List<DateTime> GetMonthRange(DateTime startDate, DateTime endDate)
        {
            var months = new List<DateTime>();
            var currentDate = new DateTime(startDate.Year, startDate.Month, 1);
            while (currentDate <= endDate)
            {
                months.Add(currentDate);
                currentDate = currentDate.AddMonths(1);
            }
            return months;
        }
    }
}