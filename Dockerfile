# Etapa 1: Compilacion
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copiamos todo el contenido del repositorio al contenedor
COPY . .

# Compilamos apuntando a la ruta exacta de tu proyecto segun las capturas
RUN dotnet publish "HolaMundoWeb/HolaMundoWeb/HolaMundoWeb.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Etapa 2: Imagen final
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080
ENTRYPOINT ["dotnet", "HolaMundoWeb.dll"]