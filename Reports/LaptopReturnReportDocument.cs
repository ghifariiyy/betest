using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Globalization;
using WarehouseAPI.ViewModels;
using System.Linq;

namespace WarehouseAPI.Reports
{
    public class LaptopReturnReportDocument : IDocument
    {
        private readonly List<LaptopReturnReportViewModel> _model;
        private readonly byte[]? _headerImage;
        private readonly string _periode;

        public LaptopReturnReportDocument(List<LaptopReturnReportViewModel> model, byte[]? headerImage, DateTime startDate, DateTime endDate)
        {
            _model = model;
            _headerImage = headerImage;
            _periode = $"Periode: {startDate:MMMM yyyy} - {endDate:MMMM yyyy}";
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(10));
                page.Margin(30);
                page.Header().Element(ComposeHeader);
                page.Content().Element(ComposeContent);
                page.Footer().AlignCenter().Text(x => { x.Span("Halaman "); x.CurrentPageNumber(); });
            });
        }

        void ComposeHeader(IContainer container)
        {
            container.Column(column =>
            {
                if (_headerImage != null && _headerImage.Length > 0)
                    column.Item().Image(_headerImage).FitWidth();
                
                column.Item().PaddingBottom(5);
                column.Item().AlignCenter().Text("Laporan Pengembalian Laptop").Bold().FontSize(14);
                column.Item().AlignCenter().Text(_periode).FontSize(10);
                column.Item().PaddingBottom(10);
            });
        }

        void ComposeContent(IContainer container)
        {
            container.Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(3); columns.RelativeColumn(2); columns.RelativeColumn(2);
                    columns.RelativeColumn(2); columns.RelativeColumn(1.5f); columns.RelativeColumn(3);
                });

                table.Header(header =>
                {
                    header.Cell().Border(1).BorderColor(Colors.Black).Background(Colors.Black).Padding(5).DefaultTextStyle(x => x.FontColor(Colors.White)).AlignCenter().AlignMiddle().Text("Nama Laptop");
                    header.Cell().Border(1).BorderColor(Colors.Black).Background(Colors.Black).Padding(5).DefaultTextStyle(x => x.FontColor(Colors.White)).AlignCenter().AlignMiddle().Text("Serial Number");
                    header.Cell().Border(1).BorderColor(Colors.Black).Background(Colors.Black).Padding(5).DefaultTextStyle(x => x.FontColor(Colors.White)).AlignCenter().AlignMiddle().Text("Dikembalikan Oleh");
                    header.Cell().Border(1).BorderColor(Colors.Black).Background(Colors.Black).Padding(5).DefaultTextStyle(x => x.FontColor(Colors.White)).AlignCenter().AlignMiddle().Text("Tanggal Kembali");
                    header.Cell().Border(1).BorderColor(Colors.Black).Background(Colors.Black).Padding(5).DefaultTextStyle(x => x.FontColor(Colors.White)).AlignCenter().AlignMiddle().Text("Kondisi Akhir");
                    header.Cell().Border(1).BorderColor(Colors.Black).Background(Colors.Black).Padding(5).DefaultTextStyle(x => x.FontColor(Colors.White)).AlignCenter().AlignMiddle().Text("Catatan");
                });

                foreach (var item in _model)
                {
                    table.Cell().Border(1).BorderColor(Colors.Black).Padding(4).AlignCenter().AlignMiddle().Text(item.LaptopName);
                    table.Cell().Border(1).BorderColor(Colors.Black).Padding(4).AlignCenter().AlignMiddle().Text(item.SerialNumber);
                    table.Cell().Border(1).BorderColor(Colors.Black).Padding(4).AlignCenter().AlignMiddle().Text(item.ReturnedBy);
                    table.Cell().Border(1).BorderColor(Colors.Black).Padding(4).AlignCenter().AlignMiddle().Text(item.ReturnDate.ToString("dd-MM-yyyy"));
                    table.Cell().Border(1).BorderColor(Colors.Black).Padding(4).AlignCenter().AlignMiddle().Text(item.FinalCondition);
                    table.Cell().Border(1).BorderColor(Colors.Black).Padding(4).AlignCenter().AlignMiddle().Text(item.Notes);
                }

                if (!_model.Any())
                {
                    table.Cell().ColumnSpan(6).Padding(10).AlignCenter().Text("Tidak ada data pengembalian pada periode yang dipilih.");
                }
            });
        }
    }
}