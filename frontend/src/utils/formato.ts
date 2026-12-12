// Utilidades de formato y etiquetas en español.

import type { EstadoReparacion, SeveridadDanio, TipoReparacion } from '../api/tipos';

const moneda = new Intl.NumberFormat('es-DO', {
  style: 'currency',
  currency: 'DOP',
  minimumFractionDigits: 2,
});

/** Formatea un monto en pesos dominicanos: RD$ 1,234.56 */
export function formatoMoneda(valor: number): string {
  return moneda.format(valor).replace('DOP', 'RD$').replace('RD$', 'RD$ ');
}

/** Formatea una fecha ISO como dd/mm/aaaa. */
export function formatoFecha(iso: string | null | undefined): string {
  if (!iso) return '—';
  const fecha = new Date(iso);
  return Number.isNaN(fecha.getTime()) ? '—' : fecha.toLocaleDateString('es-DO');
}

/** Formatea fecha y hora: dd/mm/aaaa hh:mm. */
export function formatoFechaHora(iso: string | null | undefined): string {
  if (!iso) return '—';
  const fecha = new Date(iso);
  return Number.isNaN(fecha.getTime())
    ? '—'
    : fecha.toLocaleString('es-DO', {
        day: '2-digit',
        month: '2-digit',
        year: 'numeric',
        hour: '2-digit',
        minute: '2-digit',
      });
}

/** Convierte una fecha ISO a valor para <input type="date"> (aaaa-mm-dd). */
export function paraInputFecha(iso: string | null | undefined): string {
  if (!iso) return '';
  const fecha = new Date(iso);
  return Number.isNaN(fecha.getTime()) ? '' : fecha.toISOString().slice(0, 10);
}

const ETIQUETAS_ESTADO: Record<EstadoReparacion, string> = {
  Recibida: 'Recibida',
  EnDiagnostico: 'En diagnóstico',
  EnReparacion: 'En reparación',
  Lista: 'Lista para entregar',
  Entregada: 'Entregada',
  Cancelada: 'Cancelada',
};

/** Etiqueta legible de un estado. */
export function etiquetaEstado(estado: EstadoReparacion): string {
  return ETIQUETAS_ESTADO[estado];
}

/** Clase CSS del distintivo de estado. */
export function claseEstado(estado: EstadoReparacion): string {
  return `insignia insignia-${estado.toLowerCase()}`;
}

const ETIQUETAS_TIPO: Record<TipoReparacion, string> = {
  Preventiva: 'Preventiva',
  Correctiva: 'Correctiva',
};

/** Etiqueta legible del tipo de reparación. */
export function etiquetaTipo(tipo: TipoReparacion): string {
  return ETIQUETAS_TIPO[tipo];
}

const ETIQUETAS_SEVERIDAD: Record<SeveridadDanio, string> = {
  Baja: 'Baja',
  Media: 'Media',
  Alta: 'Alta',
};

/** Etiqueta legible de la severidad del daño. */
export function etiquetaSeveridad(severidad: SeveridadDanio): string {
  return ETIQUETAS_SEVERIDAD[severidad];
}

/** Lista de todos los estados disponibles (para filtros). */
export const ESTADOS: EstadoReparacion[] = [
  'Recibida',
  'EnDiagnostico',
  'EnReparacion',
  'Lista',
  'Entregada',
  'Cancelada',
];

/** Lista de tipos de reparación. */
export const TIPOS: TipoReparacion[] = ['Preventiva', 'Correctiva'];

/** Lista de severidades. */
export const SEVERIDADES: SeveridadDanio[] = ['Baja', 'Media', 'Alta'];

// Transiciones de estado permitidas (refleja RN-06 del dominio).
const TRANSICIONES: Record<EstadoReparacion, EstadoReparacion[]> = {
  Recibida: ['EnDiagnostico', 'Cancelada'],
  EnDiagnostico: ['EnReparacion', 'Cancelada'],
  EnReparacion: ['Lista', 'Cancelada'],
  Lista: ['Entregada'],
  Entregada: [],
  Cancelada: [],
};

/** Estados a los que se puede pasar desde el estado actual. */
export function transicionesPermitidas(estado: EstadoReparacion): EstadoReparacion[] {
  return TRANSICIONES[estado];
}

/** Indica si la orden ya está cerrada (entregada o cancelada). */
export function estaCerrada(estado: EstadoReparacion): boolean {
  return estado === 'Entregada' || estado === 'Cancelada';
}
