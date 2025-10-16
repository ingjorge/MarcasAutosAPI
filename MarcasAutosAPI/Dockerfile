# Etapa de construcción
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiar archivos de proyecto y restaurar dependencias
COPY ["MarcasAutosAPI/MarcasAutosAPI.csproj", "MarcasAutosAPI/"]
RUN dotnet restore "MarcasAutosAPI/MarcasAutosAPI.csproj"

# Copiar el resto de los archivos y compilar
COPY . .
WORKDIR "/src/MarcasAutosAPI"
RUN dotnet build "MarcasAutosAPI.csproj" -c Release -o /app/build

# Etapa de publicación
FROM build AS publish
RUN dotnet publish "MarcasAutosAPI.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Etapa final
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 80
EXPOSE 443

COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MarcasAutosAPI.dll"]