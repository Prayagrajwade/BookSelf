FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/Bookshelf.API/Bookshelf.API.csproj", "src/Bookshelf.API/"]
COPY ["src/Bookshelf.Application/Bookshelf.Application.csproj", "src/Bookshelf.Application/"]
COPY ["src/Bookshelf.Domain/Bookshelf.Domain.csproj", "src/Bookshelf.Domain/"]
COPY ["src/Bookshelf.Infrastructure/Bookshelf.Infrastructure.csproj", "src/Bookshelf.Infrastructure/"]
COPY ["src/SharedContracts/SharedContracts.csproj", "src/SharedContracts/"]

RUN dotnet restore "src/Bookshelf.API/Bookshelf.API.csproj"
COPY . .
RUN dotnet build "src/Bookshelf.API/Bookshelf.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "src/Bookshelf.API/Bookshelf.API.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Bookshelf.API.dll"]
