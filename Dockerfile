# Imagen base para compilar
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiar csproj y restaurar dependencias
COPY *.csproj .
RUN dotnet restore

# Copiar el resto del código
COPY . .

# Compilar en modo Release
RUN dotnet publish -c Release -o /app

# Imagen final
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .

# Puerto que expone Kestrel
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

# Ejecutar la API
ENTRYPOINT ["dotnet", "apimitiendavirtual.dll"]
