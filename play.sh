#!/bin/sh
set -eu
cd "$(dirname "$0")"
dotnet build Platformer/Platformer.csproj -c Release
node platformer-web/server.js
