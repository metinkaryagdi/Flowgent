FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore "src/services/storage/StorageService.Api/StorageService.Api.csproj"
RUN dotnet publish "src/services/storage/StorageService.Api/StorageService.Api.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*
COPY --from=build /app/publish .
# The uploads volume is mounted here. Docker seeds a new named volume with this
# directory's ownership, so create it as the non-root runtime user; otherwise the
# volume comes up root-owned and every upload fails with "Permission denied".
RUN mkdir -p /app/storage-uploads && chown app:app /app/storage-uploads
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
HEALTHCHECK --interval=30s --timeout=5s --start-period=15s --retries=3 \
    CMD curl -f http://127.0.0.1:8080/health/ready || exit 1
USER app
ENTRYPOINT ["dotnet", "StorageService.Api.dll"]
