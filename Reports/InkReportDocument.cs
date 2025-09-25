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
    public class InkReportDocument : IDocument
    {
        private readonly List<InkReportRowViewModel> _model;
        private readonly Dictionary<string, List<CurrentInkStockViewModel>> _currentStock;
        private readonly byte[]? _headerImage;
        private readonly List<DateTime> _monthHeaders;
        private readonly string _periode;

        public InkReportDocument(List<InkReportRowViewModel> model, Dictionary<string, List<CurrentInkStockViewModel>> currentStock, byte[]? headerImage, DateTime startDate, DateTime endDate)
        {
            _model = model;
            _currentStock = currentStock;
            _headerImage = headerImage;
            _monthHeaders = GetMonthRange(startDate, endDate);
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
            });
        }

        void ComposeContent(IContainer container)
        {
            container.Column(column =>
            {
                column.Item().Element(ComposeMainTable);
                if (_currentStock.Any())
                {
                    column.Item().PaddingTop(20).Element(ComposeStockTables);
                }
            });
        }

        void ComposeMainTable(IContainer container)
        {
            container.Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(3); 
                    foreach (var _ in _monthHeaders)
                    {
                        columns.RelativeColumn(1);
                    }
                });

                table.Header(header =>
                {
                    header.Cell().Border(1).BorderColor(Colors.Black).Background(Colors.Black).Padding(5)
                        .DefaultTextStyle(x => x.FontColor(Colors.White)).AlignCenter().AlignMiddle().Text("Spesifikasi Tinta / Toner");
                    foreach (var month in _monthHeaders)
                    {
                        header.Cell().Border(1).BorderColor(Colors.Black).Background(Colors.Black).Padding(5)
                            .DefaultTextStyle(x => x.FontColor(Colors.White)).AlignCenter().AlignMiddle().Text(month.ToString("MMMM yyyy", new CultureInfo("id-ID")));
                    }
                });

                foreach (var item in _model)
                {
                    table.Cell().Border(1).BorderColor(Colors.Black).Padding(4).AlignLeft().AlignMiddle().Text(item.Name);
                    foreach (var month in _monthHeaders)
                    {
                        var cell = table.Cell().Border(1).BorderColor(Colors.Black).Padding(4).AlignCenter().AlignMiddle();
                        if (item.MonthlyData.TryGetValue(month, out var data))
                        {
                            cell.Text($"{data.Stock} - ({data.Usage})");
                        }
                        else { cell.Text("0"); }
                    }
                }
            });
        }

        void ComposeStockTables(IContainer container)
        {
            container.Row(row =>
            {
                row.Spacing(10);

                foreach (var stockGroup in _currentStock)
                {
                    row.RelativeItem().Table(table => 
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(1);
                        });

                        table.Header(header =>
                        {
                            header.Cell().ColumnSpan(2).Border(1).BorderColor(Colors.Black).Background(Colors.Grey.Lighten2)
                                .Padding(5).AlignCenter().Text(stockGroup.Key).Bold();
                        });

                        foreach (var item in stockGroup.Value)
                        {
                            table.Cell().Border(1).BorderColor(Colors.Black).Padding(4).AlignLeft().Text(item.Name);
                            table.Cell().Border(1).BorderColor(Colors.Black).Padding(4).AlignCenter().Text(item.CurrentStock.ToString());
                        }
                    });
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