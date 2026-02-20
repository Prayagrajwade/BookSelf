FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/MongoService.API/MongoService.API.csproj", "src/MongoService.API/"]
COPY ["src/MongoService.Application/MongoService.Application.csproj", "src/MongoService.Application/"]
COPY ["src/MongoService.Domain/MongoService.Domain.csproj", "src/MongoService.Domain/"]
COPY ["src/MongoService.Infrastructure/MongoService.Infrastructure.csproj", "src/MongoService.Infrastructure/"]
COPY ["src/SharedContracts/SharedContracts.csproj", "src/SharedContracts/"]

RUN dotnet restore "src/MongoService.API/MongoService.API.csproj"
COPY . .
RUN dotnet build "src/MongoService.API/MongoService.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "src/MongoService.API/MongoService.API.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MongoService.API.dll"]
