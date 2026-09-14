# Especificación: Estación de Trabajo de Captura de Pólizas (Split-Screen & Keyboard-First)

## 1. Topología de la Interfaz Visual

La estación de trabajo se organiza en tres áreas fijas sin modales emergentes:

| Zona Visual                                 | Proporción de Pantalla          | Funcionalidades Principales                                                                                                                                              |
| :------------------------------------------ | :------------------------------ | :----------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **Barra Superior de Contexto**              | 100% ancho, 52px altura fija    | Selector de RFC/Empresa, selector de tipo de póliza, folio editable con permisos, fecha con avance rápido (`+`/`-`), concepto global y conmutador bimonetario (MXN/USD). |
| **Panel Izquierdo: Visor de Documentos**    | 45% ancho, altura 100vh - 100px | Dropzone multifiltro (XML/PDF), carrusel de chips con comprobantes cargados, renderizado gráfico vectorial de facturas y visualizador del árbol sintáctico XML.          |
| **Panel Derecho: Cuadrícula Transaccional** | 55% ancho, altura 100vh - 100px | Data Grid de alta densidad (ag-Grid) con virtualización de DOM, edición de celdas en línea (*inline*), buscador predictivo de cuentas y evaluador aritmético.            |
| **Barra Inferior Flotante de Balance**      | 100% ancho, 48px fija al pie    | Suma total del Debe, suma total del Haber, indicador semafórico de descuadre, botón de auto-cuadre (`Ctrl+D`) y botón de asentado en firme (`Ctrl+Enter`).               |

## 2. Mapa Obligatorio de Atajos de Teclado

| Tecla / Atajo          | Comportamiento en la Cuadrícula                                                                                                                                     |
| :--------------------- | :------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| `Tab`                  | Avanza a la siguiente celda horizontal. Si está en la última celda de la fila, salta a la primera de la siguiente fila.                                             |
| `Shift + Tab`          | Retrocede a la celda horizontal anterior.                                                                                                                           |
| `Enter`                | Confirma el valor de la celda activa, guarda la partida en memoria y crea de forma desatendida el renglón inmediato inferior con el cursor en la columna de cuenta. |
| `F2`                   | Despliega la búsqueda difusa (*fuzzy*) del catálogo de cuentas sin perder el foco en la celda activa.                                                               |
| `F3`                   | Duplica el concepto de la partida anterior o asigna el concepto general de la póliza.                                                                               |
| `Ctrl + D`             | Calcula la diferencia aritmética pendiente entre débitos y créditos e inserta el importe necesario en la celda activa para saldar la póliza a cero.                 |
| `Ctrl + Shift + R`     | Invoca la plantilla de reversión automática o contrapóliza espejo del asiento actual.                                                                               |
| `Ctrl + Enter`         | Valida las reglas de negocio y asienta la póliza en firme (`POSTED`) en el backend.                                                                                 |
| `Cmd + K` / `Ctrl + K` | Despliega la paleta de comandos globales para saltar a reportes o alternar de RFC sin tocar el menú.                                                                |

## 3. Resaltado Reactivo Bidireccional (Bounding Boxes)

- **Comportamiento Front-End**:
  - Al posicionar el foco sobre una celda numérica de la cuadrícula contable (por ejemplo, el importe de IVA o el subtotal del gasto), el visor de documento en el panel izquierdo resalta mediante un recuadro verde esmeralda (`stroke: #10B981`) las coordenadas del texto en el PDF o el nodo correspondiente en el visor XML.
  - Al pulsar un clic sobre cualquier línea de concepto en la representación impresa de la factura, el panel derecho añade automáticamente la partida contable correspondiente extrayendo el monto y sugiriendo la cuenta.

## 4. Evaluador Aritmético en Celda (TypeScript Parser)

Las celdas de captura numérica de `Debe` y `Haber` deben admitir operaciones matemáticas directas.

```typescript
// Parser seguro de expresiones aritméticas para la cuadrícula contable
export function evaluarExpresionCelda(input: string): number {
  const sanitized = input.replace(/,/g, '').trim();

  // Si es un número decimal simple
  if (!isNaN(Number(sanitized))) {
    return Math.round(parseFloat(sanitized) * 100) / 100;
  }

  // Permitir exclusivamente números y operadores aritméticos básicos
  if (!/^[0-9+\-*/().\s]+$/.test(sanitized)) {
    throw new Error("Expresión aritmética con caracteres no válidos.");
  }

  try {
    // Evaluación determinista sin invocar eval() directo
    const resultado = new Function(`"use strict"; return (${sanitized});`)();
    if (typeof resultado === 'number' && !isNaN(resultado) && isFinite(resultado)) {
      return Math.round(resultado * 100) / 100;
    }
    throw new Error("El cálculo no produjo un valor numérico válido.");
  } catch {
    throw new Error("Sintaxis matemática incorrecta en celda contable.");
  }
}
```
