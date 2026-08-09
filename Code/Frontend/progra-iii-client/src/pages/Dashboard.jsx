import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { estudiantesAPI, cursosAPI, tareasAPI, entregasAPI } from '../services/api';
import { StatCard, LoadingSpinner } from '../components/UI';

export default function Dashboard() {
  const [stats, setStats]     = useState(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    Promise.all([
      estudiantesAPI.getAll(),
      cursosAPI.getAll(),
      tareasAPI.getAll(),
      entregasAPI.getAll(),
    ]).then(([est, cur, tar, ent]) => {
      setStats({
        estudiantes: est.data.length,
        cursos:      cur.data.length,
        tareas:      tar.data.length,
        entregas:    ent.data.length,
      });
    }).finally(() => setLoading(false));
  }, []);

  if (loading) return <LoadingSpinner text="Cargando dashboard..." />;
  if (!stats) return (
    <div className="card" style={{ textAlign: 'center', padding: 40, marginTop: 40 }}>
      <div style={{ fontSize: '3rem', marginBottom: 12 }}>🔌</div>
      <h3 style={{ color: 'var(--red)' }}>No se pudo conectar con el Backend</h3>
      <p style={{ color: 'var(--text-muted)', marginTop: 10 }}>
        Asegúrese de que el proyecto <strong>PrograIII.API</strong> esté corriendo en Visual Studio (Presione F5).<br/>
        El frontend intentó conectarse a <code>http://localhost:5000</code> pero falló.
      </p>
    </div>
  );

  const moduloCards = [
    {
      to:    '/notas',
      icon:  '🧮',
      title: 'Módulo 1 – Cálculo de Nota',
      desc:  'Penalizaciones por rango de atraso (10%, 20%, 40%) sobre la nota original.',
      color: 'var(--accent-primary)',
    },
    {
      to:    '/cumplimiento',
      icon:  '📊',
      title: 'Módulo 2 – Cumplimiento Académico',
      desc:  'Porcentaje de avance individual: tareas entregadas vs total de tareas del curso.',
      color: 'var(--blue)',
    },
  ];

  return (
    <div>
      <div className="page-header">
        <h2>🏠 Dashboard</h2>
        <p>Resumen general del Sistema de Gestión Académica – Programación III</p>
      </div>

      {/* STATS */}
      <div className="stat-grid">
        <StatCard icon="👥" value={stats.estudiantes} label="Estudiantes Registrados"
          gradient="linear-gradient(90deg, var(--accent-primary), var(--blue))" />
        <StatCard icon="📚" value={stats.cursos} label="Cursos Activos"
          gradient="linear-gradient(90deg, var(--blue), var(--cyan))" />
        <StatCard icon="📋" value={stats.tareas} label="Tareas Publicadas"
          gradient="linear-gradient(90deg, var(--purple), var(--accent-primary))" />
        <StatCard icon="📬" value={stats.entregas} label="Entregas Registradas"
          gradient="linear-gradient(90deg, var(--green), var(--cyan))" />
      </div>

      {/* MÓDULOS */}
      <div className="card-title" style={{ marginBottom: 16 }}>🚀 Módulos del Sistema</div>
      <div className="grid-3" style={{ marginBottom: 28 }}>
        {moduloCards.map(({ to, icon, title, desc, color }) => (
          <Link key={to} to={to} style={{ textDecoration: 'none' }}>
            <div className="card" style={{ height: '100%', cursor: 'pointer' }}>
              <div style={{ fontSize:'2rem', marginBottom: 12 }}>{icon}</div>
              <h3 style={{ fontSize:'0.95rem', fontWeight:700, color, marginBottom: 8 }}>{title}</h3>
              <p style={{ fontSize:'0.82rem', color:'var(--text-secondary)', lineHeight:1.6 }}>{desc}</p>
              <div style={{ marginTop: 16, fontSize:'0.8rem', color, fontWeight: 600 }}>
                Ver módulo →
              </div>
            </div>
          </Link>
        ))}
      </div>
    </div>
  );
}
