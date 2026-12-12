import { useState, type FormEvent } from 'react';
import { Link, useParams } from 'react-router-dom';
import { ErrorApi, reparacionesApi, tecnicosApi } from '../api/cliente';
import type { EstadoReparacion, Tecnico } from '../api/tipos';
import { AlertaError, Cargando, InsigniaEstado } from '../componentes/comunes';
import { mensajeDeError, useRecurso } from '../utils/hooks';
import {
  etiquetaEstado,
  etiquetaSeveridad,
  etiquetaTipo,
  formatoFecha,
  formatoFechaHora,
  formatoMoneda,
  estaCerrada,
  transicionesPermitidas,
} from '../utils/formato';
import { sinErrores } from '../utils/validacion';

/** Detalle de una orden: diagnóstico, costos, técnico y cambios de estado. */
export function ReparacionDetalle() {
  const { id } = useParams();
  const idNumerico = Number(id);

  const { datos, cargando, error, recargar } = useRecurso(
    () => reparacionesApi.obtener(idNumerico),
    [idNumerico],
  );
  const { datos: tecnicos } = useRecurso<Tecnico[]>(() => tecnicosApi.listar());

  const [mensaje, setMensaje] = useState<string | null>(null);
  const [errorAccion, setErrorAccion] = useState<string | null>(null);
  const [procesando, setProcesando] = useState(false);

  // Diagnóstico
  const [descripcion, setDescripcion] = useState('');
  const [recomendaciones, setRecomendaciones] = useState('');
  const [costoEstimado, setCostoEstimado] = useState('0');

  // Costos
  const [manoDeObra, setManoDeObra] = useState('');
  const [costoPiezas, setCostoPiezas] = useState('');

  // Técnico y estado
  const [tecnicoId, setTecnicoId] = useState('');
  const [nuevoEstado, setNuevoEstado] = useState<EstadoReparacion | ''>('');

  // Descuento
  const [descuento, setDescuento] = useState('0');
  const [totalConDescuento, setTotalConDescuento] = useState<number | null>(null);

  function preparar() {
    setMensaje(null);
    setErrorAccion(null);
  }

  async function ejecutar(accion: () => Promise<void>, mensajeExito: string) {
    preparar();
    setProcesando(true);
    try {
      await accion();
      setMensaje(mensajeExito);
      recargar();
    } catch (fallo) {
      setErrorAccion(mensajeDeError(fallo));
    } finally {
      setProcesando(false);
    }
  }

  async function guardarDiagnostico(evento: FormEvent) {
    evento.preventDefault();
    const errores: Record<string, string> = {};
    if (descripcion.trim().length < 5) errores.descripcion = 'mínimo 5 caracteres';

    if (!sinErrores(errores)) {
      setErrorAccion(`Descripción inválida: ${errores.descripcion}.`);
      return;
    }

    await ejecutar(
      async () => {
        await reparacionesApi.registrarDiagnostico(idNumerico, {
          descripcion: descripcion.trim(),
          recomendaciones: recomendaciones.trim() || null,
          costoEstimado: Number(costoEstimado) || 0,
        });
        setDescripcion('');
        setRecomendaciones('');
        setCostoEstimado('0');
      },
      'Diagnóstico guardado correctamente.',
    );
  }

  async function guardarCostos(evento: FormEvent) {
    evento.preventDefault();
    await ejecutar(
      async () => {
        await reparacionesApi.actualizarCostos(idNumerico, {
          manoDeObra: Number(manoDeObra) || 0,
          costoPiezas: Number(costoPiezas) || 0,
        });
      },
      'Costos actualizados.',
    );
  }

  async function asignarTecnico(evento: FormEvent) {
    evento.preventDefault();
    if (!tecnicoId) {
      setErrorAccion('Seleccione un técnico.');
      return;
    }
    await ejecutar(
      async () => {
        await reparacionesApi.asignarTecnico(idNumerico, Number(tecnicoId));
      },
      'Técnico asignado.',
    );
  }

  async function cambiarEstado(evento: FormEvent) {
    evento.preventDefault();
    if (!nuevoEstado) {
      setErrorAccion('Seleccione el nuevo estado.');
      return;
    }
    await ejecutar(
      async () => {
        await reparacionesApi.cambiarEstado(idNumerico, nuevoEstado);
        setNuevoEstado('');
      },
      `Estado cambiado a "${etiquetaEstado(nuevoEstado)}".`,
    );
  }

  async function calcularConDescuento(evento: FormEvent) {
    evento.preventDefault();
    preparar();
    try {
      const porcentaje = Number(descuento) || 0;
      const resultado = await reparacionesApi.calcularCosto(idNumerico, porcentaje / 100);
      setTotalConDescuento(resultado.costoTotal);
    } catch (fallo) {
      if (fallo instanceof ErrorApi) setErrorAccion(fallo.message);
      else setErrorAccion(mensajeDeError(fallo));
    }
  }

  if (cargando) return <Cargando />;
  if (error) return <AlertaError mensaje={error} />;
  if (!datos) return null;

  const cerrada = estaCerrada(datos.estado);
  const opciones = transicionesPermitidas(datos.estado);
  const tecnicosActivos = tecnicos?.filter((tecnico) => tecnico.activo) ?? [];

  return (
    <>
      <header className="encabezado">
        <div>
          <h1>
            Orden {datos.numeroOrden} <InsigniaEstado estado={datos.estado} />
          </h1>
          <p>
            {etiquetaTipo(datos.tipo)} · Recibida el {formatoFechaHora(datos.fechaRecepcion)}
          </p>
        </div>
        <Link className="boton secundario" to="/reparaciones">
          Volver al listado
        </Link>
      </header>

      {mensaje && <div className="alerta alerta-info">{mensaje}</div>}
      {errorAccion && <AlertaError mensaje={errorAccion} />}

      <section className="tarjeta">
        <h2>Datos generales</h2>
        <div className="detalle-grid">
          <div className="detalle-item">
            <span className="etiqueta">Cliente</span>
            <span className="valor">{datos.clienteNombre}</span>
          </div>
          <div className="detalle-item">
            <span className="etiqueta">Bicicleta</span>
            <span className="valor">{datos.bicicletaResumen}</span>
          </div>
          <div className="detalle-item">
            <span className="etiqueta">Número de serie</span>
            <span className="valor">{datos.bicicletaNumeroSerie}</span>
          </div>
          <div className="detalle-item">
            <span className="etiqueta">Técnico</span>
            <span className="valor">
              {datos.tecnicoNombre} — {datos.tecnicoEspecialidad}
            </span>
          </div>
          <div className="detalle-item">
            <span className="etiqueta">Tipo</span>
            <span className="valor">{etiquetaTipo(datos.tipo)}</span>
          </div>
          <div className="detalle-item">
            <span className="etiqueta">Fecha de entrega</span>
            <span className="valor">{formatoFechaHora(datos.fechaEntrega)}</span>
          </div>
          {datos.tipo === 'Preventiva' && (
            <>
              <div className="detalle-item">
                <span className="etiqueta">Revisión completa</span>
                <span className="valor">{datos.revisionCompleta ? 'Sí' : 'No'}</span>
              </div>
              <div className="detalle-item">
                <span className="etiqueta">Próximo mantenimiento</span>
                <span className="valor">{formatoFecha(datos.proximoMantenimiento)}</span>
              </div>
            </>
          )}
          {datos.tipo === 'Correctiva' && (
            <>
              <div className="detalle-item">
                <span className="etiqueta">¿Es garantía?</span>
                <span className="valor">{datos.esGarantia ? 'Sí' : 'No'}</span>
              </div>
              <div className="detalle-item">
                <span className="etiqueta">Severidad</span>
                <span className="valor">
                  {datos.severidad ? etiquetaSeveridad(datos.severidad) : '—'}
                </span>
              </div>
            </>
          )}
        </div>

        <div className="detalle-grid" style={{ marginTop: '1.25rem' }}>
          <div className="detalle-item">
            <span className="etiqueta">Mano de obra</span>
            <span className="valor">{formatoMoneda(datos.manoDeObra)}</span>
          </div>
          <div className="detalle-item">
            <span className="etiqueta">Piezas</span>
            <span className="valor">{formatoMoneda(datos.costoPiezas)}</span>
          </div>
          <div className="detalle-item">
            <span className="etiqueta">Costo total</span>
            <span className="valor">{formatoMoneda(datos.costoTotal)}</span>
          </div>
        </div>
      </section>

      <section className="tarjeta">
        <h2>Diagnóstico</h2>
        {datos.diagnostico ? (
          <div className="detalle-grid">
            <div className="detalle-item">
              <span className="etiqueta">Descripción</span>
              <span className="valor">{datos.diagnostico.descripcion}</span>
            </div>
            <div className="detalle-item">
              <span className="etiqueta">Recomendaciones</span>
              <span className="valor">{datos.diagnostico.recomendaciones ?? '—'}</span>
            </div>
            <div className="detalle-item">
              <span className="etiqueta">Costo estimado</span>
              <span className="valor">{formatoMoneda(datos.diagnostico.costoEstimado)}</span>
            </div>
            <div className="detalle-item">
              <span className="etiqueta">Fecha</span>
              <span className="valor">{formatoFechaHora(datos.diagnostico.fechaDiagnostico)}</span>
            </div>
          </div>
        ) : (
          <p className="vacio">Esta orden aún no tiene diagnóstico registrado.</p>
        )}

        {!cerrada && (
          <form onSubmit={guardarDiagnostico} style={{ marginTop: '1rem' }}>
            <div className="formulario">
              <div className="campo ancho-completo">
                <label htmlFor="descripcion">
                  {datos.diagnostico ? 'Actualizar descripción' : 'Descripción del diagnóstico'}
                </label>
                <textarea
                  id="descripcion"
                  rows={3}
                  value={descripcion}
                  onChange={(evento) => setDescripcion(evento.target.value)}
                  placeholder="Detalle de la falla o el mantenimiento realizado…"
                />
              </div>
              <div className="campo ancho-completo">
                <label htmlFor="recomendaciones">Recomendaciones (opcional)</label>
                <textarea
                  id="recomendaciones"
                  rows={2}
                  value={recomendaciones}
                  onChange={(evento) => setRecomendaciones(evento.target.value)}
                />
              </div>
              <div className="campo">
                <label htmlFor="costoEstimado">Costo estimado (RD$)</label>
                <input
                  id="costoEstimado"
                  type="number"
                  min={0}
                  step="0.01"
                  value={costoEstimado}
                  onChange={(evento) => setCostoEstimado(evento.target.value)}
                />
              </div>
            </div>
            <div className="acciones-formulario">
              <button type="submit" className="boton" disabled={procesando}>
                {datos.diagnostico ? 'Actualizar diagnóstico' : 'Registrar diagnóstico'}
              </button>
            </div>
          </form>
        )}
      </section>

      <section className="tarjeta">
        <h2>Gestión de la orden</h2>

        <div className="formulario">
          <form onSubmit={cambiarEstado} className="campo">
            <label htmlFor="estado">Cambiar estado</label>
            <select
              id="estado"
              value={nuevoEstado}
              onChange={(evento) => setNuevoEstado(evento.target.value as EstadoReparacion)}
              disabled={opciones.length === 0}
            >
              <option value="">
                {opciones.length === 0 ? 'Sin transiciones disponibles' : 'Seleccione…'}
              </option>
              {opciones.map((estado) => (
                <option key={estado} value={estado}>
                  {etiquetaEstado(estado)}
                </option>
              ))}
            </select>
            <div className="acciones-formulario">
              <button type="submit" className="boton" disabled={procesando || opciones.length === 0}>
                Aplicar
              </button>
            </div>
          </form>

          <form onSubmit={guardarCostos} className="campo">
            <label htmlFor="manoDeObra">Mano de obra (RD$)</label>
            <input
              id="manoDeObra"
              type="number"
              min={0}
              step="0.01"
              value={manoDeObra}
              onChange={(evento) => setManoDeObra(evento.target.value)}
              placeholder={String(datos.manoDeObra)}
              disabled={cerrada}
            />
            <label htmlFor="costoPiezas">Piezas (RD$)</label>
            <input
              id="costoPiezas"
              type="number"
              min={0}
              step="0.01"
              value={costoPiezas}
              onChange={(evento) => setCostoPiezas(evento.target.value)}
              placeholder={String(datos.costoPiezas)}
              disabled={cerrada}
            />
            <div className="acciones-formulario">
              <button type="submit" className="boton secundario" disabled={procesando || cerrada}>
                Actualizar costos
              </button>
            </div>
          </form>

          <form onSubmit={asignarTecnico} className="campo">
            <label htmlFor="tecnico">Reasignar técnico</label>
            <select
              id="tecnico"
              value={tecnicoId}
              onChange={(evento) => setTecnicoId(evento.target.value)}
              disabled={cerrada}
            >
              <option value="">Seleccione…</option>
              {tecnicosActivos.map((tecnico) => (
                <option key={tecnico.id} value={tecnico.id}>
                  {tecnico.nombreCompleto} ({tecnico.especialidad})
                </option>
              ))}
            </select>
            <div className="acciones-formulario">
              <button type="submit" className="boton secundario" disabled={procesando || cerrada}>
                Asignar
              </button>
            </div>
          </form>

          <form onSubmit={calcularConDescuento} className="campo">
            <label htmlFor="descuento">Descuento (%)</label>
            <input
              id="descuento"
              type="number"
              min={0}
              max={100}
              step="1"
              value={descuento}
              onChange={(evento) => setDescuento(evento.target.value)}
            />
            <div className="acciones-formulario">
              <button type="submit" className="boton secundario" disabled={procesando}>
                Calcular total
              </button>
            </div>
            {totalConDescuento !== null && (
              <p className="subtexto">Total con descuento: {formatoMoneda(totalConDescuento)}</p>
            )}
          </form>
        </div>
      </section>
    </>
  );
}
