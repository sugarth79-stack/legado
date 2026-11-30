// Punto de entrada del runtime JS de Nakama: busca InitModule por nombre global.
function InitModule(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, initializer: nkruntime.Initializer): void {
  initializer.registerRpc("ping", rpcPing);
  logger.info("Módulo Legado cargado");
}

// Referencia para que tsc no elimine InitModule (patrón de la guía de Nakama).
!InitModule && InitModule.bind(null);
