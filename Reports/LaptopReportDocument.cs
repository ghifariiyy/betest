using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SixLabors.ImageSharp;
using System;
using System.Collections.Generic;
using WarehouseAPI.ViewModels;

namespace WarehouseAPI.Reports
{
    public class LaptopReportDocument : IDocument
    {
        private readonly List<LaptopReportViewModel> _model;
        private readonly byte[]? _headerImage;

        public LaptopReportDocument(List<LaptopReportViewModel> model, byte[]? headerImage)
        {
            _model = model;
            _headerImage = headerImage;
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        private bool IsValidImage(byte[]? bytes)
        {
            if (bytes == null || bytes.Length == 0)
                return false;

            try
            {
                SixLabors.ImageSharp.Image.Load(bytes);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private string CapitalizeFirstLetter(string input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;
            
            input = input.ToLower();
            return char.ToUpper(input[0]) + input.Substring(1);
        }

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(8));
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
                if (IsValidImage(_headerImage))
                    column.Item().Image(_headerImage!).FitWidth();

                column.Item().PaddingBottom(5);
            });
        }

        void ComposeContent(IContainer container)
        {
            container.Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.ConstantColumn(25);
                    columns.RelativeColumn(2.5f);
                    columns.RelativeColumn(1.5f);
                    columns.RelativeColumn(1.5f);
                    columns.RelativeColumn(1.5f);
                    columns.RelativeColumn(1.7f);
                    columns.RelativeColumn(1.7f);
                    columns.RelativeColumn(1.5f);
                    columns.RelativeColumn(1.5f);
                    columns.ConstantColumn(100);
                    columns.RelativeColumn(2.5f);
                });
                
                table.Header(header =>
                {
                    header.Cell().Border(1).BorderColor(Colors.Black).Background(Colors.Black).Padding(4).DefaultTextStyle(x => x.FontColor(Colors.White)).AlignCenter().AlignMiddle().Text("No");
                    header.Cell().Border(1).BorderColor(Colors.Black).Background(Colors.Black).Padding(4).DefaultTextStyle(x => x.FontColor(Colors.White)).AlignCenter().AlignMiddle().Text("Nama Perangkat");
                    header.Cell().Border(1).BorderColor(Colors.Black).Background(Colors.Black).Padding(4).DefaultTextStyle(x => x.FontColor(Colors.White)).AlignCenter().AlignMiddle().Text("Brand");
                    header.Cell().Border(1).BorderColor(Colors.Black).Background(Colors.Black).Padding(4).DefaultTextStyle(x => x.FontColor(Colors.White)).AlignCenter().AlignMiddle().Text("Type");
                    header.Cell().Border(1).BorderColor(Colors.Black).Background(Colors.Black).Padding(4).DefaultTextStyle(x => x.FontColor(Colors.White)).AlignCenter().AlignMiddle().Text("Serial Number");
                    header.Cell().Border(1).BorderColor(Colors.Black).Background(Colors.Black).Padding(4).DefaultTextStyle(x => x.FontColor(Colors.White)).AlignCenter().AlignMiddle().Text("Ownership");
                    header.Cell().Border(1).BorderColor(Colors.Black).Background(Colors.Black).Padding(4).DefaultTextStyle(x => x.FontColor(Colors.White)).AlignCenter().AlignMiddle().Text("Status");
                    header.Cell().Border(1).BorderColor(Colors.Black).Background(Colors.Black).Padding(4).DefaultTextStyle(x => x.FontColor(Colors.White)).AlignCenter().AlignMiddle().Text("Condition");
                    header.Cell().Border(1).BorderColor(Colors.Black).Background(Colors.Black).Padding(4).DefaultTextStyle(x => x.FontColor(Colors.White)).AlignCenter().AlignMiddle().Text("Vendor");
                    header.Cell().Border(1).BorderColor(Colors.Black).Background(Colors.Black).Padding(4).DefaultTextStyle(x => x.FontColor(Colors.White)).AlignCenter().AlignMiddle().Text("Foto");
                    header.Cell().Border(1).BorderColor(Colors.Black).Background(Colors.Black).Padding(4).DefaultTextStyle(x => x.FontColor(Colors.White)).AlignCenter().AlignMiddle().Text("Notes");
                });

                foreach (var item in _model)
                {
                    table.Cell().Border(1).BorderColor(Colors.Black).Padding(4).AlignCenter().AlignMiddle().Text(item.No.ToString());
                    table.Cell().Border(1).BorderColor(Colors.Black).Padding(4).AlignLeft().AlignMiddle().Text(item.Name);
                    table.Cell().Border(1).BorderColor(Colors.Black).Padding(4).AlignLeft().AlignMiddle().Text(item.Brand);
                    table.Cell().Border(1).BorderColor(Colors.Black).Padding(4).AlignLeft().AlignMiddle().Text(item.Type);
                    table.Cell().Border(1).BorderColor(Colors.Black).Padding(4).AlignLeft().AlignMiddle().Text(item.SerialNumber);
                    table.Cell().Border(1).BorderColor(Colors.Black).Padding(4).AlignCenter().AlignMiddle().Text(CapitalizeFirstLetter(item.Ownership));
                    table.Cell().Border(1).BorderColor(Colors.Black).Padding(4).AlignCenter().AlignMiddle().Text(CapitalizeFirstLetter(item.Status));
                    table.Cell().Border(1).BorderColor(Colors.Black).Padding(4).AlignCenter().AlignMiddle().Text(CapitalizeFirstLetter(item.Condition));
                    table.Cell().Border(1).BorderColor(Colors.Black).Padding(4).AlignLeft().AlignMiddle().Text(item.Vendor);
                    
                    var photoCell = table.Cell().Border(1).BorderColor(Colors.Black).Padding(2).AlignCenter().AlignMiddle();

                    if (IsValidImage(item.Photo))
                    {
                        photoCell.Height(70).Image(item.Photo!).FitArea();
                    }
                    else if (item.Photo != null && item.Photo.Length > 0)
                    {
                        photoCell.Text("Invalid Image").FontColor(Colors.Red.Medium);
                    }
                    else
                    {
                        photoCell.Text("No Image");
                    }
                    
                    table.Cell().Border(1).BorderColor(Colors.Black).Padding(4).AlignLeft().AlignMiddle().Text(item.Notes);
                }
            });
        }
    }
}