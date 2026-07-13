
using CineReserve.Application.Interfaces.TicketsGeneration;
using CineReserve.Domain.Models;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace CineReserve.Infrastructure.Repositories
{
    public class PdfService : IPdfService
    {
        public byte[] GenerateTicketPdf(Ticket ticket, byte[] qrCode, string seatName)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);

                    page.Header()
                        .Text("CineReserve")
                        .FontSize(24)
                        .Bold()
                        .AlignCenter();

                    page.Content().Column(column =>
                    {
                        column.Spacing(10);

                        column.Item().Text($"Filme: {ticket.Session.Movie.Title}");

                        column.Item().Text($"Sessão: {ticket.Session.StartTime:dd/MM/yyyy HH:mm}");

                        column.Item().Text($"Sala: {ticket.Session.Room.Name}");

                        column.Item().Text($"Assento: {seatName}");

                        column.Item().Text($"Tipo: {ticket.Type}");

                        column.Item().Text($"Preço: R$ {ticket.Price:F2}");

                        column.Item().Text($"Código: {ticket.Id}");

                        column.Item()
                            .AlignCenter()
                            .Image(qrCode);
                    });

                    page.Footer()
                        .AlignCenter()
                        .Text("Apresente este QR Code na entrada.");
                });
            }).GeneratePdf();
        }
    }
}
