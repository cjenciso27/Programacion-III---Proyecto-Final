import { useState, useEffect } from 'react';
import { cumplimientoAPI, cursosAPI, estudiantesAPI } from '../services/api';
import { LoadingSpinner, ProgressBar } from '../components/UI';

export default function CumplimientoAcademico() {
  const [cursos,      setCursos]      = useState([]);
  const [estudiantes, setEstudiantes] = useState([]);

  const [form, setForm] = useState({
    estudianteId: '',
    cursoId:      '',
    fecha:        new Date().toISOString().slice(0, 10),
  });

  const [avanceInd, setAvanceInd] = useState(null);
  const [loading,   setLoading]   = useState(false);

  useEffect(() => {
    Promise.all([cursosAPI.getAll(), estudiantesAPI.getAll()]).then(([c, e]) => {
      setCursos(c.data);
      setEstudiantes(e.data);
      if (c.data.length > 0) setForm(f => ({ ...f, cursoId: String(c.data[0].id) }));
    });
  }, []);

  const handleRegistrar = async (e) => {
    e.preventDefault();
    if (!form.estudianteId || !form.cursoId) return;
    setLoading(true);
    setAvanceInd(null);
    try {
      const ind = await cumplimientoAPI.getAvanceIndividual(form.estudianteId, form.cursoId);
      setAvanceInd(ind.data);
    } catch {
      // sin datos
    } finally {
      setLoading(false);
    }
  };

  const handleLimpiar = () => {
    setForm({ estudianteId: '', cursoId: cursos[0]?.id ? String(cursos[0].id) : '', fecha: new Date().toISOString().slice(0, 10) });
    setAvanceInd(null);
  };

  return (
    <div>
      <div className="page-header">
        <h2>📊 Módulo 2 – Evaluación de Cumplimiento Académico</h2>
        <p>Calcule el porcentaje de avance de un estudiante en un curso (tareas entregadas vs. total).</p>
      </div>

      <div className="grid-2" style={{ gap: 24, alignItems: 'start' }}>

        {/* ── FORMULARIO ── */}
        <div className="card">
          <div className="card-title">📝 Registrar Evaluación</div>

          <form onSubmit={handleRegistrar}>
            <div className="form-group">
              <label className="form-label">Identificación del Estudiante</label>
              <select className="form-select" required
                value={form.estudianteId} onChange={e => setForm(f => ({ ...f, estudianteId: e.target.value }))}>
                <option value="">Seleccione un estudiante…</option>
                {estudiantes.map(e => (
                  <option key={e.id} value={e.id}>{e.nombre} — {e.email}</option>
                ))}
              </select>
            </div>

            <div className="form-group">
              <label className="form-label">Curso</label>
              <select className="form-select" required
                value={form.cursoId} onChange={e => setForm(f => ({ ...f, cursoId: e.target.value }))}>
                <option value="">Seleccione un curso…</option>
                {cursos.map(c => <option key={c.id} value={c.id}>{c.nombre}</option>)}
              </select>
            </div>

            <div className="form-group">
              <label className="form-label">Fecha de Evaluación</label>
              <input className="form-input" type="date" required
                value={form.fecha} onChange={e => setForm(f => ({ ...f, fecha: e.target.value }))} />
            </div>

            <div style={{ display: 'flex', gap: 10, marginTop: 8 }}>
              <button type="submit" className="btn btn-primary" style={{ flex: 1 }}
                disabled={!form.estudianteId || !form.cursoId}>
                📈 Registrar Evaluación
              </button>
              <button type="button" className="btn btn-secondary" onClick={handleLimpiar}>
                🔄 Limpiar
              </button>
            </div>
          </form>
        </div>

        {/* ── RESULTADO INDIVIDUAL ── */}
        <div>
          {loading && <LoadingSpinner text="Calculando avance…" />}

          {!loading && avanceInd && (
            <div className="card" style={{
              border: '1px solid var(--border-accent)',
              background: 'rgba(59,130,246,0.05)',
            }}>
              <div style={{ marginBottom: 16 }}>
                <div style={{ fontWeight: 700, fontSize: '1.05rem' }}>{avanceInd.nombreEstudiante}</div>
                <div className="text-sm text-muted">{avanceInd.nombreCurso} · {form.fecha}</div>
              </div>

              <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr 1fr', gap: 10, marginBottom: 16 }}>
                <div style={{ textAlign: 'center', padding: 12, background: 'var(--bg-card-hover)', borderRadius: 'var(--radius-sm)' }}>
                  <div style={{ fontSize: '1.5rem', fontWeight: 800 }}>{avanceInd.porcentajeCumplimiento === -1 ? 'N/A' : `${avanceInd.porcentajeCumplimiento}%`}</div>
                  <div className="text-xs text-muted">Cumplimiento</div>
                </div>
                <div style={{ textAlign: 'center', padding: 12, background: 'var(--bg-card-hover)', borderRadius: 'var(--radius-sm)' }}>
                  <div style={{ fontSize: '1.5rem', fontWeight: 800 }}>{avanceInd.porcentajeProgreso === -1 ? 'N/A' : `${avanceInd.porcentajeProgreso}%`}</div>
                  <div className="text-xs text-muted">Progreso Global</div>
                </div>
                <div style={{ textAlign: 'center', padding: 12, background: 'var(--bg-card-hover)', borderRadius: 'var(--radius-sm)' }}>
                  <div style={{ fontSize: '1.5rem', fontWeight: 800,
                    color: avanceInd.notaPromedio >= 70 ? 'var(--green)' : 'var(--red)' }}>
                    {avanceInd.notaPromedio.toFixed(1)}
                  </div>
                  <div className="text-xs text-muted">Nota prom.</div>
                </div>
              </div>

              <div style={{ marginBottom: 16 }}>
                <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: 4, fontSize: '0.85rem' }}>
                  <span style={{ fontWeight: 600 }}>Cumplimiento (Tareas entregadas vs asignadas: {avanceInd.tareasEntregadas}/{avanceInd.totalTareasAsignadas})</span>
                </div>
                {avanceInd.porcentajeCumplimiento === -1 ? (
                  <div style={{ color: 'var(--text-muted)', fontStyle: 'italic', fontSize: '0.8rem' }}>No hay tareas asignadas aún.</div>
                ) : (
                  <ProgressBar value={avanceInd.porcentajeCumplimiento} />
                )}
              </div>

              <div style={{ marginBottom: 16 }}>
                <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: 4, fontSize: '0.85rem' }}>
                  <span style={{ fontWeight: 600 }}>Progreso del Curso (Tareas entregadas vs proyectadas: {avanceInd.tareasEntregadas}/{avanceInd.totalTareasProyectadas})</span>
                </div>
                {avanceInd.porcentajeProgreso === -1 ? (
                  <div style={{ color: 'var(--text-muted)', fontStyle: 'italic', fontSize: '0.8rem' }}>Total de tareas no proyectado.</div>
                ) : (
                  <ProgressBar value={avanceInd.porcentajeProgreso} color="var(--blue)" />
                )}
              </div>

              {avanceInd.detalleEntregas.length > 0 && (
                <div style={{ marginTop: 14 }}>
                  <div className="text-xs text-muted mb-8" style={{ textTransform: 'uppercase', letterSpacing: '0.06em' }}>
                    Detalle por tarea
                  </div>
                  {avanceInd.detalleEntregas.map((d, i) => (
                    <div key={i} style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center',
                      padding: '7px 0', borderBottom: '1px solid var(--border)', fontSize: '0.83rem' }}>
                      <span style={{ color: 'var(--text-secondary)' }}>{d.tituloTarea}</span>
                      <div style={{ display: 'flex', gap: 8, alignItems: 'center' }}>
                        <span style={{ fontWeight: 700 }}>{d.puntaje}</span>
                        <span className={`badge badge-${d.estado?.toLowerCase()}`}>{d.estado}</span>
                      </div>
                    </div>
                  ))}
                </div>
              )}
            </div>
          )}

          {!loading && !avanceInd && (
            <div className="card" style={{ textAlign: 'center', padding: 40, color: 'var(--text-muted)' }}>
              <div style={{ fontSize: '3rem', marginBottom: 12 }}>📊</div>
              <p>Complete el formulario y presione<br /><strong>Registrar Evaluación</strong></p>
            </div>
          )}
        </div>
      </div>
    </div>
  );
}
