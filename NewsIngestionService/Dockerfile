FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Domain/Domain.csproj", "Domain/"]
COPY ["Infrastructure/Infrastructure.csproj", "Infrastructure/"]
COPY ["NewsIngestionService/NewsIngestionService.csproj", "NewsIngestionService/"]
RUN dotnet restore "NewsIngestionService/NewsIngestionService.csproj"
COPY . .
WORKDIR "/src/NewsIngestionService"
RUN dotnet publish "NewsIngestionService.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "NewsIngestionService.dll"]
