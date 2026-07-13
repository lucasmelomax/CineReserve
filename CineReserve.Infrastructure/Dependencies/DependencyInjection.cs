using CineReserve.Application.Interfaces;
using CineReserve.Application.Interfaces.TicketsGeneration;
using CineReserve.Application.Interfaces.Token;
using CineReserve.Application.Services;
using CineReserve.Domain.Repositories;
using CineReserve.Infrastructure.Persistence;
using CineReserve.Infrastructure.Repositories;
using CineReserve.Infrastructure.Repositories.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CineReserve.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default");

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserTokenRepositories, UserTokenRepositories>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<ITokenService, TokenService>();

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ICinemaRepository, CinemaRepository>();
        services.AddScoped<ICinemaService, CinemaService>();
        services.AddScoped<ISessionService, SessionService>();
        services.AddScoped<ISessionRepository, SessionRepository>();
        services.AddScoped<IRoomService, RoomService>();
        services.AddScoped<IRoomRepository, RoomRepository>();
        services.AddScoped<ISeatRepository, SeatRepository>();
        services.AddScoped<ISeatService, SeatService>();
        services.AddScoped<IMovieService, MovieService>();
        services.AddScoped<IMovieRepository, MovieRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IPdfService, PdfService>();
        services.AddScoped<IQrCodeService, QrCodeService>();
        services.AddScoped<ITicketGenerationService, TicketGenerationService>();
        services.AddScoped<IFileStorageService, FileStorageService>();
        return services;
    }

    public static IServiceCollection AddWorkerInfrastructure(
    this IServiceCollection services,
    IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default");

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<ISeatRepository, SeatRepository>();

        services.AddScoped<IQrCodeService, QrCodeService>();
        services.AddScoped<IPdfService, PdfService>();
        services.AddScoped<IFileStorageService, FileStorageService>();

        services.AddScoped<ITicketGenerationService, TicketGenerationService>();

        return services;
    }
}