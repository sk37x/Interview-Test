FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app

EXPOSE 80
EXPOSE 443

ENV ASPNETCORE_ENVIRONMENT=Development
ENV ASPNETCORE_URLS="https://+:443;http://+:80"

COPY aspnetapp.pfx /https/aspnetapp.pfx

ENV ASPNETCORE_Kestrel__Certificates__Default__Password=password
ENV ASPNETCORE_Kestrel__Certificates__Default__Path=/https/aspnetapp.pfx

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Interview-Test.GatewayApi/Interview-Test.GatewayApi.csproj", "Interview-Test.GatewayApi/"]
RUN dotnet restore "Interview-Test.GatewayApi/Interview-Test.GatewayApi.csproj"
COPY . .
WORKDIR "/src/Interview-Test.GatewayApi"
RUN dotnet build "Interview-Test.GatewayApi.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Interview-Test.GatewayApi.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Interview-Test.GatewayApi.dll"]