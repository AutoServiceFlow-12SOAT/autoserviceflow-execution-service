FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY *.sln ./
COPY src/AutoServiceFlow.Execution.Api/*.csproj ./src/AutoServiceFlow.Execution.Api/
COPY src/AutoServiceFlow.Execution.Application/*.csproj ./src/AutoServiceFlow.Execution.Application/
COPY src/AutoServiceFlow.Execution.Domain/*.csproj ./src/AutoServiceFlow.Execution.Domain/
COPY src/AutoServiceFlow.Execution.Infrastructure/*.csproj ./src/AutoServiceFlow.Execution.Infrastructure/

RUN dotnet restore

COPY . .
RUN dotnet publish src/AutoServiceFlow.Execution.Api -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .

EXPOSE 8080
ENTRYPOINT ["dotnet", "AutoServiceFlow.Execution.Api.dll"]
