import { useState, type FormEvent } from 'react';
import { bicicletasApi, clientesApi, ErrorApi } from '../api/cliente';
import type { Bicicleta, Cliente, DatosBicicleta } from '../api/tipos';
import { AlertaError, Cargando, Modal } from '../componentes/comunes';
import { mensajeDeError, useRecurso } from '../utils/hooks';
import { formatoFecha } from '../utils/formato';

const FORMULARIO_VACIO: DatosBicicleta = {
  marca: '',
  modelo: '',
  numeroSerie: '',
  clienteId: 0,
  color: '',
  descripcion: '',
};

interface ErrorEnvio {
  mensaje: string;
  detalles?: string[];
}

/** Gestión de bicicletas y búsquedas (RF-05 a RF-10). */
export function Bicicletas() {
  const { datos, cargando, error, recargar } = useRecurso<Bicicleta[]>(() => bicicletasApi.listar());
  const { datos: clientes } = useRecurso<Cliente[]>(() => clientesApi.listar());

  const [resultados, setResultados] = useState<Bicicleta[] | null>(null);
  const [serieBusqueda, setSerieBusqueda] = useState('');
  const [clienteBusqueda, setClienteBusqueda] = useState('');
  const [marcaBusqueda, setMarcaBusqueda] = useState('');
  const [errorBusqueda, setErrorBusqueda] = useState<string | null>(null);
  const [buscando, setBuscando] = useState(false);

  const [mostrarFormulario, setMostrarFormulario] = useState(false);
  const [enEdicion, setEnEdicion] = useState<Bicicleta | null>(null);
  const [formulario, setFormulario] = useState<DatosBicicleta>(FORMULARIO_VACIO);
  const [erroresCampo, setErroresCampo] = useState<Record<string, string>>({});
  const [errorEnvio, setErrorEnvio] = useState<ErrorEnvio | null>(null);
  const [guardando, setGuardando] = useState(false);

  const listado = resultados ?? datos;

  function validar(datosBicicleta: DatosBicicleta): Record<string, string> {
    const errores: Record<string, string> = {};
    const marca = datosBicicleta.marca.trim();
    const modelo = datosBicicleta.modelo.trim();
    const serie = datosBicicleta.numeroSerie.trim();

    if (marca.length < 2 || marca.length > 50)
      errores.marca = 'La marca debe tener entre 2 y 50 caracteres.';
    if (!modelo || modelo.length > 50) errores.modelo = 'El modelo es obligatorio (máx. 50).';
    if (serie.length < 3 || serie.length > 50)
      errores.numeroSerie = 'El número de serie debe tener entre 3 y 50 caracteres.';
    if (!datosBicicleta.clienteId) errores.clienteId = 'Seleccione un cliente.';
    if (datosBicicleta.color && datosBicicleta.color.length > 20)
      errores.color = 'El color no puede exceder 20 caracteres.';
    if (datosBicicleta.descripcion && datosBicicleta.descripcion.length > 500)
      errores.descripcion = 'La descripción no puede exceder 500 caracteres.';

    return errores;
  }

  async function buscarPorSerie(evento: FormEvent) {
    evento.preventDefault();
    if (!serieBusqueda.trim()) {
      setErrorBusqueda('Indique un número de serie.');
      return;
    }
    setBuscando(true);
    setErrorBusqueda(null);
    try {
      const encontrada = await bicicletasApi.buscarPorSerie(serieBusqueda.trim());
      setResultados([encontrada]);
    } catch (fallo) {
      setResultados([]);
      setErrorBusqueda(mensajeDeError(fallo));
    } finally {
      setBuscando(false);
    }
  }

  async function buscarPorClienteMarca(evento: FormEvent) {
    evento.preventDefault();
    if (!clienteBusqueda) {
      setErrorBusqueda('Seleccione un cliente.');
      return;
    }
    if (!marcaBusqueda.trim()) {
      setErrorBusqueda('Indique una marca.');
      return;
    }
    setBuscando(true);
    setErrorBusqueda(null);
    try {
      const encontradas = await bicicletasApi.buscarPorClienteYMarca(
        Number(clienteBusqueda),
        marcaBusqueda.trim(),
      );
      setResultados(encontradas);
    } catch (fallo) {
      setResultados([]);
      setErrorBusqueda(mensajeDeError(fallo));
    } finally {
      setBuscando(false);
    }
  }

  function limpiarBusqueda() {
    setSerieBusqueda('');
    setClienteBusqueda('');
    setMarcaBusqueda('');
    setErrorBusqueda(null);
    setResultados(null);
  }

  function abrirNuevo() {
    setEnEdicion(null);
    setFormulario({ ...FORMULARIO_VACIO, clienteId: clientes?.[0]?.id ?? 0 });
    setErroresCampo({});
    setErrorEnvio(null);
    setMostrarFormulario(true);
  }

  function abrirEdicion(bicicleta: Bicicleta) {
    setEnEdicion(bicicleta);
    setFormulario({
      marca: bicicleta.marca,
      modelo: bicicleta.modelo,
      numeroSerie: bicicleta.numeroSerie,
      clienteId: bicicleta.clienteId,
      color: bicicleta.color ?? '',
      descripcion: bicicleta.descripcion ?? '',
    });
    setErroresCampo({});
    setErrorEnvio(null);
    setMostrarFormulario(true);
  }

  function cambiarCampo(campo: keyof DatosBicicleta, valor: string) {
    setFormulario((actual) => ({ ...actual, [campo]: valor }));
  }

  async function enviar(evento: FormEvent) {
    evento.preventDefault();
    const errores = validar(formulario);
    setErroresCampo(errores);
    if (Object.keys(errores).length > 0) return;

    setGuardando(true);
    setErrorEnvio(null);
    try {
      const cuerpo: DatosBicicleta = {
        marca: formulario.marca.trim(),
        modelo: formulario.modelo.trim(),
        numeroSerie: formulario.numeroSerie.trim(),
        clienteId: Number(formulario.clienteId),
        color: formulario.color?.trim() || null,
        descripcion: formulario.descripcion?.trim() || null,
      };

      if (enEdicion) {
        await bicicletasApi.actualizar(enEdicion.id, cuerpo);
      } else {
        await bicicletasApi.crear(cuerpo);
      }

      setMostrarFormulario(false);
      setResultados(null);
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

  async function eliminar(bicicleta: Bicicleta) {
    if (!window.confirm(`¿Eliminar la bicicleta "${bicicleta.resumen}"?`)) return;
    try {
      await bicicletasApi.eliminar(bicicleta.id);
      setResultados(null);
      recargar();
    } catch (fallo) {
      window.alert(mensajeDeError(fallo));
    }
  }

  return (
    <>
      <header className="encabezado">
        <div>
          <h1>Bicicletas</h1>
          <p>Inventario de bicicletas registradas por cliente.</p>
        </div>
        <button type="button" className="boton" onClick={abrirNuevo}>
          Nueva bicicleta
        </button>
      </header>

      <section className="tarjeta">
        <h2>Búsqueda</h2>
        <p className="subtexto">Busque por número de serie o por cliente y marca.</p>

        {errorBusqueda && <AlertaError mensaje={errorBusqueda} />}

        <form className="filtros" onSubmit={buscarPorSerie}>
          <div className="campo">
            <label htmlFor="serie">Número de serie</label>
            <input
              id="serie"
              value={serieBusqueda}
              onChange={(evento) => setSerieBusqueda(evento.target.value)}
            />
          </div>
          <button type="submit" className="boton secundario" disabled={buscando}>
            Buscar por serie
          </button>
        </form>

        <form className="filtros" style={{ marginTop: '1rem' }} onSubmit={buscarPorClienteMarca}>
          <div className="campo">
            <label htmlFor="clienteBusqueda">Cliente</label>
            <select
              id="clienteBusqueda"
              value={clienteBusqueda}
              onChange={(evento) => setClienteBusqueda(evento.target.value)}
            >
              <option value="">Seleccione…</option>
              {clientes?.map((cliente) => (
                <option key={cliente.id} value={cliente.id}>
                  {cliente.nombreCompleto}
                </option>
              ))}
            </select>
          </div>
          <div className="campo">
            <label htmlFor="marcaBusqueda">Marca</label>
            <input
              id="marcaBusqueda"
              value={marcaBusqueda}
              onChange={(evento) => setMarcaBusqueda(evento.target.value)}
            />
          </div>
          <button type="submit" className="boton secundario" disabled={buscando}>
            Buscar por cliente y marca
          </button>
          <button type="button" className="boton secundario" onClick={limpiarBusqueda}>
            Limpiar
          </button>
        </form>
      </section>

      {error && <AlertaError mensaje={error} />}
      {cargando && <Cargando />}

      {listado && (
        <section className="tarjeta">
          <div className="encabezado-seccion">
            <h2>{resultados ? 'Resultados de la búsqueda' : 'Todas las bicicletas'}</h2>
            <span className="subtexto">{listado.length} registro(s)</span>
          </div>

          {listado.length === 0 ? (
            <p className="vacio">No se encontraron bicicletas.</p>
          ) : (
            <div className="tabla-contenedor">
              <table className="tabla">
                <thead>
                  <tr>
                    <th>Marca</th>
                    <th>Modelo</th>
                    <th>Serie</th>
                    <th>Color</th>
                    <th>Cliente</th>
                    <th>Ingreso</th>
                    <th>Acciones</th>
                  </tr>
                </thead>
                <tbody>
                  {listado.map((bicicleta) => (
                    <tr key={bicicleta.id}>
                      <td>{bicicleta.marca}</td>
                      <td>{bicicleta.modelo}</td>
                      <td>{bicicleta.numeroSerie}</td>
                      <td>{bicicleta.color ?? '—'}</td>
                      <td>{bicicleta.clienteNombre}</td>
                      <td>{formatoFecha(bicicleta.fechaIngreso)}</td>
                      <td className="acciones">
                        <button
                          type="button"
                          className="boton secundario pequeno"
                          onClick={() => abrirEdicion(bicicleta)}
                        >
                          Editar
                        </button>
                        <button
                          type="button"
                          className="boton peligro pequeno"
                          onClick={() => eliminar(bicicleta)}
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
          titulo={enEdicion ? 'Editar bicicleta' : 'Nueva bicicleta'}
          onCerrar={() => setMostrarFormulario(false)}
        >
          {errorEnvio && <AlertaError mensaje={errorEnvio.mensaje} detalles={errorEnvio.detalles} />}

          <form onSubmit={enviar} noValidate>
            <div className="formulario">
              <div className="campo">
                <label htmlFor="marca">Marca</label>
                <input
                  id="marca"
                  value={formulario.marca}
                  onChange={(evento) => cambiarCampo('marca', evento.target.value)}
                />
                {erroresCampo.marca && <span className="error-campo">{erroresCampo.marca}</span>}
              </div>

              <div className="campo">
                <label htmlFor="modelo">Modelo</label>
                <input
                  id="modelo"
                  value={formulario.modelo}
                  onChange={(evento) => cambiarCampo('modelo', evento.target.value)}
                />
                {erroresCampo.modelo && <span className="error-campo">{erroresCampo.modelo}</span>}
              </div>

              <div className="campo">
                <label htmlFor="numeroSerie">Número de serie</label>
                <input
                  id="numeroSerie"
                  value={formulario.numeroSerie}
                  onChange={(evento) => cambiarCampo('numeroSerie', evento.target.value)}
                />
                {erroresCampo.numeroSerie && (
                  <span className="error-campo">{erroresCampo.numeroSerie}</span>
                )}
              </div>

              <div className="campo">
                <label htmlFor="color">Color</label>
                <input
                  id="color"
                  value={formulario.color ?? ''}
                  onChange={(evento) => cambiarCampo('color', evento.target.value)}
                />
                {erroresCampo.color && <span className="error-campo">{erroresCampo.color}</span>}
              </div>

              <div className="campo">
                <label htmlFor="clienteId">Cliente</label>
                <select
                  id="clienteId"
                  value={formulario.clienteId || ''}
                  onChange={(evento) => cambiarCampo('clienteId', evento.target.value)}
                >
                  <option value="">Seleccione…</option>
                  {clientes?.map((cliente) => (
                    <option key={cliente.id} value={cliente.id}>
                      {cliente.nombreCompleto}
                    </option>
                  ))}
                </select>
                {erroresCampo.clienteId && (
                  <span className="error-campo">{erroresCampo.clienteId}</span>
                )}
              </div>

              <div className="campo ancho-completo">
                <label htmlFor="descripcion">Descripción</label>
                <textarea
                  id="descripcion"
                  rows={3}
                  value={formulario.descripcion ?? ''}
                  onChange={(evento) => cambiarCampo('descripcion', evento.target.value)}
                />
                {erroresCampo.descripcion && (
                  <span className="error-campo">{erroresCampo.descripcion}</span>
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
