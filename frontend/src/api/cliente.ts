// Cliente HTTP único para comunicarse con la API REST.
// Centraliza la URL base, el manejo de errores y la conversión a JSON.

import type {
  Bicicleta,
  Cliente,
  Dashboard,
  DatosBicicleta,
  DatosCliente,
  DatosCostos,
  DatosDiagnostico,
  DatosReparacion,
  DatosTecnico,
  EstadoReparacion,
  FiltroReparacion,
  Reparacion,
  ReparacionDetalle,
  ResultadoCosto,
  Tecnico,
} from './tipos';

const URL_BASE = (import.meta.env.VITE_API_URL ?? 'http://localhost:5080/api').replace(/\/$/, '');

/** Error de negocio devuelto por la API (mensaje legible para el usuario). */
export class ErrorApi extends Error {
  readonly estado: number;
  readonly errores: string[];

  constructor(mensaje: string, estado: number, errores: string[] = []) {
    super(mensaje);
    this.name = 'ErrorApi';
    this.estado = estado;
    this.errores = errores;
  }
}

async function solicitar<T>(ruta: string, opciones?: RequestInit): Promise<T> {
  let respuesta: Response;
  try {
    respuesta = await fetch(`${URL_BASE}${ruta}`, {
      headers: { 'Content-Type': 'application/json' },
      ...opciones,
    });
  } catch {
    throw new ErrorApi(
      'No se pudo contactar con el servidor. Verifique que la API esté en ejecución.',
      0,
    );
  }

  if (respuesta.status === 204) {
    return undefined as T;
  }

  const texto = await respuesta.text();
  const cuerpo = texto ? (JSON.parse(texto) as unknown) : null;

  if (!respuesta.ok) {
    const datos = (cuerpo ?? {}) as { mensaje?: string; errores?: string[] };
    throw new ErrorApi(
      datos.mensaje ?? `Error inesperado (${respuesta.status}).`,
      respuesta.status,
      Array.isArray(datos.errores) ? datos.errores : [],
    );
  }

  return cuerpo as T;
}

function aQuery(parametros: Record<string, string | number | undefined>): string {
  const partes = Object.entries(parametros)
    .filter(([, valor]) => valor !== undefined && valor !== '')
    .map(([clave, valor]) => `${clave}=${encodeURIComponent(String(valor))}`);
  return partes.length ? `?${partes.join('&')}` : '';
}

// ---------------------------------------------------------------------------
// Clientes
// ---------------------------------------------------------------------------

export const clientesApi = {
  listar: () => solicitar<Cliente[]>('/clientes'),
  obtener: (id: number) => solicitar<Cliente>(`/clientes/${id}`),
  crear: (datos: DatosCliente) =>
    solicitar<Cliente>('/clientes', { method: 'POST', body: JSON.stringify(datos) }),
  actualizar: (id: number, datos: DatosCliente) =>
    solicitar<Cliente>(`/clientes/${id}`, { method: 'PUT', body: JSON.stringify(datos) }),
  eliminar: (id: number) => solicitar<void>(`/clientes/${id}`, { method: 'DELETE' }),
};

// ---------------------------------------------------------------------------
// Técnicos
// ---------------------------------------------------------------------------

export const tecnicosApi = {
  listar: () => solicitar<Tecnico[]>('/tecnicos'),
  obtener: (id: number) => solicitar<Tecnico>(`/tecnicos/${id}`),
  crear: (datos: DatosTecnico) =>
    solicitar<Tecnico>('/tecnicos', { method: 'POST', body: JSON.stringify(datos) }),
  actualizar: (id: number, datos: DatosTecnico) =>
    solicitar<Tecnico>(`/tecnicos/${id}`, { method: 'PUT', body: JSON.stringify(datos) }),
  cambiarEstado: (id: number, activo: boolean) =>
    solicitar<Tecnico>(`/tecnicos/${id}/estado`, {
      method: 'PATCH',
      body: JSON.stringify({ activo }),
    }),
  eliminar: (id: number) => solicitar<void>(`/tecnicos/${id}`, { method: 'DELETE' }),
};

// ---------------------------------------------------------------------------
// Bicicletas
// ---------------------------------------------------------------------------

export const bicicletasApi = {
  listar: () => solicitar<Bicicleta[]>('/bicicletas'),
  obtener: (id: number) => solicitar<Bicicleta>(`/bicicletas/${id}`),
  listarPorCliente: (clienteId: number) =>
    solicitar<Bicicleta[]>(`/bicicletas/cliente/${clienteId}`),
  buscarPorSerie: (numeroSerie: string) =>
    solicitar<Bicicleta>(`/bicicletas/buscar${aQuery({ numeroSerie })}`),
  buscarPorClienteYMarca: (clienteId: number, marca: string) =>
    solicitar<Bicicleta[]>(`/bicicletas/buscar${aQuery({ clienteId, marca })}`),
  crear: (datos: DatosBicicleta) =>
    solicitar<Bicicleta>('/bicicletas', { method: 'POST', body: JSON.stringify(datos) }),
  actualizar: (id: number, datos: DatosBicicleta) =>
    solicitar<Bicicleta>(`/bicicletas/${id}`, { method: 'PUT', body: JSON.stringify(datos) }),
  eliminar: (id: number) => solicitar<void>(`/bicicletas/${id}`, { method: 'DELETE' }),
};

// ---------------------------------------------------------------------------
// Reparaciones
// ---------------------------------------------------------------------------

export const reparacionesApi = {
  listar: (filtro: FiltroReparacion = {}) =>
    solicitar<Reparacion[]>(
      `/reparaciones${aQuery({
        clienteId: filtro.clienteId,
        estado: filtro.estado,
        tecnicoId: filtro.tecnicoId,
        desde: filtro.desde,
        hasta: filtro.hasta,
      })}`,
    ),
  obtener: (id: number) => solicitar<ReparacionDetalle>(`/reparaciones/${id}`),
  listarPorBicicleta: (bicicletaId: number) =>
    solicitar<Reparacion[]>(`/reparaciones/bicicleta/${bicicletaId}`),
  crear: (datos: DatosReparacion) =>
    solicitar<ReparacionDetalle>('/reparaciones', { method: 'POST', body: JSON.stringify(datos) }),
  registrarDiagnostico: (id: number, datos: DatosDiagnostico) =>
    solicitar<ReparacionDetalle>(`/reparaciones/${id}/diagnostico`, {
      method: 'POST',
      body: JSON.stringify(datos),
    }),
  cambiarEstado: (id: number, nuevoEstado: EstadoReparacion) =>
    solicitar<Reparacion>(`/reparaciones/${id}/estado`, {
      method: 'PUT',
      body: JSON.stringify({ nuevoEstado }),
    }),
  actualizarCostos: (id: number, datos: DatosCostos) =>
    solicitar<Reparacion>(`/reparaciones/${id}/costos`, {
      method: 'PUT',
      body: JSON.stringify(datos),
    }),
  asignarTecnico: (id: number, tecnicoId: number) =>
    solicitar<Reparacion>(`/reparaciones/${id}/tecnico`, {
      method: 'PUT',
      body: JSON.stringify({ tecnicoId }),
    }),
  calcularCosto: (id: number, descuento: number) =>
    solicitar<ResultadoCosto>(`/reparaciones/${id}/costo${aQuery({ descuento })}`),
};

// ---------------------------------------------------------------------------
// Dashboard
// ---------------------------------------------------------------------------

export const dashboardApi = {
  obtener: () => solicitar<Dashboard>('/dashboard'),
};
