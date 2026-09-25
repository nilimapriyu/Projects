#!/bin/bash
echo "Starting TradePulse AI .NET Core Backend..."
export DOTNET_CLI_HOME="$(pwd)/.dotnet"
cd api
dotnet run --project src/TradingBot.Api/TradingBot.Api.csproj --launch-profile http
