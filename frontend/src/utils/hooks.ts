// Hook reutilizable para cargar datos de la API con estados de carga y error.

import { useCallback, useEffect, useState } from 'react';
import { ErrorApi } from '../api/cliente';

/** Convierte cualquier error en un mensaje legible para el usuario. */
export function mensajeDeError(error: unknown): string {
  if (error instanceof ErrorApi) return error.message;
  if (error instanceof Error) return error.message;
  return 'Ocurrió un error inesperado.';
}

interface EstadoRecurso<T> {
  datos: T | null;
  cargando: boolean;
  error: string | null;
  recargar: () => void;
}

/**
 * Carga un recurso al montar el componente y ofrece una función para
 * recargarlo (por ejemplo tras crear, editar o eliminar).
 */
export function useRecurso<T>(cargar: () => Promise<T>, dependencias: readonly unknown[] = []): EstadoRecurso<T> {
  const [datos, setDatos] = useState<T | null>(null);
  const [cargando, setCargando] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [version, setVersion] = useState(0);

  useEffect(() => {
    let activo = true;
    setCargando(true);
    setError(null);

    cargar()
      .then((resultado) => {
        if (activo) setDatos(resultado);
      })
      .catch((fallo: unknown) => {
        if (activo) setError(mensajeDeError(fallo));
      })
      .finally(() => {
        if (activo) setCargando(false);
      });

    return () => {
      activo = false;
    };
    // Las dependencias las controla quien invoca el hook.
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [version, ...dependencias]);

  const recargar = useCallback(() => setVersion((n) => n + 1), []);

  return { datos, cargando, error, recargar };
}
