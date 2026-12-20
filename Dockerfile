# ===== build =====
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source

COPY src/Web-GDGL/Web-GDGL.csproj src/Web-GDGL/
RUN dotnet restore src/Web-GDGL/Web-GDGL.csproj

COPY src/ src/
RUN rm -rf src/Web-GDGL/bin src/Web-GDGL/obj \
    && dotnet publish src/Web-GDGL/Web-GDGL.csproj -c Release -o /app/publish /p:UseAppHost=false

# ===== runtime =====
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "Web-GDGL.dll"]
