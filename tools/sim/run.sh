#!/bin/sh
# Builds and runs the pacing bot with the .NET SDK that ships inside Unity (or any dotnet on PATH).
cd "$(dirname "$0")"
D=/Applications/Unity/Hub/Editor/6000.7.1f1/Unity.app/Contents/Resources/Scripting/DotNetSdk
if command -v dotnet >/dev/null; then DN=dotnet; else export DOTNET_ROOT=$D; DN=$D/dotnet; fi
$DN build -c Release -v q 2>&1 | grep -E "error|Error" ; exec $DN bin/Release/net10.0/sim.dll "$@"
