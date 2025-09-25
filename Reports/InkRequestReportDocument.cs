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
    public class InkRequestReportDocument : IDocument
    {
        private readonly List<InkRequestReportViewModel> _model;
        private readonly byte[]? _headerImage;
        private readonly string _periode;

        public InkRequestReportDocument(List<InkRequestReportViewModel> model, byte[]? headerImage, DateTime startDate, DateTime endDate)
        {
            _model = model;
            _headerImage = headerImage;
            _periode = $"Periode: {startDate:dd MMMM yyyy} - {endDate:dd MMMM yyyy}";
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
            });
        }

        void ComposeContent(IContainer container)
        {
            container.Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(3); 
                    columns.ConstantColumn(60);  
                    columns.RelativeColumn(2); 
                    columns.RelativeColumn(2); 
                    columns.RelativeColumn(2); 
                });
                
                table.Header(header =>
                {
                    header.Cell().Border(1).BorderColor(Colors.Black).Background(Colors.Black).Padding(5).DefaultTextStyle(x => x.FontColor(Colors.White)).AlignCenter().AlignMiddle().Text("Nama Tinta");
                    header.Cell().Border(1).BorderColor(Colors.Black).Background(Colors.Black).Padding(5).DefaultTextStyle(x => x.FontColor(Colors.White)).AlignCenter().AlignMiddle().Text("Quantity");
                    header.Cell().Border(1).BorderColor(Colors.Black).Background(Colors.Black).Padding(5).DefaultTextStyle(x => x.FontColor(Colors.White)).AlignCenter().AlignMiddle().Text("Request By");
                    header.Cell().Border(1).BorderColor(Colors.Black).Background(Colors.Black).Padding(5).DefaultTextStyle(x => x.FontColor(Colors.White)).AlignCenter().AlignMiddle().Text("Request Date");
                    header.Cell().Border(1).BorderColor(Colors.Black).Background(Colors.Black).Padding(5).DefaultTextStyle(x => x.FontColor(Colors.White)).AlignCenter().AlignMiddle().Text("Departemen");
                });

                foreach (var item in _model)
                {
                    table.Cell().Border(1).BorderColor(Colors.Black).Padding(4).AlignCenter().AlignMiddle().Text(item.InkName);
                    table.Cell().Border(1).BorderColor(Colors.Black).Padding(4).AlignCenter().AlignMiddle().Text(item.Quantity.ToString());
                    table.Cell().Border(1).BorderColor(Colors.Black).Padding(4).AlignCenter().AlignMiddle().Text(item.RequestedBy);
                    table.Cell().Border(1).BorderColor(Colors.Black).Padding(4).AlignCenter().AlignMiddle().Text(item.RequestedDate.ToString("dd-MM-yyyy"));
                    table.Cell().Border(1).BorderColor(Colors.Black).Padding(4).AlignCenter().AlignMiddle().Text(item.Department);
                }

                if (!_model.Any())
                {
                    table.Cell().ColumnSpan(5).Padding(10).AlignCenter().Text("Tidak ada data permintaan pada periode yang dipilih.");
                }
            });
        }
    }
}
