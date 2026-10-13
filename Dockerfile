# syntax=docker/dockerfile:1
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore
RUN dotnet publish src/ClinicalAsr.Api/ClinicalAsr.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://0.0.0.0:5089
EXPOSE 5089
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ClinicalAsr.Api.dll"]
