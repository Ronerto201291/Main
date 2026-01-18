FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy csproj files
COPY ["src/Observability.Platform.Api/Observability.Platform.Api.csproj", "src/Observability.Platform.Api/"]
COPY ["src/Observability.Platform.Domain/Observability.Platform.Domain.csproj", "src/Observability.Platform.Domain/"]
COPY ["src/Observability.Platform.Application/Observability.Platform.Application.csproj", "src/Observability.Platform.Application/"]
COPY ["src/Observability.Platform.Infrastructure/Observability.Platform.Infrastructure.csproj", "src/Observability.Platform.Infrastructure/"]

# Restore dependencies
RUN dotnet restore "src/Observability.Platform.Api/Observability.Platform.Api.csproj"

# Copy source code
COPY . .

# Build
RUN dotnet build "src/Observability.Platform.Api/Observability.Platform.Api.csproj" -c Release -o /app/build

# Publish
FROM build AS publish
RUN dotnet publish "src/Observability.Platform.Api/Observability.Platform.Api.csproj" -c Release -o /app/publish

# Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=publish /app/publish .

# Install Tini for proper signal handling
RUN apt-get update && apt-get install -y tini && rm -rf /var/lib/apt/lists/*

EXPOSE 5000
ENV ASPNETCORE_URLS=http://+:5000
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["/usr/bin/tini", "--"]
CMD ["dotnet", "Observability.Platform.Api.dll"]
