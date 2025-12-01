# Stage 1: Build + Test
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY . .

# Restore solution (API + Tests)
RUN dotnet restore StudentApi.sln


# Build solution
RUN dotnet build StudentApi.sln -c Release

# Run tests
RUN dotnet test StudentApi.Tests/StudentApi.Tests.csproj --no-build --verbosity normal

# Publish only the API project
RUN dotnet publish StudentApi/StudentApi.csproj -c Release -o /app/publish

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 5000
ENTRYPOINT ["dotnet", "StudentApi.dll", "--urls", "http://0.0.0.0:5000"]
CMD ["--username=admin", "--password=secret123"]