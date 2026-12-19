# syntax=docker/dockerfile:1
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish chapters/12-diagnostics-deploy/examples/DiagnosticsDemo/DiagnosticsDemo.csproj -c Release -o /out --nologo

FROM mcr.microsoft.com/dotnet/aspnet:11.0-resolute-chiseled AS final
WORKDIR /app
COPY --from=build /out .
ENV DOTNET_RUNNING_IN_CONTAINER=true
ENV DOTNET_EnableDiagnostics=0
USER $APP_UID
EXPOSE 8080
# Orchestrators should probe /health/live and /health/ready.
# Chiseled images have no shell and no curl, so the probe stays on those HTTP paths.
ENTRYPOINT ["dotnet", "DiagnosticsDemo.dll"]
