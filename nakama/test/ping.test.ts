import { test } from "node:test";
import assert from "node:assert/strict";
import * as fs from "node:fs";
import * as path from "node:path";
import * as vm from "node:vm";

// El bundle de Nakama no tiene exports (módulo None): se ejecuta en un
// contexto aislado y se leen sus funciones globales, como hace el runtime.
function loadBundle(): any {
  const file = path.join(__dirname, "..", "..", "build", "index.js");
  const context = vm.createContext({});
  vm.runInContext(fs.readFileSync(file, "utf8"), context);
  return context;
}

test("rpcPing devuelve exactamente {\"pong\":true}", () => {
  const bundle = loadBundle();
  assert.equal(bundle.rpcPing(null, null, null, ""), '{"pong":true}');
});

test("InitModule registra la RPC ping una sola vez", () => {
  const bundle = loadBundle();
  const calls: Array<[string, unknown]> = [];
  const initializer = {
    registerRpc: (id: string, fn: unknown) => { calls.push([id, fn]); },
  };
  bundle.InitModule(null, { info: () => {} }, null, initializer);
  assert.equal(calls.length, 1);
  assert.equal(calls[0][0], "ping");
  assert.equal(calls[0][1], bundle.rpcPing);
});

test("el bundle no contiene import/export", () => {
  const file = path.join(__dirname, "..", "..", "build", "index.js");
  const src = fs.readFileSync(file, "utf8");
  assert.doesNotMatch(src, /^\s*(import|export)\b/m);
});
