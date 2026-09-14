FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src

# Copy slnx or sln and project files
COPY SistemaContable.slnx .
COPY SistemaContable.Api/SistemaContable.Api.csproj SistemaContable.Api/
COPY SistemaContable.Domain/SistemaContable.Domain.csproj SistemaContable.Domain/
COPY SistemaContable.Tests/SistemaContable.Tests.csproj SistemaContable.Tests/

# Restore dependencies
RUN dotnet restore

# Copy all source code
COPY . .

# Build and publish
WORKDIR /src/SistemaContable.Api
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

# Final image
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:5123
EXPOSE 5123

ENTRYPOINT ["dotnet", "SistemaContable.Api.dll"]
