

using CineReserve.Application.Interfaces;
using CineReserve.Application.Interfaces.TicketsGeneration;
using CineReserve.Domain.Models.Enum;
using CineReserve.Domain.Repositories;

namespace CineReserve.Application.Services
{
    public class TicketGenerationService : ITicketGenerationService
    {  
        private readonly IOrderRepository _orderRepository;
        private readonly ISeatRepository _seatRepository;
        private readonly IQrCodeService _qrCodeService;
        private readonly IPdfService _pdfService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileStorageService _fileStorageService;

        public TicketGenerationService(IOrderRepository orderRepository, ISeatRepository seatRepository, IQrCodeService qrCodeService, IPdfService pdfService, IUnitOfWork unitOfWork, IFileStorageService fileStorageService)
        {
            _orderRepository = orderRepository;
            _seatRepository = seatRepository;
            _qrCodeService = qrCodeService;
            _pdfService = pdfService;
            _unitOfWork = unitOfWork;
            _fileStorageService = fileStorageService;
        }

        public async Task GenerateAsync(Guid orderId)
        {
            var order = await _orderRepository.GetById(orderId);

            if (order is null) throw new KeyNotFoundException("Pedido não encontrado.");
            if (order.Status != OrderStatus.Paid) throw new InvalidOperationException("O pedido ainda não foi pago.");

            foreach (var ticket in order.Tickets)
            {
                if (ticket.Generated)
                    continue;

                var seat = await _seatRepository.GetById(ticket.SeatId);

                if (seat is null) throw new KeyNotFoundException("Assento não encontrado.");

                var seatName = $"{seat.Row}{seat.Number}";

                var qrCode = _qrCodeService.Generate($"ticket:{ticket.Id}");

                var pdf = _pdfService.GenerateTicketPdf(ticket, qrCode, seatName);

                var pdfPath = await _fileStorageService.SavePdfAsync(pdf, ticket.Id.ToString());

                ticket.MarkAsGenerated(pdfPath);

                await _unitOfWork.SaveChangesAsync();
            }
        }
    }
}
