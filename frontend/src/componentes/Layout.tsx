import { NavLink, Outlet } from 'react-router-dom';

const ENLACES = [
  { a: '/', texto: 'Dashboard', fin: true },
  { a: '/clientes', texto: 'Clientes', fin: false },
  { a: '/bicicletas', texto: 'Bicicletas', fin: false },
  { a: '/tecnicos', texto: 'Técnicos', fin: false },
  { a: '/reparaciones', texto: 'Reparaciones', fin: false },
];

/** Estructura general de la aplicación: barra lateral de navegación + contenido. */
export function Layout() {
  return (
    <div className="app">
      <aside className="barra-lateral">
        <div className="marca">
          Taller de Bicicletas
          <span>Sistema de control</span>
        </div>
        <nav className="navegacion">
          {ENLACES.map((enlace) => (
            <NavLink
              key={enlace.a}
              to={enlace.a}
              end={enlace.fin}
              className={({ isActive }) => (isActive ? 'activo' : '')}
            >
              {enlace.texto}
            </NavLink>
          ))}
        </nav>
      </aside>

      <main className="contenido">
        <Outlet />
      </main>
    </div>
  );
}
