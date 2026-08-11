#!/bin/bash
set -e

export PATH="$PATH:$HOME/.dotnet:$HOME/.dotnet/tools"

BACKEND="$(cd "$(dirname "$0")/../backend" && pwd)"
cd "$BACKEND"

dotnet test ./CacaMantos.Admin.API.IntegrationTests/CacaMantos.Admin.API.IntegrationTests.csproj --verbosity normal
