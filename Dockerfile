# Build stage: restore and publish the web app with the .NET 10 SDK.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY HelpDesk.Web/HelpDesk.Web.csproj HelpDesk.Web/
RUN dotnet restore HelpDesk.Web/HelpDesk.Web.csproj

COPY HelpDesk.Web/ HelpDesk.Web/
RUN dotnet publish HelpDesk.Web/HelpDesk.Web.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish

# Runtime stage: only the ASP.NET Core runtime and the published files.
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# The SQLite file lives in /app/data so it can be kept in a volume.
ENV ASPNETCORE_HTTP_PORTS=8080 \
    HELPDESK_DB_PATH=/app/data/helpdesk.db

COPY --from=build /app/publish .
RUN mkdir -p /app/data && chown -R app:app /app/data

USER app
EXPOSE 8080
VOLUME ["/app/data"]

ENTRYPOINT ["dotnet", "HelpDesk.Web.dll"]
