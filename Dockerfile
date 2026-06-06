FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY OtgulNotificationBot.csproj ./
RUN dotnet restore

COPY . ./
RUN dotnet publish OtgulNotificationBot.csproj \
    --configuration Release \
    --output /app/publish \
    --no-restore

FROM mcr.microsoft.com/dotnet/runtime:10.0
WORKDIR /app

COPY --from=build /app/publish ./

ENV DOTNET_EnableDiagnostics=0
ENTRYPOINT ["dotnet", "OtgulNotificationBot.dll"]
