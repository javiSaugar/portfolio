# ---- Compilación ----
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Portfolio.csproj ./
RUN dotnet restore

COPY . .
RUN dotnet publish Portfolio.csproj -c Release -o /app/publish --no-restore

# ---- Ejecución ----
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# El proxy de la plataforma (Render, Railway, Fly...) termina el HTTPS:
# esta variable hace que ASP.NET Core confíe en X-Forwarded-Proto / X-Forwarded-For.
ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_FORWARDEDHEADERS_ENABLED=true \
    DOTNET_EnableDiagnostics=0

EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "Portfolio.dll"]
