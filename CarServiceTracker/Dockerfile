FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["CarServiceTracker/CarServiceTracker/CarServiceTracker.csproj", "CarServiceTracker/"]
RUN dotnet restore "./CarServiceTracker/CarServiceTracker.csproj"
COPY . .
WORKDIR "/src/CarServiceTracker"
RUN dotnet build "./CarServiceTracker/CarServiceTracker.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./CarServiceTracker/CarServiceTracker.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CarServiceTracker.dll"]
