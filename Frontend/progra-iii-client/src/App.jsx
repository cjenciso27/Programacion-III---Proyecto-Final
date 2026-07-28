import { BrowserRouter, Routes, Route } from 'react-router-dom';
import Sidebar                from './components/Sidebar';
import Dashboard              from './pages/Dashboard';
import Estudiantes            from './pages/Estudiantes';
import CursosTareas           from './pages/CursosTareas';
import Entregas               from './pages/Entregas';
import CalculoNota            from './pages/CalculoNota';
import CumplimientoAcademico  from './pages/CumplimientoAcademico';
import ControlReenvios        from './pages/ControlReenvios';

export default function App() {
  return (
    <BrowserRouter>
      <div className="app-layout">
        <Sidebar />
        <main className="main-content">
          <Routes>
            <Route path="/"             element={<Dashboard />} />
            <Route path="/estudiantes"  element={<Estudiantes />} />
            <Route path="/cursos"       element={<CursosTareas />} />
            <Route path="/entregas"     element={<Entregas />} />
            <Route path="/notas"        element={<CalculoNota />} />
            <Route path="/cumplimiento" element={<CumplimientoAcademico />} />
            <Route path="/reenvios"     element={<ControlReenvios />} />
          </Routes>
        </main>
      </div>
    </BrowserRouter>
  );
}
