FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

COPY . .

ENTRYPOINT ["dotnet", "inventory_service.dll"]
