# Sistema Contable y Fiscal Corporativo en .NET (Agent-First Architecture)

Plataforma de alta velocidad transaccional para contabilidad continua, fiscalización del SAT y conciliación de tres vías desarrollada con **Google Antigravity** bajo el estándar de **Desarrollo Guiado por Especificaciones (Spec-Driven Development)**.

## Especificaciones de Arquitectura (SSOT)
- `.antigravity/rules.md`: Stack .NET 9+, Entity Framework Core, PostgreSQL, reglas ergonómicas de alta densidad y control por teclado.
- `specs/01_architecture_fsm.md`: Máquina de estados finitos (FSM), modelos Code-First de C#, interceptor de inmutabilidad y pista de auditoría.
- `specs/02_sat_cfdi_engine.md`: Parser streaming de CFDI 4.0 con `System.Xml.Linq`, contabilizador de provisiones PPD, traspaso de IVA por REP 2.0 y monitor de EFOS (Art. 69-B CFF).
- `specs/03_ui_polizas_grid.md`: Pantalla dividida (Split-Screen), cuadrícula ag-Grid, atajos de teclado y evaluador de operaciones aritméticas en celda.
- `specs/04_reconciliation_3way.md`: Motor de conciliación algorítmica de tres vías (Bancos, Libros y CFDI) con puntuación ponderada y matching difuso.
- `specs/05_reports_catalog.md`: Generador XML del Anexo 24 del SAT, navegación drill-down de 3 niveles y exportador limpio a Excel sin celdas combinadas.

## Instrucciones para Construir con Google Antigravity
1. Inicia Google Antigravity en tu entorno.
2. Abre la carpeta raíz `sistema-contable` mediante **File -> Open Folder**.
3. Abre el **Agent Pane** (`Ctrl + Shift + A`).
4. Ejecuta los prompts maestros secuenciales en el orden indicado.
