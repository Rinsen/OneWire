# Build from the repository root:
#   docker buildx build --platform linux/arm64 -f sample/OneWire/Dockerfile -t onewire .
#
# Run on the Raspberry Pi (adjust the I2C bus device to match your setup):
#   docker run --rm -it --device /dev/i2c-1 onewire
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish sample/OneWire/OneWire.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/runtime:11.0
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "OneWire.dll"]
