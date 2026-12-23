# syntax=docker/dockerfile:1
# Visual Studio uses this stage in Fast mode.
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base
WORKDIR /app
EXPOSE 8080
USER app
RUN mkdir -p /home/app/.aspnet/DataProtection-Keys

FROM node:24-bookworm-slim AS frontend
WORKDIR /web
COPY Web/package.json Web/package-lock.json ./
RUN --mount=type=cache,target=/root/.npm npm ci --no-audit --no-fund
COPY Web/ ./
RUN npm run build:prod

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY Data/Data.csproj Data/
COPY Services/Services.csproj Services/
COPY Web/Web.csproj Web/
RUN dotnet restore Web/Web.csproj
COPY Data/ Data/
COPY Services/ Services/
COPY Web/ Web/
COPY --from=frontend /web/wwwroot/dist/ Web/wwwroot/dist/
RUN dotnet publish Web/Web.csproj \
    --configuration "$BUILD_CONFIGURATION" --no-restore --output /app/publish \
    -p:UseAppHost=false -p:DISABLE_NPM_BUILD=True

FROM base AS final
COPY --from=build /app/publish/ ./
ENTRYPOINT ["dotnet", "Web.dll"]
