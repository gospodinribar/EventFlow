using Common.Interfaces;
using Common.Models;
using EventFlow.Services.PosterLayouts;
using System.Reflection;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace EventFlow.Services.DocumentGeneration
{
    public class ProgrammeGenerator : IDocumentGenerator
    {
        private IEventRepository _repo;

        public ProgrammeGenerator(IEventRepository repo)
        {
            _repo = repo;
        }
        public byte[] Generate(Event eventItem, IPosterLayoutStrategy? layoutStrategy = null)
        {
            var sessions = _repo.GetSessions(eventItem.Id).OrderBy(s => s.StartTime).ToList();

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(15));

                    page.Header().Background(Colors.Black).Padding(20).Column(column =>
                    {
                        column.Item().Text($"{eventItem.Title} Programme").FontSize(20).Bold().FontColor(Colors.White);
                    });

                    page.Content().PaddingVertical(20).ScaleToFit().Column(column =>
                    {
                        column.Spacing(20);

                        column.Item().Text(eventItem.Description);
                        column.Item().Text($"Date: {eventItem.Date:dd/MM/yyyy}");
                        column.Item().Text($"Venue: {eventItem.Venue}");
                        column.Item().Text($"Organiser: {eventItem.Organiser}");
                        column.Item().Text($"Ticket Price: {eventItem.TicketPrice:F2}");

                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(column =>
                            {
                                column.RelativeColumn();
                                column.RelativeColumn(2);
                                column.RelativeColumn();
                                column.RelativeColumn();
                            });
                            table.Header(header =>
                            {
                                header.Cell().Background(Colors.Black).Padding(5).Text("Time").Bold().FontColor(Colors.White);
                                header.Cell().Background(Colors.Black).Padding(5).Text("Session").Bold().FontColor(Colors.White);
                                header.Cell().Background(Colors.Black).Padding(5).Text("Speaker").Bold().FontColor(Colors.White);
                                header.Cell().Background(Colors.Black).Padding(5).Text("Room").Bold().FontColor(Colors.White);
                            });
                            
                            foreach(var session in sessions)
                            {
                                table.Cell().BorderBottom(1).Padding(5).Text($"{session.StartTime:HH:mm} - {session.EndTime:HH:mm}");
                                table.Cell().BorderBottom(1).Padding(5).Text(session.Title);
                                table.Cell().BorderBottom(1).Padding(5).Text(session.Speaker);
                                table.Cell().BorderBottom(1).Padding(5).Text(session.Room);
                            }

                        });

                        if(sessions.Count == 0)
                        {
                            column.Item().Text("No sessions found");
                        }

                    });
                    page.Footer().AlignCenter().Text($"{eventItem.Title} Programme").FontColor(Colors.Grey.Darken1);
                });
            });
            return document.GeneratePdf();
        }
    }
}
