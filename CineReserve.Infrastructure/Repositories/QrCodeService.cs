

using CineReserve.Application.Interfaces.TicketsGeneration;
using QRCoder;

namespace CineReserve.Infrastructure.Repositories
{
    public class QrCodeService : IQrCodeService
    {
        public byte[] Generate(string content)
        {
            if (string.IsNullOrWhiteSpace(content)) throw new ArgumentException("Conteúdo inválido.");

            using var qrGenerator = new QRCodeGenerator();

            using var qrData = qrGenerator.CreateQrCode(content, QRCodeGenerator.ECCLevel.Q);

            var qrCode = new PngByteQRCode(qrData);

            return qrCode.GetGraphic(20);
        }
    }
}
