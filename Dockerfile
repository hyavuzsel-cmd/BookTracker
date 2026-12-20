FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY ["src/BookTracker.Domain/BookTracker.Domain.csproj", "src/BookTracker.Domain/"]
COPY ["src/BookTracker.Application/BookTracker.Application.csproj", "src/BookTracker.Application/"]
COPY ["src/BookTracker.Infrastructure/BookTracker.Infrastructure.csproj", "src/BookTracker.Infrastructure/"]
COPY ["src/BookTracker.API/BookTracker.API.csproj", "src/BookTracker.API/"]

RUN dotnet restore "src/BookTracker.API/BookTracker.API.csproj"

COPY src/ src/
RUN dotnet publish "src/BookTracker.API/BookTracker.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app

RUN mkdir -p /app/data && chown -R $APP_UID:$APP_UID /app/data
USER $APP_UID

COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "BookTracker.API.dll"]
