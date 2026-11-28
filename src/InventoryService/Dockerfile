
# Stage 1: Build the application
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src

# Copy the project file and restore dependencies
COPY InventoryService.csproj .
RUN dotnet restore

# Copy remaining application files
COPY . .

# Publish the application
RUN dotnet publish -c Release -o /app/publish --no-restore


# Stage 2: Runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

# Application listens on port 8080
ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

ENTRYPOINT ["dotnet", "InventoryService.dll"]
