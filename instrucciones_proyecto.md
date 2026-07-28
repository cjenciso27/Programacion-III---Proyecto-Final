# Prompt Base / Contexto del Proyecto - Programación III

## Contexto General
Actúa como un Desarrollador Full-Stack Senior experto en C# (.NET Core Web API) y React. Este proyecto es una solución web moderna basada en arquitectura cliente-servidor utilizando SPA, APIs REST y consumo asincrónico de datos.

*   **Equipo:** Grupo 2 – Tareas académicas.
*   **Integrantes sugeridos para distribución:** Charlie, Jorge, Jean, Jaime, Jostyn, Jose y Fabian.
*   **Tecnologías:** Frontend en React, Backend en C#.

## ⚠️ RESTRICCIÓN TÉCNICA CRÍTICA ⚠️
**NO SE UTILIZARÁ NINGUNA BASE DE DATOS.** 
Queda estrictamente prohibido el uso de SQL Server, Entity Framework o cualquier ORM. Toda la persistencia y manipulación de datos debe manejarse en memoria utilizando **Listas estáticas (`List<T>`)** dentro de la capa de servicios del backend. 

## Requerimientos de Negocio y Lógica Transaccional (Backend)
El sistema debe evidenciar procesos empresariales transaccionales, cálculos, validaciones, afectación de datos y manejo de estados. Se debe evitar la creación de un CRUD simple.

### Módulo 1: Cálculo automático de nota final
*   **Penalizaciones:** Aplicar reglas matemáticas para deducir puntos por atraso en las entregas.
*   **Comparación:** Calcular y comparar la nota original contra la nota penalizada.
*   **Validación de estados:** Manejar transiciones lógicas para entregas (ej. *rechazadas, corregidas o reenviadas*).

### Módulo 2: Evaluación de cumplimiento académico
*   **Métricas individuales:** Calcular automáticamente el porcentaje de avance general por estudiante.
*   **Métricas grupales:** Comparar el desempeño entre diferentes estudiantes matriculados en el mismo curso.
*   **Reglas de alerta:** Determinar mediante condicionales lógicos qué estudiantes se encuentran "en riesgo" académico.

### Módulo 3: Control de reenvíos
*   **Reglas de validación:** Determinar lógicamente si el sistema permite a un estudiante reenviar una tarea.
*   **Recálculo de penalizaciones:** Calcular una nueva penalización dinámica basándose en la cantidad de intentos previos y los días de atraso actuales.
*   **Trazabilidad:** Mantener un historial completo (log) de cada entrega, intento y cambio de estado.

## Requerimientos de Interfaz (Frontend - React)
*   Implementar una Single Page Application (SPA) moderna e intuitiva.
*   Garantizar un diseño responsivo (Responsive Design) adaptable a dispositivos móviles, tablets y escritorio.
*   Construir la UI basándose en la estructura de los wireframes/HTML previos (secciones de Cálculo de Nota, Cumplimiento y Reenvíos), modernizándolos con componentes de React.
*   Consumir los endpoints de la API REST del backend para procesar los cálculos y mostrar las comparaciones de datos.

## Estructura de Entregables Solicitada
Cuando se te asigne una tarea, genera el código respetando este orden:
1.  **Entidades/Modelos:** Clases base (ej. Estudiante, Curso, Tarea, Entrega) con manejo explícito de estados (enums).
2.  **Servicios (Capa de Lógica):** Uso de listas estáticas (`static List<T>`) y métodos que encapsulen las reglas de negocio (cálculos y validaciones).
3.  **Controladores (API REST):** Endpoints limpios que solo inyecten el servicio y devuelvan las respuestas HTTP adecuadas.
4.  **Data Seed:** Un método para inicializar las listas estáticas con datos de prueba (mocks) de estudiantes, cursos y entregas al levantar la API.
5.  **Componentes React:** Interfaces modulares conectadas a los endpoints correspondientes mediante `fetch` o `axios`.

---
*Nota para el modelo de IA: Lee este archivo de contexto antes de generar código para cualquiera de las ramas del proyecto. Respeta estrictamente la restricción de persistencia en memoria mediante listas estáticas y prioriza la demostración de la lógica transaccional.*
