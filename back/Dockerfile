#Etapa 1 build

# Etapa 1: build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

RUN apt-get update && \
    apt-get install -y iputils-ping && \
    rm -rf /var/lib/apt/lists/*

WORKDIR /src
COPY . .
RUN dotnet restore
RUN dotnet publish -c Release -o /app/publish

# Etapa 2: runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

# 🔑 Garante que o ASP.NET escute na porta 80
ENV ASPNETCORE_URLS=http://0.0.0.0:80

# 🔓 Expõe a porta 80 do container
EXPOSE 80

#root@nostopti.vps-kinghost.net

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Credence.Api.dll"]
