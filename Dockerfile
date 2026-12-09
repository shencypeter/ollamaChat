# syntax=docker/dockerfile:1
# Pin tested digests in the school's release process. No secrets as ARG/ENV.
ARG NODE_IMAGE=node:22-bookworm-slim
ARG SDK_IMAGE=mcr.microsoft.com/dotnet/sdk:8.0-bookworm-slim
ARG RUNTIME_IMAGE=mcr.microsoft.com/dotnet/aspnet:8.0-bookworm-slim
FROM scratch AS context-audit
COPY . /context/

FROM ${NODE_IMAGE} AS frontend
WORKDIR /src/ClientApp
COPY ClientApp/package.json ClientApp/package-lock.json ./
RUN npm ci --no-audit --no-fund
COPY ClientApp/index.html ClientApp/vite.config.js ./
COPY ClientApp/src/ ./src/
COPY Configuration/CaseAnalysis/ /src/Configuration/CaseAnalysis/
RUN npm run build

FROM ${SDK_IMAGE} AS publish
WORKDIR /src
COPY AiTeachingAssistant.csproj ./
RUN dotnet restore AiTeachingAssistant.csproj
COPY Program.cs appsettings.json ./
COPY Controllers/ ./Controllers/
COPY Services/ ./Services/
COPY Models/ ./Models/
COPY Options/ ./Options/
COPY Views/ ./Views/
COPY Configuration/ ./Configuration/
COPY Database/ ./Database/
COPY wwwroot/ ./wwwroot/
COPY --from=frontend /src/wwwroot/portal/ ./wwwroot/portal/
RUN dotnet publish AiTeachingAssistant.csproj -c Release --no-restore -o /out \
    -p:SkipFrontendBuild=true -p:UseAppHost=false

FROM ${RUNTIME_IMAGE} AS runtime
WORKDIR /app
USER root
RUN apt-get update && apt-get install -y --no-install-recommends curl ca-certificates \
    && rm -rf /var/lib/apt/lists/* \
    && install -d -m 0700 -o 1654 -g 1654 /var/lib/csmu/keys
COPY --from=publish /out/ ./
ENV ASPNETCORE_ENVIRONMENT=Production \
    ASPNETCORE_HTTP_PORTS=8080 \
    DOTNET_EnableDiagnostics=0
USER 1654:1654
EXPOSE 8080
HEALTHCHECK --interval=30s --timeout=5s --start-period=30s --retries=3 \
    CMD curl --fail --silent --show-error --max-time 4 http://127.0.0.1:8080/health/ready || exit 1
ENTRYPOINT ["dotnet", "AiTeachingAssistant.dll"]
