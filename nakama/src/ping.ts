// RPC de comprobación de vida. Sin import/export: el bundle de Nakama
// (module None) expone todo como global.
function rpcPing(ctx: nkruntime.Context, logger: nkruntime.Logger, nk: nkruntime.Nakama, payload: string): string {
  return JSON.stringify({ pong: true });
}
