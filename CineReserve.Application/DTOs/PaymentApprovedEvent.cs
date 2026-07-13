using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineReserve.Application.DTOs
{
    public record PaymentApprovedEvent(Guid OrderId);
}
