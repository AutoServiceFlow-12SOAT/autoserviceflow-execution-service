# ============================================================
# AutoServiceFlow Execution-Service Dockerfile
# Build: docker build -f autoserviceflow-execution-service/Dockerfile -t execution-service .
# (executar a partir da raiz do monorepo)
# ============================================================

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copiar contracts (dependência compartilhada)
COPY autoserviceflow-contracts/src/AutoServiceFlow.Contracts/*.csproj ./autoserviceflow-contracts/src/AutoServiceFlow.Contracts/

# Copiar projetos do Execution-Service
COPY autoserviceflow-execution-service/*.sln ./autoserviceflow-execution-service/
COPY autoserviceflow-execution-service/src/AutoServiceFlow.Execution.Api/*.csproj ./autoserviceflow-execution-service/src/AutoServiceFlow.Execution.Api/
COPY autoserviceflow-execution-service/src/AutoServiceFlow.Execution.Application/*.csproj ./autoserviceflow-execution-service/src/AutoServiceFlow.Execution.Application/
COPY autoserviceflow-execution-service/src/AutoServiceFlow.Execution.Application.Contracts/*.csproj ./autoserviceflow-execution-service/src/AutoServiceFlow.Execution.Application.Contracts/
COPY autoserviceflow-execution-service/src/AutoServiceFlow.Execution.Domain/*.csproj ./autoserviceflow-execution-service/src/AutoServiceFlow.Execution.Domain/
COPY autoserviceflow-execution-service/src/AutoServiceFlow.Execution.Infrastructure/*.csproj ./autoserviceflow-execution-service/src/AutoServiceFlow.Execution.Infrastructure/

# Restore
WORKDIR /src/autoserviceflow-execution-service
RUN dotnet restore src/AutoServiceFlow.Execution.Api/AutoServiceFlow.Execution.Api.csproj

# Copiar código fonte
WORKDIR /src
COPY autoserviceflow-contracts/ ./autoserviceflow-contracts/
COPY autoserviceflow-execution-service/ ./autoserviceflow-execution-service/

# Build
WORKDIR /src/autoserviceflow-execution-service
RUN dotnet publish src/AutoServiceFlow.Execution.Api -c Release -o /app/publish

# Runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "AutoServiceFlow.Execution.Api.dll"]
