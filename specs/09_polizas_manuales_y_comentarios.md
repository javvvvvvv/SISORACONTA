# Especificación: Gestión Completa de Pólizas Manuales y Comentarios

## 1. CRUD Básico de Pólizas
- **Pantalla `/polizas` (Visor Maestro General)**: 
  - Un Data Grid robusto que liste TODAS las pólizas capturadas (Manuales y Automáticas).
  - Filtros rápidos en la cabecera por: Ejercicio, Periodo, Tipo (Diario, Ingreso, Egreso) y Estado (Borrador, Asentada).
  - Al hacer doble clic en una fila, se abre la vista detallada en modo lectura/edición (si no está cerrada).
- **Creación de Póliza Manual (`/polizas/nueva-manual`)**: 
  - Una interfaz diseñada para crear un asiento desde cero sin necesidad de arrastrar un XML ni depender de reglas.
  - Cuadrícula transaccional habilitada para capturar Cuenta, Concepto, Debe, Haber y Centro de Costos, con la misma navegación por teclado que el contabilizador dinámico.
  - Botones de "Guardar Borrador" y "Asentar en Firme".

## 2. Hilos de Comentarios en Pólizas
- **UI Integrada para Atención**: En la vista detallada de cualquier póliza, agregar un panel lateral o sección inferior dedicada a "Comentarios de Auditoría y Tareas".
- **Funcionalidad**:
  - Los miembros del equipo pueden dejar notas directas sobre la póliza para pedir correcciones.
  - Casilla para marcar el comentario como "Requiere Atención" (cambia el estatus de la póliza en el visor maestro a un estado visual de advertencia amarilla/naranja).
  - Botón para marcar un hilo como "Resuelto" una vez que el contador haya aplicado el ajuste solicitado.