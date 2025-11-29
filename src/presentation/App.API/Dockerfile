# Dockerfile for App.API
# Multi-stage build for .NET 9.0 application

# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy solution and project files
COPY ["CleanArchitechture.sln", "./"]
COPY ["src/presentation/App.API/App.API.csproj", "src/presentation/App.API/"]
COPY ["src/core/App.Application/App.Application.csproj", "src/core/App.Application/"]
COPY ["src/core/App.Domain/App.Domain.csproj", "src/core/App.Domain/"]
COPY ["src/infrastructure/App.Persistence/App.Persistence.csproj", "src/infrastructure/App.Persistence/"]
COPY ["src/infrastructure/App.Cache/App.Cache.csproj", "src/infrastructure/App.Cache/"]
COPY ["src/infrastructure/App.Bus/App.Bus.csproj", "src/infrastructure/App.Bus/"]
COPY ["src/infrastructure/App.JWT/App.JWT.csproj", "src/infrastructure/App.JWT/"]

# Restore dependencies
RUN dotnet restore "src/presentation/App.API/App.API.csproj"

# Copy all source code
COPY . .

# Build the application
WORKDIR "/src/src/presentation/App.API"
RUN dotnet build "App.API.csproj" -c Release -o /app/build

# Stage 2: Publish
FROM build AS publish
RUN dotnet publish "App.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 3: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

# Create a non-root user
RUN adduser --disabled-password --gecos '' appuser && chown -R appuser /app
USER appuser

# Copy published files from publish stage
COPY --from=publish /app/publish .

# Expose port
EXPOSE 8080

# Set environment variables
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
  CMD curl --fail http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "App.API.dll"]
