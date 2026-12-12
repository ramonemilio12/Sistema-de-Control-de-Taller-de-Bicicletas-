import { useState, type FormEvent } from 'react';
import { ErrorApi, tecnicosApi } from '../api/cliente';
import type { DatosTecnico, Tecnico } from '../api/tipos';
import { AlertaError, Cargando, Modal } from '../componentes/comunes';
import { mensajeDeError, useRecurso } from '../utils/hooks';
import { formatoFecha } from '../utils/formato';
import { sinErrores, validarPersona } from '../utils/validacion';

const FORMULARIO_VACIO: DatosTecnico = {
  nombre: '',
  apellido: '',
  especialidad: '',
  telefono: '',
  email: '',
  direccion: '',
};

interface ErrorEnvio {
  mensaje: string;
  detalles?: string[];
}

/** Gestión de técnicos: listar, crear, editar, activar/desactivar (RF-11 y RF-12). */
export function Tecnicos() {
  const { datos, cargando, error, recargar } = useRecurso<Tecnico[]>(() => tecnicosApi.listar());

  const [mostrarFormulario, setMostrarFormulario] = useState(false);
  const [tecnicoEnEdicion, setTecnicoEnEdicion] = useState<Tecnico | null>(null);
  const [formulario, setFormulario] = useState<DatosTecnico>(FORMULARIO_VACIO);
  const [erroresCampo, setErroresCampo] = useState<Record<string, string>>({});
  const [errorEnvio, setErrorEnvio] = useState<ErrorEnvio | null>(null);
  const [guardando, setGuardando] = useState(false);

  function validar(datos: DatosTecnico): Record<string, string> {
    const errores = validarPersona(datos);
    const especialidad = datos.especialidad.trim();
    if (!especialidad) errores.especialidad = 'La especialidad es obligatoria.';
    else if (especialidad.length < 3 || especialidad.length > 100)
      errores.especialidad = 'La especialidad debe tener entre 3 y 100 caracteres.';
    return errores;
  }

  function abrirNuevo() {
    setTecnicoEnEdicion(null);
    setFormulario(FORMULARIO_VACIO);
    setErroresCampo({});
    setErrorEnvio(null);
    setMostrarFormulario(true);
  }

  function abrirEdicion(tecnico: Tecnico) {
    setTecnicoEnEdicion(tecnico);
    setFormulario({
      nombre: tecnico.nombre,
      apellido: tecnico.apellido,
      especialidad: tecnico.especialidad,
      telefono: tecnico.telefono ?? '',
      email: tecnico.email ?? '',
      direccion: tecnico.direccion ?? '',
    });
    setErroresCampo({});
    setErrorEnvio(null);
    setMostrarFormulario(true);
  }

  function cambiarCampo(campo: keyof DatosTecnico, valor: string) {
    setFormulario((actual) => ({ ...actual, [campo]: valor }));
  }

  async function enviar(evento: FormEvent) {
    evento.preventDefault();
    const errores = validar(formulario);
    setErroresCampo(errores);
    if (!sinErrores(errores)) return;

    setGuardando(true);
    setErrorEnvio(null);
    try {
      const cuerpo: DatosTecnico = {
        nombre: formulario.nombre.trim(),
        apellido: formulario.apellido.trim(),
        especialidad: formulario.especialidad.trim(),
        telefono: formulario.telefono?.trim() || null,
        email: formulario.email?.trim() || null,
        direccion: formulario.direccion?.trim() || null,
      };

      if (tecnicoEnEdicion) {
        await tecnicosApi.actualizar(tecnicoEnEdicion.id, cuerpo);
      } else {
        await tecnicosApi.crear(cuerpo);
      }

      setMostrarFormulario(false);
      recargar();
    } catch (fallo) {
      setErrorEnvio(
        fallo instanceof ErrorApi
          ? { mensaje: fallo.message, detalles: fallo.errores }
          : { mensaje: mensajeDeError(fallo) },
      );
    } finally {
      setGuardando(false);
    }
  }

  async function cambiarEstado(tecnico: Tecnico) {
    try {
      await tecnicosApi.cambiarEstado(tecnico.id, !tecnico.activo);
      recargar();
    } catch (fallo) {
      window.alert(mensajeDeError(fallo));
    }
  }

  async function eliminar(tecnico: Tecnico) {
    if (!window.confirm(`¿Eliminar al técnico "${tecnico.nombreCompleto}"?`)) return;
    try {
      await tecnicosApi.eliminar(tecnico.id);
      recargar();
    } catch (fallo) {
      window.alert(mensajeDeError(fallo));
    }
  }

  return (
    <>
      <header className="encabezado">
        <div>
          <h1>Técnicos</h1>
          <p>Personal que ejecuta las reparaciones.</p>
        </div>
        <button type="button" className="boton" onClick={abrirNuevo}>
          Nuevo técnico
        </button>
      </header>

      {error && <AlertaError mensaje={error} />}
      {cargando && <Cargando />}

      {datos && (
        <section className="tarjeta">
          {datos.length === 0 ? (
            <p className="vacio">Aún no hay técnicos registrados.</p>
          ) : (
            <div className="tabla-contenedor">
              <table className="tabla">
                <thead>
                  <tr>
                    <th>Técnico</th>
                    <th>Especialidad</th>
                    <th>Teléfono</th>
                    <th>Correo</th>
                    <th>Estado</th>
                    <th>Registro</th>
                    <th>Acciones</th>
                  </tr>
                </thead>
                <tbody>
                  {datos.map((tecnico) => (
                    <tr key={tecnico.id}>
                      <td>{tecnico.nombreCompleto}</td>
                      <td>{tecnico.especialidad}</td>
                      <td>{tecnico.telefono ?? '—'}</td>
                      <td>{tecnico.email ?? '—'}</td>
                      <td>
                        <span className={tecnico.activo ? 'insignia insignia-lista' : 'insignia insignia-entregada'}>
                          {tecnico.activo ? 'Activo' : 'Inactivo'}
                        </span>
                      </td>
                      <td>{formatoFecha(tecnico.fechaRegistro)}</td>
                      <td className="acciones">
                        <button
                          type="button"
                          className="boton secundario pequeno"
                          onClick={() => abrirEdicion(tecnico)}
                        >
                          Editar
                        </button>
                        <button
                          type="button"
                          className="boton secundario pequeno"
                          onClick={() => cambiarEstado(tecnico)}
                        >
                          {tecnico.activo ? 'Desactivar' : 'Activar'}
                        </button>
                        <button
                          type="button"
                          className="boton peligro pequeno"
                          onClick={() => eliminar(tecnico)}
                        >
                          Eliminar
                        </button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </section>
      )}

      {mostrarFormulario && (
        <Modal
          titulo={tecnicoEnEdicion ? 'Editar técnico' : 'Nuevo técnico'}
          onCerrar={() => setMostrarFormulario(false)}
        >
          {errorEnvio && <AlertaError mensaje={errorEnvio.mensaje} detalles={errorEnvio.detalles} />}

          <form onSubmit={enviar} noValidate>
            <div className="formulario">
              <div className="campo">
                <label htmlFor="nombre">Nombre</label>
                <input
                  id="nombre"
                  value={formulario.nombre}
                  onChange={(evento) => cambiarCampo('nombre', evento.target.value)}
                />
                {erroresCampo.nombre && <span className="error-campo">{erroresCampo.nombre}</span>}
              </div>

              <div className="campo">
                <label htmlFor="apellido">Apellido</label>
                <input
                  id="apellido"
                  value={formulario.apellido}
                  onChange={(evento) => cambiarCampo('apellido', evento.target.value)}
                />
                {erroresCampo.apellido && (
                  <span className="error-campo">{erroresCampo.apellido}</span>
                )}
              </div>

              <div className="campo">
                <label htmlFor="especialidad">Especialidad</label>
                <input
                  id="especialidad"
                  value={formulario.especialidad}
                  onChange={(evento) => cambiarCampo('especialidad', evento.target.value)}
                />
                {erroresCampo.especialidad && (
                  <span className="error-campo">{erroresCampo.especialidad}</span>
                )}
              </div>

              <div className="campo">
                <label htmlFor="telefono">Teléfono</label>
                <input
                  id="telefono"
                  value={formulario.telefono ?? ''}
                  onChange={(evento) => cambiarCampo('telefono', evento.target.value)}
                />
                {erroresCampo.telefono && <span className="error-campo">{erroresCampo.telefono}</span>}
              </div>

              <div className="campo">
                <label htmlFor="email">Correo electrónico</label>
                <input
                  id="email"
                  type="email"
                  value={formulario.email ?? ''}
                  onChange={(evento) => cambiarCampo('email', evento.target.value)}
                />
                {erroresCampo.email && <span className="error-campo">{erroresCampo.email}</span>}
              </div>

              <div className="campo">
                <label htmlFor="direccion">Dirección</label>
                <input
                  id="direccion"
                  value={formulario.direccion ?? ''}
                  onChange={(evento) => cambiarCampo('direccion', evento.target.value)}
                />
                {erroresCampo.direccion && (
                  <span className="error-campo">{erroresCampo.direccion}</span>
                )}
              </div>
            </div>

            <div className="acciones-formulario">
              <button type="submit" className="boton" disabled={guardando}>
                {guardando ? 'Guardando…' : 'Guardar'}
              </button>
              <button
                type="button"
                className="boton secundario"
                onClick={() => setMostrarFormulario(false)}
                disabled={guardando}
              >
                Cancelar
              </button>
            </div>
          </form>
        </Modal>
      )}
    </>
  );
}
