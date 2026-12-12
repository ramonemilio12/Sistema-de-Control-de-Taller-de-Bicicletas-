import { useState, type FormEvent } from 'react';
import { clientesApi, ErrorApi } from '../api/cliente';
import type { Cliente, DatosCliente } from '../api/tipos';
import { AlertaError, Cargando, Modal } from '../componentes/comunes';
import { mensajeDeError, useRecurso } from '../utils/hooks';
import { formatoFecha } from '../utils/formato';
import { sinErrores, validarPersona } from '../utils/validacion';

const FORMULARIO_VACIO: DatosCliente = {
  nombre: '',
  apellido: '',
  telefono: '',
  email: '',
  direccion: '',
};

interface ErrorEnvio {
  mensaje: string;
  detalles?: string[];
}

/** Gestión de clientes: listar, crear, editar y eliminar (RF-01 a RF-04). */
export function Clientes() {
  const { datos, cargando, error, recargar } = useRecurso<Cliente[]>(() => clientesApi.listar());

  const [mostrarFormulario, setMostrarFormulario] = useState(false);
  const [clienteEnEdicion, setClienteEnEdicion] = useState<Cliente | null>(null);
  const [formulario, setFormulario] = useState<DatosCliente>(FORMULARIO_VACIO);
  const [erroresCampo, setErroresCampo] = useState<Record<string, string>>({});
  const [errorEnvio, setErrorEnvio] = useState<ErrorEnvio | null>(null);
  const [guardando, setGuardando] = useState(false);

  function abrirNuevo() {
    setClienteEnEdicion(null);
    setFormulario(FORMULARIO_VACIO);
    setErroresCampo({});
    setErrorEnvio(null);
    setMostrarFormulario(true);
  }

  function abrirEdicion(cliente: Cliente) {
    setClienteEnEdicion(cliente);
    setFormulario({
      nombre: cliente.nombre,
      apellido: cliente.apellido,
      telefono: cliente.telefono ?? '',
      email: cliente.email ?? '',
      direccion: cliente.direccion ?? '',
    });
    setErroresCampo({});
    setErrorEnvio(null);
    setMostrarFormulario(true);
  }

  function cambiarCampo(campo: keyof DatosCliente, valor: string) {
    setFormulario((actual) => ({ ...actual, [campo]: valor }));
  }

  async function enviar(evento: FormEvent) {
    evento.preventDefault();
    const errores = validarPersona(formulario);
    setErroresCampo(errores);
    if (!sinErrores(errores)) return;

    setGuardando(true);
    setErrorEnvio(null);
    try {
      const cuerpo: DatosCliente = {
        nombre: formulario.nombre.trim(),
        apellido: formulario.apellido.trim(),
        telefono: formulario.telefono?.trim() || null,
        email: formulario.email?.trim() || null,
        direccion: formulario.direccion?.trim() || null,
      };

      if (clienteEnEdicion) {
        await clientesApi.actualizar(clienteEnEdicion.id, cuerpo);
      } else {
        await clientesApi.crear(cuerpo);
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

  async function eliminar(cliente: Cliente) {
    if (!window.confirm(`¿Eliminar al cliente "${cliente.nombreCompleto}"?`)) return;
    try {
      await clientesApi.eliminar(cliente.id);
      recargar();
    } catch (fallo) {
      window.alert(mensajeDeError(fallo));
    }
  }

  return (
    <>
      <header className="encabezado">
        <div>
          <h1>Clientes</h1>
          <p>Registro y administración de los clientes del taller.</p>
        </div>
        <button type="button" className="boton" onClick={abrirNuevo}>
          Nuevo cliente
        </button>
      </header>

      {error && <AlertaError mensaje={error} />}
      {cargando && <Cargando />}

      {datos && (
        <section className="tarjeta">
          {datos.length === 0 ? (
            <p className="vacio">Aún no hay clientes registrados.</p>
          ) : (
            <div className="tabla-contenedor">
              <table className="tabla">
                <thead>
                  <tr>
                    <th>Cliente</th>
                    <th>Teléfono</th>
                    <th>Correo</th>
                    <th>Dirección</th>
                    <th>Bicicletas</th>
                    <th>Registro</th>
                    <th>Acciones</th>
                  </tr>
                </thead>
                <tbody>
                  {datos.map((cliente) => (
                    <tr key={cliente.id}>
                      <td>{cliente.nombreCompleto}</td>
                      <td>{cliente.telefono ?? '—'}</td>
                      <td>{cliente.email ?? '—'}</td>
                      <td>{cliente.direccion ?? '—'}</td>
                      <td>{cliente.cantidadBicicletas}</td>
                      <td>{formatoFecha(cliente.fechaRegistro)}</td>
                      <td className="acciones">
                        <button
                          type="button"
                          className="boton secundario pequeno"
                          onClick={() => abrirEdicion(cliente)}
                        >
                          Editar
                        </button>
                        <button
                          type="button"
                          className="boton peligro pequeno"
                          onClick={() => eliminar(cliente)}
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
          titulo={clienteEnEdicion ? 'Editar cliente' : 'Nuevo cliente'}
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

              <div className="campo ancho-completo">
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
