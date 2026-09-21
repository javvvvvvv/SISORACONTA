# Especificación: Visor de XML, Descarga Masiva y Formateo de Estados Financieros

## 1. Herramienta: Visor y Descargador de XML SAT
- **Pantalla `/fiscal/visor-xml`**: 
  - Interfaz para solicitar y consultar descargas masivas del Web Service del SAT por rango de fechas (emitidos y recibidos).
  - Botón de "Sincronización" que indexe los XML en la base de datos PostgreSQL.
- **Visor en Código y Gráfico**:
  - Al seleccionar un XML descargado o subido, la pantalla debe dividirse para mostrar:
    1. Representación gráfica (Factura impresa legible).
    2. Visor de código interactivo (Árbol XML colapsable), permitiendo inspeccionar nodos complejos de complementos como Pagos20 de forma amigable a nivel técnico.

## 2. Corrección Visual de Estados Financieros (Estricto NIF)
- **Formateo Contable Profesional**: Los reportes en `/reportes/balance-general` y `/reportes/estado-resultados` deben cumplir rigurosamente las Normas de Información Financiera.
- **Reglas Visuales Obligatorias**:
  - **Sangría Jerárquica (Indentation)**: Las subcuentas deben tener un margen izquierdo escalonado (15px por nivel) para distinguir de inmediato Rubro > Cuenta de Mayor > Subcuenta.
  - **Líneas de Totales**: Doble línea inferior o línea superior remarcada antes de declarar un subtotal.
  - **Alineación Tipográfica**: Todos los importes numéricos deben estar rígidamente alineados a la derecha usando tipografía monoespaciada tabular (`font-variant-numeric: tabular-nums`) para que las unidades y decimales formen columnas matemáticamente perfectas.
  - **Firmas**: Espacios generados automáticamente al pie de página para las firmas del Representante Legal, Auditor y Contador General (preparados para `@media print`).