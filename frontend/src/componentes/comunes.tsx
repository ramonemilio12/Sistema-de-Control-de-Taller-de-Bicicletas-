import type { ReactNode } from 'react';
import type { EstadoReparacion } from '../api/tipos';
import { claseEstado, etiquetaEstado } from '../utils/formato';

/** Indicador de carga. */
export function Cargando({ texto = 'Cargando…' }: { texto?: string }) {
  return <div className="cargando">{texto}</div>;
}

/** Mensaje de error uniforme, con la lista de detalles si existe. */
export function AlertaError({ mensaje, detalles }: { mensaje: string; detalles?: string[] }) {
  return (
    <div className="alerta alerta-error" role="alert">
      <strong>{mensaje}</strong>
      {detalles && detalles.length > 0 && (
        <ul>
          {detalles.map((detalle) => (
            <li key={detalle}>{detalle}</li>
          ))}
        </ul>
      )}
    </div>
  );
}

/** Distintivo visual del estado de una reparación. */
export function InsigniaEstado({ estado }: { estado: EstadoReparacion }) {
  return <span className={claseEstado(estado)}>{etiquetaEstado(estado)}</span>;
}

/** Ventana modal sencilla. Se cierra al pulsar el fondo. */
export function Modal({
  titulo,
  children,
  onCerrar,
}: {
  titulo: string;
  children: ReactNode;
  onCerrar: () => void;
}) {
  return (
    <div className="fondo-modal" onClick={onCerrar} role="presentation">
      <div className="modal" onClick={(evento) => evento.stopPropagation()} role="dialog" aria-modal="true">
        <h2>{titulo}</h2>
        {children}
      </div>
    </div>
  );
}
