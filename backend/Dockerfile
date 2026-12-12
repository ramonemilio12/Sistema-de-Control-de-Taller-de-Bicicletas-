# -----------------------------------------------------------------------------
# Imagen de la API (ASP.NET Core 8). Construcción en dos etapas:
#   1) "build"  -> compila y publica la aplicación con el SDK.
#   2) "final"  -> ejecuta solo los binarios publicados (imagen ligera).
# El contexto de construcción es la carpeta "backend".
# -----------------------------------------------------------------------------

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# 1. Se copian únicamente los archivos de proyecto para aprovechar la caché de
#    Docker: si el código cambia, "dotnet restore" no se repite.
COPY src/TallerBicicletas.Domain/TallerBicicletas.Domain.csproj src/TallerBicicletas.Domain/
COPY src/TallerBicicletas.Application/TallerBicicletas.Application.csproj src/TallerBicicletas.Application/
COPY src/TallerBicicletas.Infrastructure/TallerBicicletas.Infrastructure.csproj src/TallerBicicletas.Infrastructure/
COPY src/TallerBicicletas.Api/TallerBicicletas.Api.csproj src/TallerBicicletas.Api/
RUN dotnet restore src/TallerBicicletas.Api/TallerBicicletas.Api.csproj

# 2. Se copia el resto del código y se publica en modo Release.
COPY src/ src/
RUN dotnet publish src/TallerBicicletas.Api/TallerBicicletas.Api.csproj \
    -c Release -o /app/publish /p:UseAppHost=false

# ----------------------------- Imagen final ----------------------------------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# .NET 8 escucha en el puerto 8080 dentro del contenedor.
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "TallerBicicletas.Api.dll"]
