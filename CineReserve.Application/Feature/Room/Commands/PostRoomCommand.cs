
using CineReserve.Application.DTOs;
using MediatR;

namespace CineReserve.Application.Feature.Room.Commands
{
    public record PostRoomCommand(RoomDTO roomDTO) : IRequest<RoomDTO>
    {
    }
}
