
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using WarehouseAPI.ViewModels;

namespace WarehouseAPI.Reports
{
    public class RecentActivityDocument : IDocument
    {
        private readonly List<ActivityViewModel> _activities;

        public RecentActivityDocument(List<ActivityViewModel> activities)
        {
            _activities = activities;
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Margin(30);
                page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(9)); 

                page.Content().Element(ComposeContent);

                page.Footer()
                    .AlignCenter()
                    .Text(x => 
                    { 
                        x.Span("Page "); 
                        x.CurrentPageNumber(); 
                    });
            });
        }


        void ComposeContent(IContainer container)
        {
            container.Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.ConstantColumn(30);   
                    columns.RelativeColumn(1.5f); 
                    columns.RelativeColumn(2.5f); 
                    columns.RelativeColumn(4.5f); 
                    columns.RelativeColumn(2f);   
                });
                
                table.Header(header =>
                {
                    header.Cell().Border(1).BorderColor(Colors.Black).Background(Colors.Black).Padding(4).DefaultTextStyle(x => x.FontColor(Colors.White)).AlignCenter().AlignMiddle().Text("No");
                    header.Cell().Border(1).BorderColor(Colors.Black).Background(Colors.Black).Padding(4).DefaultTextStyle(x => x.FontColor(Colors.White)).AlignCenter().AlignMiddle().Text("Type");
                    header.Cell().Border(1).BorderColor(Colors.Black).Background(Colors.Black).Padding(4).DefaultTextStyle(x => x.FontColor(Colors.White)).AlignCenter().AlignMiddle().Text("Title");
                    header.Cell().Border(1).BorderColor(Colors.Black).Background(Colors.Black).Padding(4).DefaultTextStyle(x => x.FontColor(Colors.White)).AlignCenter().AlignMiddle().Text("Details");
                    header.Cell().Border(1).BorderColor(Colors.Black).Background(Colors.Black).Padding(4).DefaultTextStyle(x => x.FontColor(Colors.White)).AlignCenter().AlignMiddle().Text("Date");
                });

                int index = 1;
                foreach (var activity in _activities)
                {
                    table.Cell().Border(1).BorderColor(Colors.Black).Padding(4).AlignCenter().AlignMiddle().Text((index++).ToString());
                    table.Cell().Border(1).BorderColor(Colors.Black).Padding(4).AlignLeft().AlignMiddle().Text(activity.Type);
                    table.Cell().Border(1).BorderColor(Colors.Black).Padding(4).AlignLeft().AlignMiddle().Text(activity.Title);
                    table.Cell().Border(1).BorderColor(Colors.Black).Padding(4).AlignLeft().AlignMiddle().Text(activity.Details);
                    
                    string formattedDate = activity.Timestamp.HasValue 
                        ? activity.Timestamp.Value.ToString("dd-MM-yyyy") 
                        : "N/A"; 
                    
                    table.Cell().Border(1).BorderColor(Colors.Black).Padding(4).AlignCenter().AlignMiddle().Text(formattedDate);
                }
            });
        }
    }
}