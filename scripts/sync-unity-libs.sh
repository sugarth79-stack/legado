#!/usr/bin/env bash
# Compila Legado.Core y Legado.Client.Logic en Release y copia sus DLL (y PDB)
# a client/Assets/Plugins/Legado/ para que Unity las use.
# Uso: scripts/sync-unity-libs.sh [--configfile <ruta-nuget.config>]
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
DEST="$ROOT/client/Assets/Plugins/Legado"
PROJECTS=(Legado.Core Legado.Client.Logic)

config_args=()
while [ $# -gt 0 ]; do
  case "$1" in
    --configfile)
      if [ $# -lt 2 ]; then
        echo "Error: --configfile requiere una ruta." >&2
        exit 2
      fi
      config_args=(--configfile "$2")
      shift 2
      ;;
    *)
      echo "Uso: $0 [--configfile <ruta>]" >&2
      exit 2
      ;;
  esac
done

TMP="$(mktemp -d)"
trap 'rm -rf "$TMP"' EXIT

mkdir -p "$DEST"

for name in "${PROJECTS[@]}"; do
  out="$TMP/$name"
  echo "== Compilando $name (Release) =="
  dotnet build "$ROOT/src/$name/$name.csproj" -c Release -o "$out" \
    ${config_args[@]+"${config_args[@]}"} -nologo -v q -clp:ErrorsOnly
  for ext in dll pdb; do
    file="$out/$name.$ext"
    if [ -f "$file" ]; then
      cp -f "$file" "$DEST/"
      echo "Copiado: $name.$ext -> $DEST"
    elif [ "$ext" = "dll" ]; then
      echo "Error: no se generó $name.dll" >&2
      exit 1
    fi
  done
done
