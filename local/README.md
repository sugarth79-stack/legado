# Entorno local

Nakama 3.39.0 + PostgreSQL 16 con docker-compose, para desarrollar los modulos de `nakama/`.

> Las credenciales de `docker-compose.yml` (`postgres:localdb`, clave HTTP `defaulthttpkey`) son **solo para desarrollo local**. No se usan en ningun entorno desplegado.

## Uso

```bash
npm --prefix nakama ci && npm --prefix nakama run build
docker compose -f local/docker-compose.yml up -d --wait
```

- API: http://127.0.0.1:7350
- Consola: http://127.0.0.1:7351

Los modulos se montan desde `nakama/build` (solo lectura); tras recompilar, reinicia el servicio `nakama`.

Para parar y borrar los datos: `docker compose -f local/docker-compose.yml down -v`.

## Prueba de humo

`scripts/local-smoke.sh` construye, levanta, llama al RPC `ping` (espera `"pong":true`) y baja todo siempre. Sale con codigo distinto de 0 si falla. Funciona desde cualquier directorio.

Ojo: la prueba de humo ejecuta `down -v` sobre el mismo proyecto (`legado-local`) y borra el volumen de la base de datos local.
