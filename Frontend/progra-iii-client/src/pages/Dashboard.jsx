import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { estudiantesAPI, cursosAPI, tareasAPI, entregasAPI, cumplimientoAPI } from '../services/api';
import { StatCard, LoadingSpinner, RiesgoBadge } from '../components/UI';

export default function Dashboard() {
  const [stats, setStats]     = useState(null);
  const [riesgo, setRiesgo]   = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    Promise.all([
      estudiantesAPI.getAll(),
      cursosAPI.getAll(),
      tareasAPI.getAll(),
      entregasAPI.getAll(),
      cumplimientoAPI.getRiesgo(1),
    ]).then(([est, cur, tar, ent, risk]) => {
      setStats({
        estudiantes: est.data.length,
        cursos:      cur.data.length,
        tareas:      tar.data.length,
        entregas:    ent.data.length,
      });
      setRiesgo(risk.data);
    }).finally(() => setLoading(false));
  }, []);

  if (loading) return <LoadingSpinner text="Cargando dashboard..." />;

  const aprobadas  = 0; // se calcularía de entregas
  const moduloCards = [
    {
      to:    '/notas',
      icon:  '🧮',
      title: 'Módulo 1 – Cálculo de Nota',
      desc:  'Penalizaciones por atraso, nota original vs nota final y gestión de estados de entrega.',
      color: 'var(--accent-primary)',
    },
    {
      to:    '/cumplimiento',
      icon:  '📊',
      title: 'Módulo 2 – Cumplimiento Académico',
      desc:  'Avance individual, ranking grupal y alertas automáticas para estudiantes en riesgo.',
      color: 'var(--blue)',
    },
    {
      to:    '/reenvios',
      icon:  '🔄',
      title: 'Módulo 3 – Control de Reenvíos',
      desc:  'Validación de reenvíos, penalización dinámica por intentos e historial de trazabilidad.',
      color: 'var(--purple)',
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

      {/* ESTUDIANTES EN RIESGO */}
      {riesgo.length > 0 && (
        <div className="card">
          <div className="card-title">🚨 Estudiantes en Riesgo – Programación III</div>
          <div className="table-wrapper">
            <table>
              <thead>
                <tr>
                  <th>Estudiante</th>
                  <th>Avance</th>
                  <th>Tareas Entregadas</th>
                  <th>Nota Promedio</th>
                  <th>Nivel</th>
                </tr>
              </thead>
              <tbody>
                {riesgo.map((r) => (
                  <tr key={r.estudianteId}>
                    <td style={{ fontWeight: 600, color:'var(--text-primary)' }}>{r.nombreEstudiante}</td>
                    <td>{r.porcentajeAvance}%</td>
                    <td>{r.tareasEntregadas}/{r.totalTareas}</td>
                    <td>{r.notaPromedio.toFixed(1)}</td>
                    <td><RiesgoBadge nivel={r.nivelRiesgo} /></td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      )}
    </div>
  );
}
