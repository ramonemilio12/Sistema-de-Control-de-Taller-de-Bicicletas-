// Tipos TypeScript que reflejan los DTOs que expone la API REST.
// Los enumerados viajan como texto (JsonStringEnumConverter en el backend).

export type TipoReparacion = 'Preventiva' | 'Correctiva';

export type EstadoReparacion =
  | 'Recibida'
  | 'EnDiagnostico'
  | 'EnReparacion'
  | 'Lista'
  | 'Entregada'
  | 'Cancelada';

export type SeveridadDanio = 'Baja' | 'Media' | 'Alta';

// ---------------------------------------------------------------------------
// Clientes
// ---------------------------------------------------------------------------

export interface Cliente {
  id: number;
  nombre: string;
  apellido: string;
  nombreCompleto: string;
  telefono: string | null;
  email: string | null;
  direccion: string | null;
  fechaRegistro: string;
  cantidadBicicletas: number;
}

export interface DatosCliente {
  nombre: string;
  apellido: string;
  telefono?: string | null;
  email?: string | null;
  direccion?: string | null;
}

// ---------------------------------------------------------------------------
// Técnicos
// ---------------------------------------------------------------------------

export interface Tecnico {
  id: number;
  nombre: string;
  apellido: string;
  nombreCompleto: string;
  especialidad: string;
  activo: boolean;
  telefono: string | null;
  email: string | null;
  direccion: string | null;
  fechaRegistro: string;
}

export interface DatosTecnico {
  nombre: string;
  apellido: string;
  especialidad: string;
  telefono?: string | null;
  email?: string | null;
  direccion?: string | null;
}

// ---------------------------------------------------------------------------
// Bicicletas
// ---------------------------------------------------------------------------

export interface Bicicleta {
  id: number;
  marca: string;
  modelo: string;
  color: string | null;
  numeroSerie: string;
  descripcion: string | null;
  fechaIngreso: string;
  clienteId: number;
  clienteNombre: string;
  resumen: string;
}

export interface DatosBicicleta {
  marca: string;
  modelo: string;
  numeroSerie: string;
  clienteId: number;
  color?: string | null;
  descripcion?: string | null;
}

// ---------------------------------------------------------------------------
// Diagnóstico y reparaciones
// ---------------------------------------------------------------------------

export interface Diagnostico {
  id: number;
  descripcion: string;
  recomendaciones: string | null;
  costoEstimado: number;
  fechaDiagnostico: string;
}

export interface Reparacion {
  id: number;
  numeroOrden: string;
  tipo: TipoReparacion;
  estado: EstadoReparacion;
  fechaRecepcion: string;
  fechaEntrega: string | null;
  manoDeObra: number;
  costoPiezas: number;
  costoTotal: number;
  bicicletaId: number;
  bicicletaResumen: string;
  clienteId: number;
  clienteNombre: string;
  tecnicoId: number;
  tecnicoNombre: string;
  tieneDiagnostico: boolean;
}

export interface ReparacionDetalle extends Reparacion {
  bicicletaNumeroSerie: string;
  tecnicoEspecialidad: string;
  revisionCompleta: boolean | null;
  proximoMantenimiento: string | null;
  esGarantia: boolean | null;
  severidad: SeveridadDanio | null;
  diagnostico: Diagnostico | null;
}

export interface DatosReparacion {
  bicicletaId: number;
  tecnicoId: number;
  tipo: TipoReparacion;
  manoDeObra: number;
  costoPiezas: number;
  revisionCompleta: boolean;
  proximoMantenimiento?: string | null;
  esGarantia: boolean;
  severidad: SeveridadDanio;
}

export interface DatosDiagnostico {
  descripcion: string;
  recomendaciones?: string | null;
  costoEstimado: number;
}

export interface DatosCostos {
  manoDeObra: number;
  costoPiezas: number;
}

export interface FiltroReparacion {
  clienteId?: number;
  estado?: EstadoReparacion;
  tecnicoId?: number;
  desde?: string;
  hasta?: string;
}

export interface ResultadoCosto {
  reparacionId: number;
  descuento: number;
  costoTotal: number;
}

// ---------------------------------------------------------------------------
// Dashboard
// ---------------------------------------------------------------------------

export interface Dashboard {
  reparacionesActivas: number;
  listasParaEntregar: number;
  ingresosDelMes: number;
  anio: number;
  mes: number;
  reparacionesActivasDetalle: Reparacion[];
  listasParaEntregarDetalle: Reparacion[];
}
