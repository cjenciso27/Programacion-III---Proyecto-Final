import { useState, useEffect } from 'react';
import { cumplimientoAPI, cursosAPI, estudiantesAPI } from '../services/api';
import { LoadingSpinner, RiesgoBadge, ProgressBar } from '../components/UI';

export default function CumplimientoAcademico() {
  const [cursos,      setCursos]      = useState([]);
  const [estudiantes, setEstudiantes] = useState([]);

  // Formulario (Lab1: idEstudiante, nombre, curso, fecha de evaluación)
  const [form, setForm] = useState({
    estudianteId: '',
    cursoId:      '',
    fecha:        new Date().toISOString().slice(0, 10),
  });

  const [avanceInd,  setAvanceInd]  = useState(null);
  const [ranking,    setRanking]    = useState([]);
  const [enRiesgo,   setEnRiesgo]   = useState([]);
  const [loading,    setLoading]    = useState(false);
  const [vistaTabla, setVistaTabla] = useState(false); // false=individual, true=tabla seguimiento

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

    const [ind, rank, risk] = await Promise.all([
      cumplimientoAPI.getAvanceIndividual(form.estudianteId, form.cursoId),
      cumplimientoAPI.getComparativa(form.cursoId),
      cumplimientoAPI.getRiesgo(form.cursoId),
    ]);

    setAvanceInd(ind.data);
    setRanking(rank.data);
    setEnRiesgo(risk.data);
    setLoading(false);
    setVistaTabla(false);
  };

  const handleLimpiar = () => {
    setForm({ estudianteId:'', cursoId: cursos[0]?.id ? String(cursos[0].id) : '', fecha: new Date().toISOString().slice(0,10) });
    setAvanceInd(null);
    setRanking([]);
    setEnRiesgo([]);
    setVistaTabla(false);
  };

  const cursoBuscado = cursos.find(c => String(c.id) === form.cursoId);

  const RankBadge = ({ pos }) => {
    const cls = pos === 1 ? 'rank-1' : pos === 2 ? 'rank-2' : pos === 3 ? 'rank-3' : 'rank-n';
    return <span className={`rank-badge ${cls}`}>{pos}</span>;
  };

  return (
    <div>
      <div className="page-header">
        <h2>📊 Módulo 2 – Evaluación de Cumplimiento Académico</h2>
        <p>Calcule el avance académico por estudiante y compare el desempeño del grupo.</p>
      </div>

      <div className="grid-2" style={{ gap: 24, alignItems: 'start' }}>

        {/* ── FORMULARIO (Lab1: idEstudiante, nombre, curso, fecha) ── */}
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

            <div style={{ display:'flex', gap: 10, marginTop: 8 }}>
              <button type="submit" className="btn btn-primary" style={{ flex: 1 }}
                disabled={!form.estudianteId || !form.cursoId}>
                📈 Registrar Evaluación
              </button>
              <button type="button" className="btn btn-secondary" onClick={handleLimpiar}>
                🔄 Limpiar Datos
              </button>
            </div>
          </form>

          {/* Métricas del curso (después de registrar) */}
          {ranking.length > 0 && (
            <div style={{ marginTop: 20, paddingTop: 20, borderTop: '1px solid var(--border)' }}>
              <div className="text-xs text-muted mb-8" style={{ textTransform:'uppercase', letterSpacing:'0.06em' }}>
                Resumen del Curso
              </div>
              <div style={{ display:'grid', gridTemplateColumns:'1fr 1fr', gap: 8 }}>
                {[
                  { icon:'👥', val: ranking.length,                                            label:'Estudiantes' },
                  { icon:'✅', val: ranking.filter(r => r.nivelRiesgo === 'Seguro').length,     label:'En buen rendimiento' },
                  { icon:'🔶', val: ranking.filter(r => r.nivelRiesgo === 'Advertencia').length, label:'En advertencia' },
                  { icon:'🚨', val: enRiesgo.length,                                            label:'En riesgo' },
                ].map(({ icon, val, label }) => (
                  <div key={label} style={{ textAlign:'center', padding:'10px 8px',
                    background:'var(--bg-card-hover)', borderRadius:'var(--radius-sm)' }}>
                    <div style={{ fontSize:'1.2rem' }}>{icon}</div>
                    <div style={{ fontWeight:800, fontSize:'1.2rem' }}>{val}</div>
                    <div style={{ fontSize:'0.7rem', color:'var(--text-muted)' }}>{label}</div>
                  </div>
                ))}
              </div>
            </div>
          )}
        </div>

        {/* ── PANEL DE RESULTADO INDIVIDUAL ───────────────────── */}
        <div>
          {loading && <LoadingSpinner text="Calculando avance…" />}

          {!loading && avanceInd && (
            <div className="card" style={{
              border:'1px solid var(--border-accent)',
              background:'rgba(59,130,246,0.05)',
            }}>
              <div style={{ display:'flex', justifyContent:'space-between', alignItems:'flex-start', marginBottom: 16 }}>
                <div>
                  <div style={{ fontWeight:700, fontSize:'1.05rem' }}>{avanceInd.nombreEstudiante}</div>
                  <div className="text-sm text-muted">{avanceInd.nombreCurso} · {form.fecha}</div>
                </div>
                <RiesgoBadge nivel={avanceInd.nivelRiesgo} />
              </div>

              <div style={{ display:'grid', gridTemplateColumns:'1fr 1fr 1fr', gap: 10, marginBottom: 16 }}>
                <div style={{ textAlign:'center', padding:12, background:'var(--bg-card-hover)', borderRadius:'var(--radius-sm)' }}>
                  <div style={{ fontSize:'1.5rem', fontWeight:800 }}>{avanceInd.porcentajeAvance}%</div>
                  <div className="text-xs text-muted">Avance</div>
                </div>
                <div style={{ textAlign:'center', padding:12, background:'var(--bg-card-hover)', borderRadius:'var(--radius-sm)' }}>
                  <div style={{ fontSize:'1.5rem', fontWeight:800 }}>{avanceInd.tareasEntregadas}/{avanceInd.totalTareas}</div>
                  <div className="text-xs text-muted">Tareas</div>
                </div>
                <div style={{ textAlign:'center', padding:12, background:'var(--bg-card-hover)', borderRadius:'var(--radius-sm)' }}>
                  <div style={{ fontSize:'1.5rem', fontWeight:800,
                    color: avanceInd.notaPromedio >= 70 ? 'var(--green)' : 'var(--red)' }}>
                    {avanceInd.notaPromedio.toFixed(1)}
                  </div>
                  <div className="text-xs text-muted">Nota prom.</div>
                </div>
              </div>

              <ProgressBar value={avanceInd.porcentajeAvance} />

              {avanceInd.detalleEntregas.length > 0 && (
                <div style={{ marginTop: 14 }}>
                  <div className="text-xs text-muted mb-8" style={{ textTransform:'uppercase', letterSpacing:'0.06em' }}>
                    Detalle por tarea
                  </div>
                  {avanceInd.detalleEntregas.map((d, i) => (
                    <div key={i} style={{ display:'flex', justifyContent:'space-between', alignItems:'center',
                      padding:'7px 0', borderBottom:'1px solid var(--border)', fontSize:'0.83rem' }}>
                      <span style={{ color:'var(--text-secondary)' }}>{d.tituloTarea}</span>
                      <div style={{ display:'flex', gap: 8, alignItems:'center' }}>
                        <span style={{ fontWeight:700 }}>{d.puntaje}</span>
                        <span className={`badge badge-${d.estado?.toLowerCase()}`}>{d.estado}</span>
                      </div>
                    </div>
                  ))}
                </div>
              )}
            </div>
          )}

          {!loading && !avanceInd && (
            <div className="card" style={{ textAlign:'center', padding: 40, color:'var(--text-muted)' }}>
              <div style={{ fontSize:'3rem', marginBottom: 12 }}>📊</div>
              <p>Complete el formulario y presione<br /><strong>Registrar Evaluación</strong></p>
            </div>
          )}
        </div>
      </div>

      {/* ── TABLA DE SEGUIMIENTO ACADÉMICO (Lab1: tabla con todos) ── */}
      {ranking.length > 0 && (
        <div className="card" style={{ marginTop: 28 }}>
          <div style={{ display:'flex', justifyContent:'space-between', alignItems:'center', marginBottom: 16 }}>
            <div className="card-title" style={{ marginBottom: 0 }}>
              📋 Tabla de Seguimiento Académico — {cursoBuscado?.nombre}
            </div>
            <div style={{ display:'flex', gap: 6 }}>
              <button className={`btn btn-sm ${!vistaTabla ? 'btn-primary' : 'btn-secondary'}`}
                onClick={() => setVistaTabla(false)}>🏆 Ranking</button>
              <button className={`btn btn-sm ${vistaTabla ? 'btn-primary' : 'btn-secondary'}`}
                onClick={() => setVistaTabla(true)}>🚨 En riesgo</button>
            </div>
          </div>

          <div className="table-wrapper">
            <table>
              {!vistaTabla ? (
                <>
                  <thead>
                    <tr>
                      <th>Pos.</th><th>Estudiante</th><th>Curso</th>
                      <th>Tareas Entregadas</th><th>Avance</th><th>Nota Prom.</th>
                      <th>Observaciones</th><th>Estado</th>
                    </tr>
                  </thead>
                  <tbody>
                    {ranking.map((r) => (
                      <tr key={r.estudianteId}>
                        <td style={{ textAlign:'center' }}><RankBadge pos={r.posicionRanking} /></td>
                        <td style={{ fontWeight:600, color:'var(--text-primary)' }}>{r.nombreEstudiante}</td>
                        <td className="text-sm">{r.nombreCurso}</td>
                        <td style={{ textAlign:'center' }}>{r.tareasEntregadas}/{r.totalTareas}</td>
                        <td style={{ minWidth: 140 }}><ProgressBar value={r.porcentajeAvance} /></td>
                        <td style={{ fontWeight:700,
                          color: r.notaPromedio >= 70 ? 'var(--green)' : 'var(--red)' }}>
                          {r.notaPromedio.toFixed(1)}
                        </td>
                        <td>
                          <input style={{
                            background:'var(--bg-primary)', border:'1px solid var(--border)',
                            borderRadius: 4, padding:'4px 8px', color:'var(--text-primary)',
                            fontSize:'0.8rem', width: 160,
                          }} placeholder="Escriba observación…" />
                        </td>
                        <td><RiesgoBadge nivel={r.nivelRiesgo} /></td>
                      </tr>
                    ))}
                  </tbody>
                </>
              ) : (
                <>
                  <thead>
                    <tr>
                      <th>Estudiante</th><th>Curso</th><th>Avance</th>
                      <th>Tareas Entregadas</th><th>Nota Prom.</th><th>Alerta</th>
                    </tr>
                  </thead>
                  <tbody>
                    {enRiesgo.length === 0
                      ? <tr><td colSpan={6} style={{ textAlign:'center', color:'var(--green)', padding: 24 }}>
                          ✅ No hay estudiantes en riesgo o advertencia.
                        </td></tr>
                      : enRiesgo.map((r) => (
                        <tr key={r.estudianteId}>
                          <td style={{ fontWeight:600, color:'var(--text-primary)' }}>{r.nombreEstudiante}</td>
                          <td className="text-sm">{r.nombreCurso}</td>
                          <td style={{ minWidth:130 }}><ProgressBar value={r.porcentajeAvance} /></td>
                          <td style={{ textAlign:'center' }}>{r.tareasEntregadas}/{r.totalTareas}</td>
                          <td style={{ fontWeight:700,
                            color: r.notaPromedio >= 70 ? 'var(--green)' : 'var(--red)' }}>
                            {r.notaPromedio.toFixed(1)}
                          </td>
                          <td><RiesgoBadge nivel={r.nivelRiesgo} /></td>
                        </tr>
                      ))
                    }
                  </tbody>
                </>
              )}
            </table>
          </div>
        </div>
      )}
    </div>
  );
}
