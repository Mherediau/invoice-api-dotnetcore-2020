# Stage 1: Build
FROM mcr.microsoft.com/dotnet/core/sdk:3.1 AS build
WORKDIR /src

# Copy solution and project files
COPY ["InvoiceAPI.Web/InvoiceAPI.Web.csproj", "InvoiceAPI.Web/"]
COPY ["InvoiceAPI.Application/InvoiceAPI.Application.csproj", "InvoiceAPI.Application/"]
COPY ["InvoiceAPI.Domain/InvoiceAPI.Domain.csproj", "InvoiceAPI.Domain/"]
COPY ["InvoiceAPI.Infrastructure/InvoiceAPI.Infrastructure.csproj", "InvoiceAPI.Infrastructure/"]

# Restore dependencies
RUN dotnet restore "InvoiceAPI.Web/InvoiceAPI.Web.csproj"

# Copy all source code
COPY . .

# Build the application
WORKDIR "/src/InvoiceAPI.Web"
RUN dotnet build "InvoiceAPI.Web.csproj" -c Release -o /app/build

# Stage 2: Publish
FROM build AS publish
RUN dotnet publish "InvoiceAPI.Web.csproj" -c Release -o /app/publish

# Stage 3: Runtime
FROM mcr.microsoft.com/dotnet/core/aspnet:3.1 AS final
WORKDIR /app

# Install necessary runtime dependencies
RUN apt-get update && apt-get install -y \
    libgdiplus \
    libc6-dev \
    && rm -rf /var/lib/apt/lists/*

# Copy published application
COPY --from=publish /app/publish .

# Create logs directory
RUN mkdir -p /app/Logs && chmod 777 /app/Logs

# Expose ports
EXPOSE 80
EXPOSE 443

# Set environment variables
ENV ASPNETCORE_URLS=http://+:80
ENV ASPNETCORE_ENVIRONMENT=Production

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
    CMD curl --fail http://localhost:80/health || exit 1

# Run the application
ENTRYPOINT ["dotnet", "InvoiceAPI.Web.dll"]
