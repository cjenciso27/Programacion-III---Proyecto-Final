import { useState, useEffect } from 'react';
import { estudiantesAPI } from '../services/api';
import { LoadingSpinner, EmptyState, Modal } from '../components/UI';

export default function Estudiantes() {
  const [lista,   setLista]   = useState([]);
  const [loading, setLoading] = useState(true);
  const [modal,   setModal]   = useState(false);
  const [editObj, setEditObj] = useState(null);
  const [form,    setForm]    = useState({ nombre:'', email:'', carrera:'' });
  const [alert,   setAlert]   = useState(null);

  const cargar = () => {
    setLoading(true);
    estudiantesAPI.getAll().then(r => setLista(r.data)).finally(() => setLoading(false));
  };

  useEffect(() => { cargar(); }, []);

  const abrirCrear = () => { setEditObj(null); setForm({ nombre:'', email:'', carrera:'' }); setModal(true); };
  const abrirEditar = (e) => { setEditObj(e); setForm({ nombre: e.nombre, email: e.email, carrera: e.carrera }); setModal(true); };

  const handleSubmit = async (ev) => {
    ev.preventDefault();
    try {
      if (editObj) {
        await estudiantesAPI.update(editObj.id, form);
        setAlert({ type:'success', text:'Estudiante actualizado.' });
      } else {
        await estudiantesAPI.create(form);
        setAlert({ type:'success', text:'Estudiante registrado.' });
      }
      setModal(false);
      cargar();
    } catch (e) {
      setAlert({ type:'error', text: e.response?.data || 'Error al guardar.' });
    }
    setTimeout(() => setAlert(null), 4000);
  };

  const eliminar = async (id) => {
    if (!confirm('¿Eliminar este estudiante?')) return;
    await estudiantesAPI.delete(id);
    cargar();
  };

  return (
    <div>
      <div className="page-header">
        <div className="page-header-row">
          <div>
            <h2>👥 Estudiantes</h2>
            <p>Gestión de estudiantes registrados en el sistema</p>
          </div>
          <button className="btn btn-primary" onClick={abrirCrear}>+ Nuevo Estudiante</button>
        </div>
      </div>

      {alert && <div className={`alert alert-${alert.type}`}>{alert.type==='success'?'✅':'❌'} {alert.text}</div>}

      {loading ? <LoadingSpinner /> : (
        <div className="card">
          {lista.length === 0
            ? <EmptyState icon="👥" title="Sin estudiantes" desc="Agregue el primer estudiante." />
            : (
              <div className="table-wrapper">
                <table>
                  <thead>
                    <tr><th>#</th><th>Nombre</th><th>Email</th><th>Carrera</th><th>Acciones</th></tr>
                  </thead>
                  <tbody>
                    {lista.map((e, idx) => (
                      <tr key={e.id}>
                        <td className="text-muted">{idx + 1}</td>
                        <td style={{ fontWeight:600, color:'var(--text-primary)' }}>{e.nombre}</td>
                        <td>{e.email}</td>
                        <td>{e.carrera}</td>
                        <td>
                          <div style={{ display:'flex', gap:6 }}>
                            <button className="btn btn-secondary btn-sm" onClick={() => abrirEditar(e)}>✏️ Editar</button>
                            <button className="btn btn-danger btn-sm" onClick={() => eliminar(e.id)}>🗑️</button>
                          </div>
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

      {modal && (
        <Modal title={editObj ? '✏️ Editar Estudiante' : '👤 Nuevo Estudiante'}
          onClose={() => setModal(false)}
          footer={
            <>
              <button className="btn btn-secondary" onClick={() => setModal(false)}>Cancelar</button>
              <button className="btn btn-primary" form="form-est" type="submit">
                {editObj ? 'Guardar cambios' : 'Registrar'}
              </button>
            </>
          }
        >
          <form id="form-est" onSubmit={handleSubmit}>
            {[
              { key:'nombre',  label:'Nombre completo',  type:'text',  placeholder:'Ej: Charlie Ramírez' },
              { key:'email',   label:'Email institucional', type:'email', placeholder:'Ej: charlie@uia.ac.cr' },
              { key:'carrera', label:'Carrera',           type:'text',  placeholder:'Ej: Ing. Software' },
            ].map(({ key, label, type, placeholder }) => (
              <div className="form-group" key={key}>
                <label className="form-label">{label}</label>
                <input className="form-input" type={type} required placeholder={placeholder}
                  value={form[key]} onChange={e => setForm(f => ({ ...f, [key]: e.target.value }))} />
              </div>
            ))}
          </form>
        </Modal>
      )}
    </div>
  );
}
