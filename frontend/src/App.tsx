import { BrowserRouter, Link, Route, Routes } from 'react-router-dom';
import { Layout } from './componentes/Layout';
import { Dashboard } from './paginas/Dashboard';
import { Clientes } from './paginas/Clientes';
import { Bicicletas } from './paginas/Bicicletas';
import { Tecnicos } from './paginas/Tecnicos';
import { Reparaciones } from './paginas/Reparaciones';
import { ReparacionDetalle } from './paginas/ReparacionDetalle';

/** Página mostrada cuando la ruta no existe. */
function NoEncontrado() {
  return (
    <div className="tarjeta">
      <h1>Página no encontrada</h1>
      <p className="subtexto">La dirección solicitada no existe en el sistema.</p>
      <Link className="boton" to="/">
        Ir al dashboard
      </Link>
    </div>
  );
}

/** Rutas de la aplicación (cada pantalla consume la API REST). */
export function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route element={<Layout />}>
          <Route index element={<Dashboard />} />
          <Route path="clientes" element={<Clientes />} />
          <Route path="bicicletas" element={<Bicicletas />} />
          <Route path="tecnicos" element={<Tecnicos />} />
          <Route path="reparaciones" element={<Reparaciones />} />
          <Route path="reparaciones/:id" element={<ReparacionDetalle />} />
          <Route path="*" element={<NoEncontrado />} />
        </Route>
      </Routes>
    </BrowserRouter>
  );
}
