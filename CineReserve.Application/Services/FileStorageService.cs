
using CineReserve.Application.Interfaces.TicketsGeneration;
using Microsoft.Extensions.Logging;

namespace CineReserve.Application.Services
{
    public class FileStorageService : IFileStorageService
    {
        private readonly ILogger<FileStorageService> _logger;

        public FileStorageService(ILogger<FileStorageService> logger)
        {
            _logger = logger;
        }

        public async Task<string> SavePdfAsync(byte[] fileBytes, string fileName)
        {
            var folder = Path.Combine(Directory.GetCurrentDirectory(),"Storage","Tickets");

            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

            var filePath = Path.Combine(folder, $"{fileName}.pdf");

            await File.WriteAllBytesAsync(filePath, fileBytes);

            _logger.LogInformation("PDF salvo em: {FilePath}", filePath);

            return filePath;
        }
    }
}
