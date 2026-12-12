// Validaciones de formulario que replican las reglas del backend (DataAnnotations).

export const REGEX_EMAIL = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

export interface CamposPersona {
  nombre: string;
  apellido: string;
  telefono?: string | null;
  email?: string | null;
  direccion?: string | null;
}

/** Valida nombre, apellido y datos de contacto. Devuelve los errores por campo. */
export function validarPersona(datos: CamposPersona): Record<string, string> {
  const errores: Record<string, string> = {};

  const nombre = datos.nombre.trim();
  if (!nombre) errores.nombre = 'El nombre es obligatorio.';
  else if (nombre.length < 2 || nombre.length > 100)
    errores.nombre = 'El nombre debe tener entre 2 y 100 caracteres.';

  const apellido = datos.apellido.trim();
  if (!apellido) errores.apellido = 'El apellido es obligatorio.';
  else if (apellido.length < 2 || apellido.length > 100)
    errores.apellido = 'El apellido debe tener entre 2 y 100 caracteres.';

  if (datos.telefono && datos.telefono.length > 20)
    errores.telefono = 'El teléfono no puede exceder 20 caracteres.';

  if (datos.email && datos.email.trim() && !REGEX_EMAIL.test(datos.email.trim()))
    errores.email = 'El correo electrónico no tiene un formato válido.';

  if (datos.email && datos.email.length > 150)
    errores.email = 'El correo no puede exceder 150 caracteres.';

  if (datos.direccion && datos.direccion.length > 250)
    errores.direccion = 'La dirección no puede exceder 250 caracteres.';

  return errores;
}

/** Indica si el objeto de errores está vacío. */
export function sinErrores(errores: Record<string, string>): boolean {
  return Object.keys(errores).length === 0;
}
