#!/usr/bin/env bash
# Prueba de humo local: construye los modulos, levanta Nakama + PostgreSQL,
# comprueba el RPC `ping` y lo baja todo (siempre, tambien si falla).
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
COMPOSE=(docker compose -f "$ROOT/local/docker-compose.yml")
URL="http://127.0.0.1:7350/v2/rpc/ping?http_key=defaulthttpkey&unwrap"

# shellcheck disable=SC2329 # se invoca mediante trap
cleanup() {
  "${COMPOSE[@]}" down -v || true
}
trap cleanup EXIT

npm --prefix "$ROOT/nakama" ci
npm --prefix "$ROOT/nakama" run build

if ! "${COMPOSE[@]}" up -d --wait; then
  echo "ERROR: los servicios no llegaron a estar sanos" >&2
  "${COMPOSE[@]}" logs >&2 || true
  exit 1
fi

# Los modulos pueden cargarse despues de que pase el healthcheck: reintenta ~60 s.
response=""
for _ in $(seq 1 30); do
  if response="$(curl -fsS "$URL" -d '{}' 2>/dev/null)" && [[ "$response" == *'"pong":true'* ]]; then
    echo "OK: ping -> $response"
    exit 0
  fi
  sleep 2
done

echo "ERROR: el RPC ping no respondio con \"pong\":true (ultima respuesta: '$response')" >&2
"${COMPOSE[@]}" logs nakama >&2 || true
exit 1
