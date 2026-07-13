using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CineReserve.Domain.Models;

namespace CineReserve.Application.DTOs
{
    public class SeatDTO
    {
        public Guid Id { get; set; }
        public Guid SessionId { get; set; }

        public string Row { get; set; } = string.Empty;
        public int Number { get; set; }

        public bool IsReserved { get; set; }
    }
}
