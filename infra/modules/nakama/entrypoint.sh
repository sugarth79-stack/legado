# Script de arranque de Nakama (se pasa a `/bin/sh -ec`, SIN -x: con -x el shell
# imprimiría la contraseña expandida en los logs de CloudWatch).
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

/nakama/nakama migrate up --database.address "$DB_ADDR"
exec /nakama/nakama --name nakama1 \
  --database.address "$DB_ADDR" \
  --runtime.js_entrypoint index.js
