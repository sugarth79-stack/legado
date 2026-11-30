# Script de arranque de Nakama (se pasa a `/bin/sh -ec`, SIN -x: con -x el shell
# imprimiría la contraseña y las claves expandidas en los logs de CloudWatch).
# Nakama monta `postgresql://<dirección>` y la interpreta como URL, así que usuario
# y contraseña se codifican (porcentaje) antes de incluirlos.
# sslmode no se fija: Nakama usa `prefer` por defecto y negocia TLS con Aurora.
urlenc() {
  s=$1
  out=
  while [ -n "$s" ]; do
    c=${s%"${s#?}"}
    s=${s#?}
    case $c in
      [a-zA-Z0-9.~_-]) out=$out$c ;;
      *) out=$out$(printf '%%%02X' "'$c") ;;
    esac
  done
  printf '%s' "$out"
}

DB_ADDR="$(urlenc "$DB_USER"):$(urlenc "$DB_PASS")@$DB_HOST:5432/$DB_NAME"

# Aurora puede estar reanudándose de la pausa: hasta 5 intentos con 10 s de espera.
attempt=1
until /nakama/nakama migrate up --database.address "$DB_ADDR"; do
  if [ "$attempt" -ge 5 ]; then
    echo "ERROR: migrate up ha fallado $attempt veces; se aborta" >&2
    exit 1
  fi
  echo "migrate up ha fallado (intento $attempt de 5); reintento en 10 s" >&2
  attempt=$((attempt + 1))
  sleep 10
done

# Claves desde Secrets Manager (variables NAKAMA_*), nunca los valores por defecto.
exec /nakama/nakama --name nakama1 \
  --database.address "$DB_ADDR" \
  --runtime.js_entrypoint index.js \
  --console.username admin \
  --console.password "$NAKAMA_CONSOLE_PASSWORD" \
  --console.signing_key "$NAKAMA_CONSOLE_SIGNING_KEY" \
  --socket.server_key "$NAKAMA_SERVER_KEY" \
  --runtime.http_key "$NAKAMA_HTTP_KEY" \
  --session.encryption_key "$NAKAMA_SESSION_KEY" \
  --session.refresh_encryption_key "$NAKAMA_REFRESH_KEY"
