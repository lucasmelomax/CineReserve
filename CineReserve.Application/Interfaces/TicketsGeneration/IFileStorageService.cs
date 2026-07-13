

namespace CineReserve.Application.Interfaces.TicketsGeneration
{
    public interface IFileStorageService
    {
        Task<string> SavePdfAsync(byte[] fileBytes, string fileName);
    }
}
