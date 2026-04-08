# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# Base runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Build image
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Notice: the paths now reference one folder up (..)
COPY ../Portfolio.WebUI/Portfolio.WebUI.csproj Portfolio.WebUI/
COPY ../Portfolio.Application/Portfolio.Application.csproj Portfolio.Application/
COPY ../Portfolio.Core/Portfolio.Core.csproj Portfolio.Core/
COPY ../Portfolio.Infrastructure/Portfolio.Infrastructure.csproj Portfolio.Infrastructure/

RUN dotnet restore "./Portfolio.WebUI/Portfolio.WebUI.csproj"

# COPY the entire solution directory instead of single folder
COPY .. .

WORKDIR "/src/Portfolio.WebUI"
RUN dotnet build "./Portfolio.WebUI.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Portfolio.WebUI.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Portfolio.WebUI.dll"]
