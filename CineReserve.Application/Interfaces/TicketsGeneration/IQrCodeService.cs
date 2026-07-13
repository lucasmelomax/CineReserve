

namespace CineReserve.Application.Interfaces.TicketsGeneration
{
    public interface IQrCodeService
    {
        byte[] Generate(string content);
    }
}
