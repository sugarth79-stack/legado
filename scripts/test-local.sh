#!/usr/bin/env bash
# Ejecuta los tests sin nuget.org: compila con el sustituto local de xUnit (LocalShim=true).
# En CI y en tu máquina usa simplemente: dotnet test Legado.sln
# Ejecuta Legado.Core.Tests y Legado.Client.Logic.Tests; falla si cualquiera falla.
# Uso: scripts/test-local.sh [filtro-por-nombre]
set -euo pipefail
cd "$(dirname "$0")/.."
CFG=tools/offline.nuget.config
TESTS=(Legado.Core.Tests Legado.Client.Logic.Tests)
for t in "${TESTS[@]}"; do
  dotnet build "tests/$t/$t.csproj" -p:LocalShim=true --configfile "$CFG" -nologo -v q -clp:ErrorsOnly
done
dotnet build tools/ShimRunner/ShimRunner.csproj --configfile "$CFG" -nologo -v q -clp:ErrorsOnly
status=0
for t in "${TESTS[@]}"; do
  echo "== $t =="
  dotnet tools/ShimRunner/bin/Debug/net8.0/ShimRunner.dll "tests/$t/bin/Debug/net8.0/$t.dll" "${1:-}" || status=1
done
exit $status
