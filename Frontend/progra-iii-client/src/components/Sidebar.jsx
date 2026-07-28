import { useState, useEffect } from 'react';
import { NavLink, useLocation } from 'react-router-dom';

const NAV_ITEMS = [
  { section: 'General', items: [
    { to: '/',             icon: '🏠', label: 'Dashboard' },
    { to: '/estudiantes',  icon: '👥', label: 'Estudiantes' },
    { to: '/cursos',       icon: '📚', label: 'Cursos y Tareas' },
    { to: '/entregas',     icon: '📋', label: 'Entregas' },
  ]},
  { section: 'Módulos', items: [
    { to: '/notas',        icon: '🧮', label: 'Módulo 1 – Cálculo de Nota' },
    { to: '/cumplimiento', icon: '📊', label: 'Módulo 2 – Cumplimiento' },
    { to: '/reenvios',     icon: '🔄', label: 'Módulo 3 – Reenvíos' },
  ]},
];

export default function Sidebar() {
  const [open, setOpen] = useState(false);
  const location = useLocation();

  // Cierra el sidebar al cambiar de ruta (móvil)
  useEffect(() => { setOpen(false); }, [location]);

  // Bloquea el scroll del body cuando el sidebar está abierto en móvil
  useEffect(() => {
    document.body.style.overflow = open ? 'hidden' : '';
    return () => { document.body.style.overflow = ''; };
  }, [open]);

  return (
    <>
      {/* ── TOPBAR MÓVIL ─────────────────────────────────────── */}
      <div className="mobile-topbar">
        <button
          id="hamburger-btn"
          className={`hamburger-btn${open ? ' open' : ''}`}
          onClick={() => setOpen(!open)}
          aria-label="Abrir menú"
        >
          <span /><span /><span />
        </button>
        <div className="mobile-logo">⚡ PrograIII</div>
        <div style={{ width: 40 }} /> {/* spacer para centrar logo */}
      </div>

      {/* ── OVERLAY (móvil) ──────────────────────────────────── */}
      {open && (
        <div
          className="sidebar-overlay"
          onClick={() => setOpen(false)}
          aria-hidden="true"
        />
      )}

      {/* ── SIDEBAR ──────────────────────────────────────────── */}
      <aside className={`sidebar${open ? ' sidebar--open' : ''}`}>
        <div className="sidebar-logo">
          <h1>⚡ PrograIII</h1>
          <p>Grupo 2 – Ing. Software</p>
        </div>

        <nav className="sidebar-nav">
          {NAV_ITEMS.map(({ section, items }) => (
            <div key={section}>
              <div className="nav-section-label">{section}</div>
              {items.map(({ to, icon, label }) => (
                <NavLink
                  key={to}
                  to={to}
                  end={to === '/'}
                  className={({ isActive }) => `nav-link${isActive ? ' active' : ''}`}
                >
                  <span className="nav-icon">{icon}</span>
                  {label}
                </NavLink>
              ))}
            </div>
          ))}
        </nav>

        <div style={{ padding:'16px 24px', borderTop:'1px solid var(--border)' }}>
          <p style={{ fontSize:'0.7rem', color:'var(--text-muted)', lineHeight: 1.6 }}>
            Charlie · Jorge · Jean · Jaime<br />
            Jostyn · Jose · Fabian
          </p>
        </div>
      </aside>
    </>
  );
}
