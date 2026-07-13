
using System.Text;
using CineReserve.API.Middlewares;
using CineReserve.Application.Interfaces;
using CineReserve.Application.Interfaces.Messaging;
using CineReserve.Application.Services;
using CineReserve.Infrastructure;
using CineReserve.Infrastructure.Messaging;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

namespace CineReserve.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "CriptoBank API", Version = "v1" });

                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = @"JWT Authorization header usando o esquema Bearer. 
                              Entre com 'Bearer' [espaço] e então seu token no campo abaixo.
                              Exemplo: 'Bearer 12345abcdef'",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer"
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        },
                        Scheme = "oauth2",
                        Name = "Bearer",
                        In = ParameterLocation.Header
                    },
                    new List<string>()
                }
            });
            });

            builder.Services.AddHttpContextAccessor();

            builder.Services.AddHttpClient<IMovieProvider, MovieProvider>(client =>
            {
                client.BaseAddress = new Uri("https://api.themoviedb.org/3/");
            });

            builder.Services.AddInfrastructure(builder.Configuration);
            builder.Services.AddSingleton<RabbitMqConnection>();

            builder.Services.AddSingleton<IRabbitMqProducer, RabbitMqProducer>();

            var myhandlers = AppDomain.CurrentDomain.Load("CineReserve.Application");
            builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(myhandlers));

            builder.Services.AddAuthentication("Bearer")
                .AddJwtBearer("Bearer", options =>
                {
                    var key = Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!);

                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = builder.Configuration["Jwt:Issuer"],
                        ValidAudience = builder.Configuration["Jwt:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(key)
                    };
                });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseMiddleware<ErrorHandlingMiddleware>();
            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
