# Especificación: Interfaz Visual del Contabilizador Dinámico de CFDI

## 1. Flujo Operativo del Contabilizador Dinámico

El Contabilizador Dinámico transforma paquetes masivos de comprobantes XML en asientos contables del libro diario mediante tres pasos visuales:

1. **Bandeja de Ingesta Masiva (Dropzone)**: Arrastre de 1 a 500 archivos XML o archivos comprimidos `.zip`.
2. **Matriz de Pre-visualización y Propuesta Transaccional**: Tabla de alta densidad que despliega cada comprobante procesado, la regla fiscal aplicada, las cuentas asignadas y el estado de cuadre.
3. **Generación y Asentado en Firme**: Botón de procesamiento en lote que crea las pólizas en PostgreSQL y actualiza los auxiliares de inmediato.

## 2. Componentes Visuales de la Pantalla `/contabilidad/contabilizador`

### A. Cabecera y Selector de Plantilla de Asiento
- Selector de Plantilla:
  - *Provisión de Gastos y Compras PPD*
  - *Provisión de Ventas y Servicios PPD*
  - *Cobranza y Pago de Contado (PUE)*
  - *Traspaso de IVA por Complemento de Pago (REP 2.0)*
  - *Nómina y Asimilados a Salarios*
- Selector de tipo de póliza generada (Diario, Ingreso, Egreso).
- Fecha contable asignable: usar la fecha del XML o forzar una fecha de fin de mes.

### B. Cuadrícula de Pre-visualización de Pólizas Propuestas (Data Grid)
Columnas de la tabla interactiva:
1. `Selección`: Checkbox para procesar en lote.
2. `Estatus Fiscal`: Badge verde si el CFDI está vigente ante el SAT y sin alerta EFO; badge rojo si está cancelado o en lista 69-B.
3. `UUID Fiscal`: Primeros 8 caracteres con tooltip del folio completo.
4. `Fecha Emisión`: Formato YYYY-MM-DD.
5. `RFC y Razón Social Contraparte`: Emisor o Receptor.
6. `Subtotal`: Formato moneda.
7. `IVA Trasladado`: Formato moneda.
8. `Retenciones`: Desglose de ISR e IVA.
9. `Total`: Formato moneda.
10. `Cuenta Contable de Gasto/Venta Propuesta`: Campo con autocompletado interactivo. Si la regla ya aprendió el RFC o clave SAT, aparece en verde; si es un proveedor nuevo, aparece en amarillo solicitando asignación.
11. `Cuenta de Pasivo/Activo`: Subcuenta del proveedor o cliente.
12. `Centro de Costos`: Selector rápido.

### C. Editor Visual de Reglas de Asignación Contable
Pestaña secundaria en la misma pantalla para configurar:
- **Regla por Proveedor (RFC)**: `RFC Emisor -> Cuenta de Gasto predeterminada`.
- **Regla por Clave de Producto/Servicio SAT**: `ClaveProdServ (ej. 80131500) -> Cuenta Contable`.
- Si el usuario modifica una cuenta directamente en la cuadrícula de pre-visualización, el sistema despliega el toast: *"¿Deseas guardar esta cuenta como regla predeterminada para el proveedor RFC XXX?"* con botón de un clic.