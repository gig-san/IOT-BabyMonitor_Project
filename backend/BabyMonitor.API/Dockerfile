# Pokreni Docker build iz foldera u kojem se nalazi BabyMonitor.API.csproj.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Prvo preuzmi NuGet pakete. Docker ovaj korak može ponovo iskoristiti.
COPY BabyMonitor.API.csproj ./
RUN dotnet restore BabyMonitor.API.csproj

# Pripremi Release verziju API-ja za Linux.
COPY . ./
RUN dotnet publish BabyMonitor.API.csproj -c Release --no-restore -o /out -p:UseAppHost=false

# U završnoj slici pokrećemo samo objavljeni API.
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
RUN apt-get update && \
    apt-get install -y --no-install-recommends sqlite3 && \
    rm -rf /var/lib/apt/lists/*
WORKDIR /app
COPY --from=build /out/ ./

# Na hostingu poveži trajni disk s /data i omogući aplikaciji upis u taj folder.
RUN mkdir -p /data && chown "$APP_UID" /data
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ConnectionStrings__Main="Data Source=/data/BabyMonitor.db;Foreign Keys=True"

# Dopušteni naziv servera (AllowedHosts) postavi u postavkama hostinga.
USER $APP_UID
EXPOSE 8080
# Ako hosting dodijeli PORT, koristi taj port. Inače koristi 8080.
ENTRYPOINT ["sh", "-c", "exec dotnet BabyMonitor.API.dll --urls \"http://0.0.0.0:${PORT:-8080}\""]
