# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/runtime:10.0 AS base
USER $APP_UID
WORKDIR /app


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/EcommercePlatform.NotificationService.Consumer/EcommercePlatform.NotificationService.Consumer.csproj", "src/EcommercePlatform.NotificationService.Consumer/"]
COPY ["src/EcommercePlatform.Contracts/EcommercePlatform.Contracts.csproj", "src/EcommercePlatform.Contracts/"]
RUN dotnet restore "./src/EcommercePlatform.NotificationService.Consumer/EcommercePlatform.NotificationService.Consumer.csproj"
COPY . .
WORKDIR "/src/src/EcommercePlatform.NotificationService.Consumer"
RUN dotnet build "./EcommercePlatform.NotificationService.Consumer.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./EcommercePlatform.NotificationService.Consumer.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "EcommercePlatform.NotificationService.Consumer.dll"]
