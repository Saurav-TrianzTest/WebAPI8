# syntax=docker/dockerfile:1

# Build stage: SDK of the project's .NET version (net8.0). The task's runtime base
# image is mcr.microsoft.com/dotnet/runtime:6.0, which lacks the ASP.NET Core
# shared framework, so the app is published self-contained for the image's platform.
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src

# Restore first, with only the project file copied in (the Fleet module has no project references).
COPY src/Modules/Fleet/Contoso.Logistics.Fleet.Api.csproj src/Modules/Fleet/Contoso.Logistics.Fleet.Api.csproj
RUN dotnet restore src/Modules/Fleet/Contoso.Logistics.Fleet.Api.csproj

# Copy the source and publish in one step (restores and builds the project itself; never --no-build).
COPY src/Modules/Fleet/ src/Modules/Fleet/
RUN dotnet publish src/Modules/Fleet/Contoso.Logistics.Fleet.Api.csproj -c Release -r linux-x64 --self-contained true -o /app/publish

# Runtime stage: the job's base image, self-contained published executable, non-root user.
FROM mcr.microsoft.com/dotnet/runtime:6.0

WORKDIR /app

ENV ASPNETCORE_ENVIRONMENT=Production \
    ASPNETCORE_URLS=http://+:8080 \
    TZ=UTC \
    LANG=C.UTF-8 \
    DOTNET_RUNNING_IN_CONTAINER=true \
    DOTNET_CLI_TELEMETRY_OPTOUT=1

RUN groupadd -r app \
    && useradd -r -g app -d /app -s /usr/sbin/nologin app \
    && mkdir -p /app/logs \
    && chown -R app:app /app/logs

COPY --from=build --chown=app:app /app/publish /app/publish

USER app

EXPOSE 8080

# The ASP.NET Core host handles SIGTERM for a graceful shutdown.
ENTRYPOINT ["/app/publish/Contoso.Logistics.Fleet.Api"]
