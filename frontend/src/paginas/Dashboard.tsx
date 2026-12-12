import { Link } from 'react-router-dom';
import { dashboardApi } from '../api/cliente';
import { AlertaError, Cargando, InsigniaEstado } from '../componentes/comunes';
import { useRecurso } from '../utils/hooks';
import { etiquetaTipo, formatoFecha, formatoMoneda } from '../utils/formato';
import type { Reparacion } from '../api/tipos';

function nombreMes(anio: number, mes: number): string {
  const texto = new Date(anio, mes - 1, 1).toLocaleDateString('es-DO', {
    month: 'long',
    year: 'numeric',
  });
  return texto.charAt(0).toUpperCase() + texto.slice(1);
}

function TablaResumen({ titulo, filas }: { titulo: string; filas: Reparacion[] }) {
  return (
    <section className="tarjeta">
      <div className="encabezado-seccion">
        <h2>{titulo}</h2>
        <span className="subtexto">{filas.length} orden(es)</span>
      </div>
      {filas.length === 0 ? (
        <p className="vacio">No hay órdenes en este grupo.</p>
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
                <th>Recibida</th>
                <th>Total</th>
                <th></th>
              </tr>
            </thead>
            <tbody>
              {filas.map((reparacion) => (
                <tr key={reparacion.id}>
                  <td>{reparacion.numeroOrden}</td>
                  <td>{reparacion.clienteNombre}</td>
                  <td>{reparacion.bicicletaResumen}</td>
                  <td>{etiquetaTipo(reparacion.tipo)}</td>
                  <td>
                    <InsigniaEstado estado={reparacion.estado} />
                  </td>
                  <td>{formatoFecha(reparacion.fechaRecepcion)}</td>
                  <td>{formatoMoneda(reparacion.costoTotal)}</td>
                  <td>
                    <Link className="boton secundario pequeno" to={`/reparaciones/${reparacion.id}`}>
                      Ver
                    </Link>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </section>
  );
}

/** Pantalla principal con los indicadores del taller (RF-21 a RF-23). */
export function Dashboard() {
  const { datos, cargando, error, recargar } = useRecurso(() => dashboardApi.obtener());

  return (
    <>
      <header className="encabezado">
        <div>
          <h1>Dashboard</h1>
          <p>Resumen general del taller.</p>
        </div>
        <button type="button" className="boton secundario" onClick={recargar} disabled={cargando}>
          Actualizar
        </button>
      </header>

      {error && <AlertaError mensaje={error} />}
      {cargando && <Cargando />}

      {datos && (
        <>
          <div className="indicadores">
            <div className="indicador">
              <div className="titulo">Reparaciones activas</div>
              <div className="valor">{datos.reparacionesActivas}</div>
            </div>
            <div className="indicador">
              <div className="titulo">Listas para entregar</div>
              <div className="valor">{datos.listasParaEntregar}</div>
            </div>
            <div className="indicador">
              <div className="titulo">Ingresos del mes</div>
              <div className="valor pequeno">{formatoMoneda(datos.ingresosDelMes)}</div>
              <div className="subtexto">{nombreMes(datos.anio, datos.mes)}</div>
            </div>
          </div>

          <TablaResumen titulo="Reparaciones activas" filas={datos.reparacionesActivasDetalle} />
          <TablaResumen titulo="Listas para entregar" filas={datos.listasParaEntregarDetalle} />
        </>
      )}
    </>
  );
}
