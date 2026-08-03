import { useState, useEffect } from 'react';
import { entregasAPI, estudiantesAPI, tareasAPI } from '../services/api';
import { LoadingSpinner, EstadoBadge, EmptyState } from '../components/UI';

export default function Entregas() {
  const [entregas,    setEntregas]    = useState([]);
  const [estudiantes, setEstudiantes] = useState([]);
  const [tareas,      setTareas]      = useState([]);
  const [loading,     setLoading]     = useState(true);
  const [submitting,  setSubmitting]  = useState(false);
  const [filtroEst,   setFiltroEst]   = useState('');
  const [form,        setForm]        = useState({ estudianteId: '', tareaId: '', puntajeObtenido: '' });

  const cargar = () => {
    setLoading(true);
    Promise.all([entregasAPI.getAll(), estudiantesAPI.getAll(), tareasAPI.getAll()])
      .then(([e, est, t]) => { setEntregas(e.data); setEstudiantes(est.data); setTareas(t.data); })
      .finally(() => setLoading(false));
  };

  useEffect(() => { cargar(); }, []);

  const handleCrear = async (e) => {
    e.preventDefault();
    if (!form.estudianteId || !form.tareaId || form.puntajeObtenido === '') return;
    setSubmitting(true);
    try {
      await entregasAPI.create({
        estudianteId: parseInt(form.estudianteId),
        tareaId: parseInt(form.tareaId),
        puntajeObtenido: parseFloat(form.puntajeObtenido)
      });
      setForm({ estudianteId: '', tareaId: '', puntajeObtenido: '' });
      cargar();
    } catch (err) {
      alert(err.response?.data || 'Error al registrar la entrega');
    } finally {
      setSubmitting(false);
    }
  };

  const getNombre = (id) => estudiantes.find(e => e.id === id)?.nombre ?? `#${id}`;
  const getTarea  = (id) => tareas.find(t => t.id === id)?.titulo ?? `#${id}`;
  const fmtFecha  = (d) => {
    if (!d) return '—';
    const dt = new Date(d);
    return `${String(dt.getDate()).padStart(2, '0')}-${String(dt.getMonth() + 1).padStart(2, '0')}-${dt.getFullYear()}`;
  };

  // IDs de estudiantes activos (para filtrar entregas de eliminados)
  const idsActivos = new Set(estudiantes.map(e => e.id));
  const entregasActivas = entregas.filter(e => idsActivos.has(e.estudianteId));

  const filtradas = filtroEst
    ? entregasActivas.filter(e => String(e.estudianteId) === filtroEst)
    : entregasActivas;

  return (
    <div>
      <div className="page-header">
        <div className="page-header-row">
          <div>
            <h2>📋 Entregas</h2>
            <p>Registro completo de todas las entregas del sistema</p>
          </div>
          <select className="form-select" style={{ width: 220 }}
            value={filtroEst} onChange={e => setFiltroEst(e.target.value)}>
            <option value="">Todos los estudiantes</option>
            {estudiantes.map(e => <option key={e.id} value={e.id}>{e.nombre}</option>)}
          </select>
        </div>
      </div>

      {/* ── FORMULARIO REGISTRAR ENTREGA ── */}
      <div className="card" style={{ marginBottom: 24 }}>
        <div className="card-title">📝 Registrar Nueva Entrega</div>
        <form onSubmit={handleCrear} className="grid-3" style={{ alignItems: 'end', gap: 16 }}>
          <div className="form-group" style={{ marginBottom: 0 }}>
            <label className="form-label">Estudiante</label>
            <select className="form-select" required
              value={form.estudianteId} onChange={e => setForm(f => ({ ...f, estudianteId: e.target.value }))}>
              <option value="">Seleccione estudiante…</option>
              {estudiantes.map(e => <option key={e.id} value={e.id}>{e.nombre}</option>)}
            </select>
          </div>
          <div className="form-group" style={{ marginBottom: 0 }}>
            <label className="form-label">Tarea</label>
            <select className="form-select" required
              value={form.tareaId} onChange={e => setForm(f => ({ ...f, tareaId: e.target.value }))}>
              <option value="">Seleccione tarea…</option>
              {tareas.map(t => <option key={t.id} value={t.id}>{t.titulo}</option>)}
            </select>
          </div>
          <div className="form-group" style={{ marginBottom: 0 }}>
            <label className="form-label">Puntaje Obtenido</label>
            <input type="number" className="form-input" min="0" max="100" step="0.5" required
              placeholder="Ej: 85"
              value={form.puntajeObtenido} onChange={e => setForm(f => ({ ...f, puntajeObtenido: e.target.value }))} />
          </div>
          <div style={{ gridColumn: '1 / -1', display: 'flex', justifyContent: 'flex-end', marginTop: 8 }}>
            <button type="submit" className="btn btn-primary" disabled={submitting}>
              {submitting ? 'Registrando...' : '✅ Registrar Entrega'}
            </button>
          </div>
        </form>
      </div>

      {loading ? <LoadingSpinner /> : (
        <div className="card">
          {filtradas.length === 0
            ? <EmptyState icon="📋" title="Sin entregas" desc="No hay entregas registradas." />
            : (
              <div className="table-wrapper">
                <table>
                  <thead>
                    <tr>
                      <th>#</th><th>Estudiante</th><th>Tarea</th>
                      <th>Nota Original</th><th>Nota Final</th><th>Intentos</th><th>Fecha Entrega</th>
                      <th>Estado</th><th>Historial</th>
                    </tr>
                  </thead>
                  <tbody>
                    {filtradas.map((e, idx) => (
                      <tr key={e.id}>
                        <td className="text-muted">{idx + 1}</td>
                        <td style={{ fontWeight:600, color:'var(--text-primary)' }}>{getNombre(e.estudianteId)}</td>
                        <td className="text-sm">{getTarea(e.tareaId)}</td>
                        <td style={{ color:'var(--text-muted)' }}>{e.puntajeObtenido}</td>
                        <td style={{ fontWeight:800, color: e.notaFinal >= 70 ? 'var(--green)' : 'var(--red)' }}>
                          {e.notaFinal}
                        </td>
                        <td style={{ textAlign:'center' }}>
                          <span className="badge badge-pendiente">{e.intentos}</span>
                        </td>
                        <td className="text-sm">{fmtFecha(e.fechaEntrega)}</td>
                        <td><EstadoBadge estado={e.estado} /></td>
                        <td>
                          <span className="badge" style={{ background:'rgba(99,102,241,0.12)', color:'var(--accent-primary)' }}>
                            {e.historial?.length ?? 0} evento(s)
                          </span>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            )
          }
        </div>
      )}
    </div>
  );
}
