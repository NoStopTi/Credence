// Source: ai.library/typescript/config/use-connection-string.ts v1.0
// Manual, explicit choice of the API environment (DEV/HOM/PRO) at bootstrap — never inferred from host or build.
// Front equivalent of builder.UseConnectionString("DEV").
// Parameters: createConnectionSelector({ DEV, HOM, PRO }) with any settings type (base URL, object...).
// Usage:
//   export const connection = createConnectionSelector({ DEV: '', HOM: '', PRO: '' });
//   connection.useConnectionString('DEV');   // main.ts, before bootstrapApplication
//   connection.active();                     // InjectionToken factory
// Version 1.0 — 2026-12-13.

export const CONNECTION_ENVIRONMENTS = ['DEV', 'HOM', 'PRO'] as const;

export type ConnectionEnvironment = (typeof CONNECTION_ENVIRONMENTS)[number];

export interface ConnectionSelector<TSettings> {
  useConnectionString(environment: ConnectionEnvironment): void;
  active(): TSettings;
}

export function createConnectionSelector<TSettings>(
  settings: Readonly<Record<ConnectionEnvironment, TSettings>>,
): ConnectionSelector<TSettings> {
  let selected: ConnectionEnvironment | null = null;

  return {
    useConnectionString(environment) {
      if (!CONNECTION_ENVIRONMENTS.includes(environment))
        throw new Error(`Unknown connection environment: ${environment}`);

      selected = environment;
    },
    active() {
      if (selected === null) throw new Error('Call useConnectionString(...) in main.ts before bootstrap.');

      return settings[selected];
    },
  };
}
