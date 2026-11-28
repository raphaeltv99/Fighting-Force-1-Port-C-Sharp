# Imagem do servidor de salas para o Coolify, com o contexto na RAIZ do repositório.
# O Coolify não aceita "#" no Base Directory, então o build parte da raiz (Base Directory "/")
# e os caminhos abaixo apontam para C#FF1/src. O .dockerignore da raiz deixa entrar só
# FF1.Rede, FF1.Servidor e o Directory.Build.props: nada do jogo vai para a imagem.
#   docker build -f servidor/Dockerfile -t ff1-servidor .        (na raiz do repositório)
#   docker run -p 8080:8080 ff1-servidor
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["C#FF1/src/Directory.Build.props", "./"]
COPY ["C#FF1/src/FF1.Rede/FF1.Rede.csproj", "FF1.Rede/"]
COPY ["C#FF1/src/FF1.Servidor/FF1.Servidor.csproj", "FF1.Servidor/"]
RUN dotnet restore FF1.Servidor/FF1.Servidor.csproj
COPY ["C#FF1/src/FF1.Rede/", "FF1.Rede/"]
COPY ["C#FF1/src/FF1.Servidor/", "FF1.Servidor/"]
RUN dotnet publish FF1.Servidor/FF1.Servidor.csproj -c Release -o /app --no-restore -p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0
# curl: o healthcheck (Docker e Coolify) roda dentro do contêiner.
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_HTTP_PORTS=8080 \
    DOTNET_RUNNING_IN_CONTAINER=true \
    Servidor__PastaDados=/data
# Fase 18: campanhas e saves. No Coolify, /data precisa de um volume persistente (Storages), senão some a cada deploy.
RUN mkdir -p /data && chown $APP_UID /data
VOLUME /data
EXPOSE 8080
USER $APP_UID
HEALTHCHECK --interval=30s --timeout=5s --start-period=15s --retries=3 \
    CMD curl -fsS http://127.0.0.1:8080/saude || exit 1
ENTRYPOINT ["dotnet", "FF1.Servidor.dll"]
