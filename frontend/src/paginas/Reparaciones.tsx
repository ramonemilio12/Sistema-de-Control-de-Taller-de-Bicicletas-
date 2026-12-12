import { useState, type FormEvent } from 'react';
import { Link } from 'react-router-dom';
import { bicicletasApi, ErrorApi, reparacionesApi, tecnicosApi } from '../api/cliente';
import type {
  Bicicleta,
  EstadoReparacion,
  FiltroReparacion,
  Reparacion,
  SeveridadDanio,
  Tecnico,
  TipoReparacion,
} from '../api/tipos';
import { AlertaError, Cargando, InsigniaEstado, Modal } from '../componentes/comunes';
import { mensajeDeError, useRecurso } from '../utils/hooks';
import {
  ESTADOS,
  SEVERIDADES,
  TIPOS,
  etiquetaEstado,
  etiquetaTipo,
  formatoFecha,
  formatoMoneda,
} from '../utils/formato';

interface FormFiltro {
  clienteId: string;
  estado: string;
  tecnicoId: string;
  desde: string;
  hasta: string;
}

interface FormReparacion {
  bicicletaId: string;
  tecnicoId: string;
  tipo: TipoReparacion;
  manoDeObra: string;
  costoPiezas: string;
  revisionCompleta: boolean;
  proximoMantenimiento: string;
  esGarantia: boolean;
  severidad: SeveridadDanio;
}

const FILTRO_VACIO: FormFiltro = { clienteId: '', estado: '', tecnicoId: '', desde: '', hasta: '' };

const REPARACION_VACIA: FormReparacion = {
  bicicletaId: '',
  tecnicoId: '',
  tipo: 'Preventiva',
  manoDeObra: '0',
  costoPiezas: '0',
  revisionCompleta: true,
  proximoMantenimiento: '',
  esGarantia: false,
  severidad: 'Media',
};

interface ErrorEnvio {
  mensaje: string;
  detalles?: string[];
}

/** Listado, filtrado y creación de órdenes de reparación (RF-13 a RF-20). */
export function Reparaciones() {
  const [filtroForm, setFiltroForm] = useState<FormFiltro>(FILTRO_VACIO);
  const [filtroAplicado, setFiltroAplicado] = useState<FiltroReparacion>({});

  const { datos, cargando, error, recargar } = useRecurso<Reparacion[]>(
    () => reparacionesApi.listar(filtroAplicado),
    [filtroAplicado],
  );
  const { datos: bicicletas } = useRecurso<Bicicleta[]>(() => bicicletasApi.listar());
  const { datos: tecnicos } = useRecurso<Tecnico[]>(() => tecnicosApi.listar());

  const [mostrarFormulario, setMostrarFormulario] = useState(false);
  const [formulario, setFormulario] = useState<FormReparacion>(REPARACION_VACIA);
  const [erroresCampo, setErroresCampo] = useState<Record<string, string>>({});
  const [errorEnvio, setErrorEnvio] = useState<ErrorEnvio | null>(null);
  const [guardando, setGuardando] = useState(false);

  const tecnicosActivos = tecnicos?.filter((tecnico) => tecnico.activo) ?? [];

  function cambiarFiltro(campo: keyof FormFiltro, valor: string) {
    setFiltroForm((actual) => ({ ...actual, [campo]: valor }));
  }

  function aplicarFiltro(evento: FormEvent) {
    evento.preventDefault();
    setFiltroAplicado({
      clienteId: filtroForm.clienteId ? Number(filtroForm.clienteId) : undefined,
      estado: (filtroForm.estado || undefined) as EstadoReparacion | undefined,
      tecnicoId: filtroForm.tecnicoId ? Number(filtroForm.tecnicoId) : undefined,
      desde: filtroForm.desde || undefined,
      hasta: filtroForm.hasta || undefined,
    });
  }

  function limpiarFiltro() {
    setFiltroForm(FILTRO_VACIO);
    setFiltroAplicado({});
  }

  function abrirNuevo() {
    setFormulario(REPARACION_VACIA);
    setErroresCampo({});
    setErrorEnvio(null);
    setMostrarFormulario(true);
  }

  function cambiarCampo<K extends keyof FormReparacion>(campo: K, valor: FormReparacion[K]) {
    setFormulario((actual) => ({ ...actual, [campo]: valor }));
  }

  function validar(): Record<string, string> {
    const errores: Record<string, string> = {};
    if (!formulario.bicicletaId) errores.bicicletaId = 'Seleccione una bicicleta.';
    if (!formulario.tecnicoId) errores.tecnicoId = 'Seleccione un técnico activo.';

    const mano = Number(formulario.manoDeObra);
    const piezas = Number(formulario.costoPiezas);
    if (Number.isNaN(mano) || mano < 0) errores.manoDeObra = 'Ingrese un monto válido (0 o más).';
    if (Number.isNaN(piezas) || piezas < 0)
      errores.costoPiezas = 'Ingrese un monto válido (0 o más).';

    return errores;
  }

  async function enviar(evento: FormEvent) {
    evento.preventDefault();
    const errores = validar();
    setErroresCampo(errores);
    if (Object.keys(errores).length > 0) return;

    setGuardando(true);
    setErrorEnvio(null);
    try {
      const esPreventiva = formulario.tipo === 'Preventiva';
      await reparacionesApi.crear({
        bicicletaId: Number(formulario.bicicletaId),
        tecnicoId: Number(formulario.tecnicoId),
        tipo: formulario.tipo,
        manoDeObra: Number(formulario.manoDeObra),
        costoPiezas: Number(formulario.costoPiezas),
        revisionCompleta: formulario.revisionCompleta,
        proximoMantenimiento:
          esPreventiva && formulario.proximoMantenimiento
            ? `${formulario.proximoMantenimiento}T00:00:00`
            : null,
        esGarantia: formulario.esGarantia,
        severidad: formulario.severidad,
      });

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

  const esPreventiva = formulario.tipo === 'Preventiva';

  return (
    <>
      <header className="encabezado">
        <div>
          <h1>Reparaciones</h1>
          <p>Órdenes de trabajo del taller.</p>
        </div>
        <button type="button" className="boton" onClick={abrirNuevo}>
          Nueva orden
        </button>
      </header>

      <section className="tarjeta">
        <h2>Filtros</h2>
        <form className="filtros" onSubmit={aplicarFiltro}>
          <div className="campo">
            <label htmlFor="f-cliente">Cliente</label>
            <input
              id="f-cliente"
              type="number"
              min={1}
              placeholder="Id"
              value={filtroForm.clienteId}
              onChange={(evento) => cambiarFiltro('clienteId', evento.target.value)}
            />
          </div>
          <div className="campo">
            <label htmlFor="f-tecnico">Técnico</label>
            <input
              id="f-tecnico"
              type="number"
              min={1}
              placeholder="Id"
              value={filtroForm.tecnicoId}
              onChange={(evento) => cambiarFiltro('tecnicoId', evento.target.value)}
            />
          </div>
          <div className="campo">
            <label htmlFor="f-estado">Estado</label>
            <select
              id="f-estado"
              value={filtroForm.estado}
              onChange={(evento) => cambiarFiltro('estado', evento.target.value)}
            >
              <option value="">Todos</option>
              {ESTADOS.map((estado) => (
                <option key={estado} value={estado}>
                  {etiquetaEstado(estado)}
                </option>
              ))}
            </select>
          </div>
          <div className="campo">
            <label htmlFor="f-desde">Desde</label>
            <input
              id="f-desde"
              type="date"
              value={filtroForm.desde}
              onChange={(evento) => cambiarFiltro('desde', evento.target.value)}
            />
          </div>
          <div className="campo">
            <label htmlFor="f-hasta">Hasta</label>
            <input
              id="f-hasta"
              type="date"
              value={filtroForm.hasta}
              onChange={(evento) => cambiarFiltro('hasta', evento.target.value)}
            />
          </div>
          <button type="submit" className="boton secundario">
            Filtrar
          </button>
          <button type="button" className="boton secundario" onClick={limpiarFiltro}>
            Limpiar
          </button>
        </form>
      </section>

      {error && <AlertaError mensaje={error} />}
      {cargando && <Cargando />}

      {datos && (
        <section className="tarjeta">
          <div className="encabezado-seccion">
            <h2>Órdenes</h2>
            <span className="subtexto">{datos.length} orden(es)</span>
          </div>

          {datos.length === 0 ? (
            <p className="vacio">No hay órdenes que coincidan con el filtro.</p>
          ) : (
            <div className="tabla-contenedor">
              <table className="tabla">
                <thead>
                  <tr>
                    <th>Orden</th>
                    <th>Cliente</th>
                    <th>Bicicleta</th>
                    <th>Tipo</th>
                    <th>Estado</th>
                    <th>Técnico</th>
                    <th>Recibida</th>
                    <th>Total</th>
                    <th></th>
                  </tr>
                </thead>
                <tbody>
                  {datos.map((reparacion) => (
                    <tr key={reparacion.id}>
                      <td>{reparacion.numeroOrden}</td>
                      <td>{reparacion.clienteNombre}</td>
                      <td>{reparacion.bicicletaResumen}</td>
                      <td>{etiquetaTipo(reparacion.tipo)}</td>
                      <td>
                        <InsigniaEstado estado={reparacion.estado} />
                      </td>
                      <td>{reparacion.tecnicoNombre}</td>
                      <td>{formatoFecha(reparacion.fechaRecepcion)}</td>
                      <td>{formatoMoneda(reparacion.costoTotal)}</td>
                      <td>
                        <Link className="boton secundario pequeno" to={`/reparaciones/${reparacion.id}`}>
                          Ver detalle
                        </Link>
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
        <Modal titulo="Nueva orden de reparación" onCerrar={() => setMostrarFormulario(false)}>
          {errorEnvio && <AlertaError mensaje={errorEnvio.mensaje} detalles={errorEnvio.detalles} />}

          <form onSubmit={enviar} noValidate>
            <div className="formulario">
              <div className="campo">
                <label htmlFor="bicicleta">Bicicleta</label>
                <select
                  id="bicicleta"
                  value={formulario.bicicletaId}
                  onChange={(evento) => cambiarCampo('bicicletaId', evento.target.value)}
                >
                  <option value="">Seleccione…</option>
                  {bicicletas?.map((bicicleta) => (
                    <option key={bicicleta.id} value={bicicleta.id}>
                      {bicicleta.resumen} — {bicicleta.clienteNombre}
                    </option>
                  ))}
                </select>
                {erroresCampo.bicicletaId && (
                  <span className="error-campo">{erroresCampo.bicicletaId}</span>
                )}
              </div>

              <div className="campo">
                <label htmlFor="tecnico">Técnico (activos)</label>
                <select
                  id="tecnico"
                  value={formulario.tecnicoId}
                  onChange={(evento) => cambiarCampo('tecnicoId', evento.target.value)}
                >
                  <option value="">Seleccione…</option>
                  {tecnicosActivos.map((tecnico) => (
                    <option key={tecnico.id} value={tecnico.id}>
                      {tecnico.nombreCompleto} ({tecnico.especialidad})
                    </option>
                  ))}
                </select>
                {erroresCampo.tecnicoId && (
                  <span className="error-campo">{erroresCampo.tecnicoId}</span>
                )}
              </div>

              <div className="campo">
                <label htmlFor="tipo">Tipo de reparación</label>
                <select
                  id="tipo"
                  value={formulario.tipo}
                  onChange={(evento) => cambiarCampo('tipo', evento.target.value as TipoReparacion)}
                >
                  {TIPOS.map((tipo) => (
                    <option key={tipo} value={tipo}>
                      {etiquetaTipo(tipo)}
                    </option>
                  ))}
                </select>
              </div>

              <div className="campo">
                <label htmlFor="manoDeObra">Mano de obra (RD$)</label>
                <input
                  id="manoDeObra"
                  type="number"
                  min={0}
                  step="0.01"
                  value={formulario.manoDeObra}
                  onChange={(evento) => cambiarCampo('manoDeObra', evento.target.value)}
                />
                {erroresCampo.manoDeObra && (
                  <span className="error-campo">{erroresCampo.manoDeObra}</span>
                )}
              </div>

              <div className="campo">
                <label htmlFor="costoPiezas">Costo de piezas (RD$)</label>
                <input
                  id="costoPiezas"
                  type="number"
                  min={0}
                  step="0.01"
                  value={formulario.costoPiezas}
                  onChange={(evento) => cambiarCampo('costoPiezas', evento.target.value)}
                />
                {erroresCampo.costoPiezas && (
                  <span className="error-campo">{erroresCampo.costoPiezas}</span>
                )}
              </div>

              {esPreventiva ? (
                <>
                  <div className="campo">
                    <label htmlFor="revision">¿Incluye revisión completa?</label>
                    <select
                      id="revision"
                      value={formulario.revisionCompleta ? 'si' : 'no'}
                      onChange={(evento) =>
                        cambiarCampo('revisionCompleta', evento.target.value === 'si')
                      }
                    >
                      <option value="si">Sí</option>
                      <option value="no">No</option>
                    </select>
                  </div>
                  <div className="campo">
                    <label htmlFor="proximo">Próximo mantenimiento</label>
                    <input
                      id="proximo"
                      type="date"
                      value={formulario.proximoMantenimiento}
                      onChange={(evento) => cambiarCampo('proximoMantenimiento', evento.target.value)}
                    />
                  </div>
                </>
              ) : (
                <>
                  <div className="campo">
                    <label htmlFor="garantia">¿Es garantía?</label>
                    <select
                      id="garantia"
                      value={formulario.esGarantia ? 'si' : 'no'}
                      onChange={(evento) => cambiarCampo('esGarantia', evento.target.value === 'si')}
                    >
                      <option value="no">No</option>
                      <option value="si">Sí</option>
                    </select>
                  </div>
                  <div className="campo">
                    <label htmlFor="severidad">Severidad del daño</label>
                    <select
                      id="severidad"
                      value={formulario.severidad}
                      onChange={(evento) =>
                        cambiarCampo('severidad', evento.target.value as SeveridadDanio)
                      }
                    >
                      {SEVERIDADES.map((severidad) => (
                        <option key={severidad} value={severidad}>
                          {severidad}
                        </option>
                      ))}
                    </select>
                  </div>
                </>
              )}
            </div>

            <div className="acciones-formulario">
              <button type="submit" className="boton" disabled={guardando}>
                {guardando ? 'Creando…' : 'Crear orden'}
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
