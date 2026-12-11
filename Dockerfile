# Etapa 1: Compilacion
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copiamos el archivo del proyecto y restauramos las dependencias
# (Ahora con la ruta completa desde la raiz del repositorio)
COPY ["practica-final/HolaMundoWeb/HolaMundoWeb.csproj", "practica-final/HolaMundoWeb/"]
RUN dotnet restore "practica-final/HolaMundoWeb/HolaMundoWeb.csproj"

# Copiamos todo el codigo y compilamos en modo Release
COPY . .
WORKDIR "/src/practica-final/HolaMundoWeb"
RUN dotnet publish "HolaMundoWeb.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Etapa 2: Imagen final (solo lo necesario para correr)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# .NET 10 usa el puerto 8080 por defecto en Docker
EXPOSE 8080

# Comando para iniciar la app
ENTRYPOINT ["dotnet", "HolaMundoWeb.dll"]