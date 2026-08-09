import { useState, useEffect } from 'react';
import { reenviosAPI, estudiantesAPI, tareasAPI, cursosAPI } from '../services/api';
import { LoadingSpinner, EstadoBadge } from '../components/UI';

export default function ControlReenvios() {
  const [estudiantes, setEstudiantes] = useState([]);
  const [tareas,      setTareas]      = useState([]);
  const [cursos,      setCursos]      = useState([]);

  // Formulario con fieldsets igual que Lab1
  const [form, setForm] = useState({
    // Fieldset 1: Información del Estudiante
    estudianteId:  '',
    // Fieldset 2: Información de la Tarea
    cursoId:       '',
    tareaId:       '',
    fechaReenvio:  new Date().toISOString().slice(0, 10),
    nuevoPuntaje:  '',
    // Fieldset 3: Comentarios
    comentarios:   '',
  });

  const [validacion,  setValidacion]  = useState(null);
  const [historial,   setHistorial]   = useState(null);
  const [resultado,   setResultado]   = useState(null);
  const [loading,     setLoading]     = useState(false);
  const [alertMsg,    setAlertMsg]    = useState(null);
  const [fase,        setFase]        = useState('formulario'); // 'formulario' | 'validado' | 'ejecutado'

  useEffect(() => {
    Promise.all([estudiantesAPI.getAll(), tareasAPI.getAll(), cursosAPI.getAll()])
      .then(([e, t, c]) => { setEstudiantes(e.data); setTareas(t.data); setCursos(c.data); });
  }, []);

  const tareasFiltradas = form.cursoId
    ? tareas.filter(t => String(t.cursoId) === form.cursoId)
    : tareas;

  const getCursoNombre = (tareaId) => {
    const t = tareas.find(t => t.id === tareaId);
    return cursos.find(c => c.id === t?.cursoId)?.nombre ?? '—';
  };

  // Paso 1: Verificar si puede reenviar
  const handleVerificar = async (e) => {
    e.preventDefault();
    if (!form.estudianteId || !form.tareaId) return;
    setLoading(true);
    setValidacion(null);
    setHistorial(null);
    setResultado(null);

    try {
      const [val, hist] = await Promise.all([
        reenviosAPI.puedeReenviar(form.estudianteId, form.tareaId),
        reenviosAPI.getHistorial(form.estudianteId, form.tareaId).catch(() => null),
      ]);
      setValidacion(val.data);
      if (hist) setHistorial(hist.data);
      setFase('validado');
    } catch {
      setAlertMsg({ type:'error', text:'No se encontró una entrega previa para este estudiante y tarea.' });
      setTimeout(() => setAlertMsg(null), 5000);
    } finally {
      setLoading(false);
    }
  };

  // Paso 2: Registrar el reenvío
  const handleRegistrarReenvio = async () => {
    if (!form.nuevoPuntaje) {
      setAlertMsg({ type:'error', text:'Ingrese el nuevo puntaje obtenido.' });
      setTimeout(() => setAlertMsg(null), 4000);
      return;
    }
    setLoading(true);
    try {
      const res = await reenviosAPI.reenviar(form.estudianteId, form.tareaId, parseFloat(form.nuevoPuntaje));
      setResultado(res.data);
      setFase('ejecutado');
      setAlertMsg({ type:'success', text:'✅ Reenvío registrado correctamente.' });
    } catch (err) {
      setAlertMsg({ type:'error', text: err.response?.data?.error || 'Error al procesar el reenvío.' });
    } finally {
      setLoading(false);
      setTimeout(() => setAlertMsg(null), 5000);
    }
  };

  const handleLimpiar = () => {
    setForm({ estudianteId:'', cursoId:'', tareaId:'', fechaReenvio: new Date().toISOString().slice(0,10), nuevoPuntaje:'', comentarios:'' });
    setValidacion(null);
    setHistorial(null);
    setResultado(null);
    setFase('formulario');
    setAlertMsg(null);
  };

  const set = (key, val) => setForm(f => ({ ...f, [key]: val }));
  const fmtFecha = (d) => d ? new Date(d).toLocaleString('es-CR') : '—';
  const estadoIcono = (s) => ({ Aprobada:'✅', Entregada:'📬', Atrasada:'⏰', Rechazada:'❌', Reenviada:'🔄', Pendiente:'⏳', Corregida:'✏️' }[s] ?? '•');

  const estSelObj  = estudiantes.find(e => String(e.id) === form.estudianteId);
  const tareaSelObj= tareas.find(t => String(t.id) === form.tareaId);

  return (
    <div>
      <div className="page-header">
        <h2>🔄 Módulo 3 – Control de Reenvíos de Tareas</h2>
        <p>Utilice este formulario para registrar el reenvío de una tarea académica. Verifique la información antes de confirmar.</p>
      </div>

      {alertMsg && (
        <div className={`alert alert-${alertMsg.type}`} style={{ marginBottom: 20 }}>
          {alertMsg.type === 'success' ? '✅' : '❌'} {alertMsg.text}
        </div>
      )}

      <div className="grid-2" style={{ gap: 24, alignItems: 'start' }}>

        {/* ── FORMULARIO CON FIELDSETS (igual estructura que Lab1) ── */}
        <div style={{ display:'flex', flexDirection:'column', gap: 16 }}>

          {/* FIELDSET 1: Información del Estudiante */}
          <div className="card" style={{ padding: 0, overflow:'hidden' }}>
            <div style={{ padding:'14px 20px', background:'rgba(99,102,241,0.08)',
              borderBottom:'1px solid var(--border)', display:'flex', alignItems:'center', gap: 8 }}>
              <span style={{ fontSize:'1.1rem' }}>👤</span>
              <span style={{ fontWeight:700, fontSize:'0.9rem' }}>Información del Estudiante</span>
            </div>
            <div style={{ padding: 20 }}>
              <div className="form-group" style={{ marginBottom: 0 }}>
                <label className="form-label">Identificación / Nombre Completo</label>
                <select className="form-select" value={form.estudianteId}
                  onChange={e => set('estudianteId', e.target.value)}
                  disabled={fase !== 'formulario'}>
                  <option value="">Seleccione un estudiante…</option>
                  {estudiantes.map(e => (
                    <option key={e.id} value={e.id}>{e.nombre} — {e.email}</option>
                  ))}
                </select>
              </div>
              {estSelObj && (
                <div style={{ marginTop: 10, padding:'8px 12px', background:'var(--bg-card-hover)',
                  borderRadius:'var(--radius-sm)', fontSize:'0.8rem', color:'var(--text-secondary)' }}>
                  📧 {estSelObj.email} · 🎓 {estSelObj.carrera}
                </div>
              )}
            </div>
          </div>

          {/* FIELDSET 2: Información de la Tarea */}
          <div className="card" style={{ padding: 0, overflow:'hidden' }}>
            <div style={{ padding:'14px 20px', background:'rgba(99,102,241,0.08)',
              borderBottom:'1px solid var(--border)', display:'flex', alignItems:'center', gap: 8 }}>
              <span style={{ fontSize:'1.1rem' }}>📝</span>
              <span style={{ fontWeight:700, fontSize:'0.9rem' }}>Información de la Tarea</span>
            </div>
            <div style={{ padding: 20 }}>
              <div className="form-group">
                <label className="form-label">Curso</label>
                <select className="form-select" value={form.cursoId}
                  onChange={e => { set('cursoId', e.target.value); set('tareaId', ''); }}
                  disabled={fase !== 'formulario'}>
                  <option value="">Todos los cursos</option>
                  {cursos.map(c => <option key={c.id} value={c.id}>{c.nombre}</option>)}
                </select>
              </div>

              <div className="form-group">
                <label className="form-label">Nombre de la Tarea</label>
                <select className="form-select" value={form.tareaId}
                  onChange={e => set('tareaId', e.target.value)}
                  disabled={fase !== 'formulario'}>
                  <option value="">Seleccione una tarea…</option>
                  {tareasFiltradas.map(t => (
                    <option key={t.id} value={t.id}>
                      {t.titulo} ({getCursoNombre(t.id)})
                    </option>
                  ))}
                </select>
              </div>

              <div className="form-group" style={{ marginBottom: 0 }}>
                <label className="form-label">Fecha de Reenvío</label>
                <input className="form-input" type="date"
                  value={form.fechaReenvio}
                  onChange={e => set('fechaReenvio', e.target.value)}
                  disabled={fase !== 'formulario'} />
              </div>
            </div>
          </div>

          {/* FIELDSET 3: Nuevo puntaje y Comentarios */}
          <div className="card" style={{ padding: 0, overflow:'hidden' }}>
            <div style={{ padding:'14px 20px', background:'rgba(99,102,241,0.08)',
              borderBottom:'1px solid var(--border)', display:'flex', alignItems:'center', gap: 8 }}>
              <span style={{ fontSize:'1.1rem' }}>💬</span>
              <span style={{ fontWeight:700, fontSize:'0.9rem' }}>Puntaje y Observaciones</span>
            </div>
            <div style={{ padding: 20 }}>
              <div className="form-group">
                <label className="form-label">Nuevo Puntaje Obtenido (0–100)</label>
                <input className="form-input" type="number" min="0" max="100" step="0.5"
                  placeholder="Ej. 80"
                  value={form.nuevoPuntaje} onChange={e => set('nuevoPuntaje', e.target.value)} />
              </div>

              <div className="form-group" style={{ marginBottom: 0 }}>
                <label className="form-label">Comentarios / Observaciones</label>
                <textarea
                  style={{
                    width:'100%', padding:'10px 14px', background:'var(--bg-primary)',
                    border:'1px solid var(--border)', borderRadius:'var(--radius-sm)',
                    color:'var(--text-primary)', fontFamily:'inherit', fontSize:'0.875rem',
                    resize:'vertical', minHeight: 80,
                  }}
                  placeholder="Ingrese observaciones sobre el reenvío…"
                  value={form.comentarios} onChange={e => set('comentarios', e.target.value)}
                />
              </div>
            </div>
          </div>

          {/* BOTONES */}
          <div style={{ display:'flex', gap: 10 }}>
            {fase === 'formulario' ? (
              <button className="btn btn-primary" style={{ flex:1 }}
                onClick={handleVerificar}
                disabled={!form.estudianteId || !form.tareaId || loading}>
                🔍 Verificar Reenvío
              </button>
            ) : fase === 'validado' && validacion?.puede ? (
              <button className="btn btn-primary" style={{ flex:1 }}
                onClick={handleRegistrarReenvio}
                disabled={loading || !form.nuevoPuntaje}>
                ✅ Registrar Reenvío
              </button>
            ) : null}
            <button className="btn btn-secondary" onClick={handleLimpiar}>
              🔄 Limpiar Formulario
            </button>
          </div>
        </div>

        {/* ── PANEL DERECHO: VALIDACIÓN + HISTORIAL ──────────────── */}
        <div style={{ display:'flex', flexDirection:'column', gap: 16 }}>

          {loading && <LoadingSpinner text="Consultando entrega…" />}

          {/* Resultado validación */}
          {!loading && validacion && fase !== 'ejecutado' && (
            <div className="card" style={{
              border: validacion.puede ? '1px solid rgba(16,185,129,0.4)' : '1px solid rgba(239,68,68,0.4)',
              background: validacion.puede ? 'rgba(16,185,129,0.05)' : 'rgba(239,68,68,0.05)',
            }}>
              <div style={{ textAlign:'center', marginBottom: 16 }}>
                <div style={{ fontSize:'2.5rem' }}>{validacion.puede ? '✅' : '🚫'}</div>
                <div style={{ fontWeight:700, fontSize:'1rem', marginTop: 4,
                  color: validacion.puede ? 'var(--green)' : 'var(--red)' }}>
                  {validacion.puede ? 'Reenvío Permitido' : 'Reenvío No Permitido'}
                </div>
                <div className="text-sm" style={{ color:'var(--text-secondary)', marginTop: 4 }}>
                  {validacion.motivo}
                </div>
              </div>

              <div style={{ display:'grid', gridTemplateColumns:'1fr 1fr', gap: 10 }}>
                <div style={{ textAlign:'center', padding:10, background:'var(--bg-card-hover)', borderRadius:'var(--radius-sm)' }}>
                  <div style={{ fontWeight:800, fontSize:'1.3rem' }}>{validacion.intentosUsados}</div>
                  <div className="text-xs text-muted">Intentos usados</div>
                </div>
                <div style={{ textAlign:'center', padding:10, background:'var(--bg-card-hover)', borderRadius:'var(--radius-sm)' }}>
                  <div style={{ fontWeight:800, fontSize:'1.3rem' }}>{validacion.intentosRestantes}</div>
                  <div className="text-xs text-muted">Restantes (máx. 2)</div>
                </div>
              </div>

              {validacion.penalizacionEstimada > 0 && (
                <div style={{ marginTop: 10, padding:'8px 12px', textAlign:'center',
                  background:'rgba(245,158,11,0.1)', border:'1px solid rgba(245,158,11,0.3)',
                  borderRadius:'var(--radius-sm)' }}>
                  <span className="text-sm" style={{ color:'var(--yellow)' }}>
                    ⚠️ Penalización estimada: <strong>-{validacion.penalizacionEstimada} pts</strong>
                    <br />
                    <span style={{ fontSize:'0.75rem' }}>(días atraso × 5) + (intentos previos × 3)</span>
                  </span>
                </div>
              )}
            </div>
          )}

          {/* Resultado del reenvío ejecutado */}
          {!loading && resultado && fase === 'ejecutado' && (
            <div className="card" style={{ border:'1px solid rgba(16,185,129,0.4)', background:'rgba(16,185,129,0.05)' }}>
              <div style={{ textAlign:'center', marginBottom: 16 }}>
                <div style={{ fontSize:'2.5rem' }}>🎉</div>
                <div style={{ fontWeight:700, fontSize:'1rem', color:'var(--green)', marginTop: 4 }}>
                  Reenvío Registrado
                </div>
                <div className="text-sm text-muted">Intento #{resultado.numerodeIntento} de 2</div>
              </div>

              <div style={{ display:'grid', gridTemplateColumns:'1fr 1fr', gap: 10, marginBottom: 12 }}>
                <div style={{ textAlign:'center', padding:10, background:'var(--bg-card-hover)', borderRadius:'var(--radius-sm)' }}>
                  <div style={{ fontWeight:800, fontSize:'1.2rem', color:'var(--blue)' }}>{resultado.nuevoPuntaje}</div>
                  <div className="text-xs text-muted">Puntaje enviado</div>
                </div>
                <div style={{ textAlign:'center', padding:10, background:'var(--bg-card-hover)', borderRadius:'var(--radius-sm)' }}>
                  <div style={{ fontWeight:800, fontSize:'1.2rem', color:'var(--red)' }}>-{resultado.penalizacionAplicada}</div>
                  <div className="text-xs text-muted">Penalización</div>
                </div>
              </div>

              <div style={{ textAlign:'center', padding:'12px', borderRadius:'var(--radius-sm)',
                background: resultado.notaFinal >= 70 ? 'rgba(16,185,129,0.1)' : 'rgba(239,68,68,0.1)' }}>
                <span className="text-muted text-sm">Nota Final: </span>
                <span style={{ fontSize:'1.8rem', fontWeight:800,
                  color: resultado.notaFinal >= 70 ? 'var(--green)' : 'var(--red)' }}>
                  {resultado.notaFinal.toFixed(1)}
                </span>
                <span className="text-muted"> / 100</span>
              </div>

              <div style={{ marginTop: 10, display:'flex', justifyContent:'center' }}>
                <EstadoBadge estado={resultado.estadoResultante} />
              </div>
            </div>
          )}

          {/* Historial / trazabilidad */}
          {!loading && historial && historial.eventos?.length > 0 && (
            <div className="card">
              <div className="card-title">📅 Historial de Trazabilidad</div>
              <div className="timeline">
                {historial.eventos.map((ev, i) => (
                  <div key={ev.id} className="timeline-item">
                    <div className="timeline-dot">{estadoIcono(ev.estadoNuevo)}</div>
                    <div className="timeline-content">
                      <div className="timeline-meta">
                        <div style={{ display:'flex', gap: 6, alignItems:'center', fontSize:'0.8rem' }}>
                          <span className="text-muted">{ev.estadoAnterior}</span>
                          <span className="text-muted">→</span>
                          <EstadoBadge estado={ev.estadoNuevo} />
                        </div>
                        <span className="timeline-date">{fmtFecha(ev.fecha)}</span>
                      </div>
                      <div className="text-sm" style={{ marginTop: 4, color:'var(--text-secondary)' }}>
                        {ev.descripcion}
                      </div>
                      <div style={{ marginTop: 4, display:'flex', gap: 12 }}>
                        <span className="text-xs text-muted">Puntaje: <strong style={{ color:'var(--text-primary)' }}>{ev.puntajeRegistrado}</strong></span>
                        <span className="text-xs text-muted">Intento #{ev.intentosAlMomento}</span>
                      </div>
                    </div>
                  </div>
                ))}
              </div>
            </div>
          )}

          {!loading && !validacion && !resultado && (
            <div className="card" style={{ textAlign:'center', padding: 40, color:'var(--text-muted)' }}>
              <div style={{ fontSize:'3rem', marginBottom: 12 }}>🔄</div>
              <p>Complete el formulario y presione<br /><strong>Verificar Reenvío</strong></p>
            </div>
          )}
        </div>
      </div>
    </div>
  );
}
