using Common.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace EventFlow.Services.PosterLayouts
{
    public class ProfessionalLayoutStrategy : IPosterLayoutStrategy
    {
        public byte[] GeneratePoster(Event eventItem)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(15));

                    page.Header().Background(Colors.Brown.Darken2).Padding(20).Column(column =>
                    {
                        column.Item().Text(eventItem.Title).FontSize(20).Bold().FontColor(Colors.White);
                    });

                    page.Content().PaddingVertical(20).ScaleToFit().Column(column =>
                    {
                        column.Spacing(20);

                        column.Item().Text(eventItem.Description);
                        column.Item().Text($"Date: {eventItem.Date:dd/MM/yyyy}");
                        column.Item().Text($"Venue: {eventItem.Venue}");
                        column.Item().Text($"Organiser: {eventItem.Organiser}");
                        column.Item().Text($"Category: {eventItem.Category}");
                        column.Item().Text($"Ticket Price: {eventItem.TicketPrice:F2}");
                    });
                    page.Footer().AlignCenter().Text("Professional Layout").FontColor(Colors.Cyan.Darken1);
                });
            });
            return document.GeneratePdf();
        }
    }
}
