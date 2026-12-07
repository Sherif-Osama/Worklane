# Build from the solution root so the API can resolve all Clean Architecture project references.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS restore
WORKDIR /src

COPY ["Worklane.Api/Worklane.Api.csproj", "Worklane.Api/"]
COPY ["Worklane.Application/Worklane.Application.csproj", "Worklane.Application/"]
COPY ["Worklane.Domain/Worklane.Domain.csproj", "Worklane.Domain/"]
COPY ["Worklane.Infrastructure/Worklane.Infrastructure.csproj", "Worklane.Infrastructure/"]

RUN dotnet restore "Worklane.Api/Worklane.Api.csproj"

FROM restore AS publish
COPY . .
WORKDIR /src/Worklane.Api
RUN dotnet publish "Worklane.Api.csproj" \
    --configuration Release \
    --output /app/publish \
    --no-restore \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_ENVIRONMENT=Production \
    ASPNETCORE_URLS=http://0.0.0.0:8080 \
    DOTNET_EnableDiagnostics=0

EXPOSE 8080

RUN apt-get update && apt-get install -y --no-install-recommends curl && rm -rf /var/lib/apt/lists/*

COPY --from=publish --chown=$APP_UID:$APP_UID /app/publish .

USER $APP_UID

ENTRYPOINT ["dotnet", "Worklane.Api.dll"]
