#!/bin/bash
DIR="$(cd "$(dirname "$0")" && pwd)"
echo "Starting TradePulse AI .NET Core Backend..."
export DOTNET_CLI_HOME="$DIR/.dotnet"
export DOTNET_TELEMETRY_OPTOUT=1
cd "$DIR/api"
dotnet build src/TradingBot.Api/TradingBot.Api.csproj -m:1 /p:UseSharedCompilation=false
dotnet run --project src/TradingBot.Api/TradingBot.Api.csproj --no-build --launch-profile http
