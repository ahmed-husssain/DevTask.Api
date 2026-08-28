# Stage 1: Build & Publish
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore dependencies
COPY ["TaskManagment.Api.csproj", "./"]
RUN dotnet restore "TaskManagment.Api.csproj"

# Copy full source and build release binaries
COPY . .
RUN dotnet publish "TaskManagment.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Minimal Runtime Environment
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Render exposes traffic via port 8080 by default
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "TaskManagment.Api.dll"]
