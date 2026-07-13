FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src

COPY ["CineReserve.API/CineReserve.API.csproj", "CineReserve.API/"]
COPY ["CineReserve.Application/CineReserve.Application.csproj", "CineReserve.Application/"]
COPY ["CineReserve.Domain/CineReserve.Domain.csproj", "CineReserve.Domain/"]
COPY ["CineReserve.Infrastructure/CineReserve.Infrastructure.csproj", "CineReserve.Infrastructure/"]

RUN dotnet restore "CineReserve.API/CineReserve.API.csproj"

COPY . .

WORKDIR "/src/CineReserve.API"

RUN dotnet publish "CineReserve.API.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0

WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "CineReserve.API.dll"]