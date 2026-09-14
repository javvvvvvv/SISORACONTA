# Reglas Maestras de Arquitectura y Stack Tecnológico (.NET Edition)

Este archivo define las reglas de ingeniería obligatorias para los agentes autónomos de Google Antigravity en este espacio de trabajo. Ningún agente debe introducir tecnologías, librerías o patrones arquitectónicos que contradigan estas directrices.

## 1. Stack Tecnológico Primario
- **Backend Framework**: .NET 9 / .NET 10 con ASP.NET Core Web API (Minimal APIs fuertemente tipadas o Controllers con mediador).
- **Lenguaje**: C# 13+ con `<Nullable>enable</Nullable>` e `ImplicitUsings` activados.
- **ORM / Persistencia**: Entity Framework Core 9+ (EF Core) con enfoque Code-First y migraciones continuas (`dotnet ef`).
- **Base de Datos**: PostgreSQL 16+ con proveedor `Npgsql.EntityFrameworkCore.PostgreSQL` (o SQL Server 2022+ con `Microsoft.EntityFrameworkCore.SqlServer`).
- **Motor XML y Fiscal**:
  - `System.Xml.Linq` (`XDocument`) y `System.Xml.XmlReader` para procesamiento en memoria y streaming de alto volumen.
  - `System.Xml.Schema.XmlSchemaSet` para validación estricta contra esquemas `.xsd` oficiales del SAT (Anexo 20 y Anexo 24).
- **Generación de Hojas de Cálculo**: `ClosedXML` o `EPPlus` en .NET para exportaciones de alto rendimiento con fórmulas aritméticas vivas y sin celdas combinadas.
- **Frontend Workstation**: Next.js 15 (App Router, TypeScript en modo estricto, Tailwind CSS), consumiendo la API de .NET mediante contratos OpenAPI generados automáticamente.
- **Data Grid Transaccional**: ag-Grid Enterprise o MUI X Data Grid virtualizado con renderizado a 60 fps.

## 2. Convenciones de Codificación en C#
- **Tipado Numérico y Monetario**: Queda estrictamente prohibido el uso de `float` o `double` para variables de saldo, cargos, abonos, tasas impositivas o cálculos de IVA. Todo importe monetario debe declararse como `decimal` (128 bits).
- **Inmutabilidad de Dominio**: Las entidades que representan hechos contables en firme deben utilizar tipos inmutables (`record`, propiedades con modificador `init` y colecciones de solo lectura `IReadOnlyCollection<T>`).
- **Asincronía y Cancelación**: Todas las operaciones de I/O, base de datos y validación de comprobantes deben ser asíncronas (`async/await`) y propagar un `CancellationToken`.

## 3. Principios de Ergonomía UI/UX y Front-End
- **Prohibición de Modales Obstructivos**: Las tareas recurrentes de captura de pólizas, reclasificación y auditoría de auxiliares no deben utilizar ventanas modales emergentes (`dialog`). Se debe emplear un layout en pantalla dividida (*split-screen*), paneles laterales colapsables y edición en línea (*inline editing*).
- **Navegación Guiada por Teclado (Keyboard-First)**: El 100% de la captura transaccional y cuadre de pólizas debe ser operable sin necesidad de usar el ratón.
- **Densidad de Información**: Emplear tipografía monoespaciada tabular para columnas numéricas (`Inter` / `JetBrains Mono` / `Roboto Mono`). Espaciado compacto que garantice la visualización de al menos 25 renglones simultáneos en resoluciones 1080p.
- **Semáforo Cromático Funcional**: Contraste certificado WCAG AAA. Verde esmeralda exclusivo para balances cuadrados y partidas conciliadas; carmesí para descuadres o proveedores catalogados como EFOS; azul para hipervínculos navegables (*drill-down*).

## 4. Invariantes de Integridad Contable
- **Inmutabilidad Transaccional**: Toda póliza en estado `Posted` (Asentada) o `Locked` (Cerrada) tiene prohibida la modificación mediante `UPDATE` o supresión física vía `DELETE`. Las correcciones se ejecutan exclusivamente mediante pólizas de reversión o sustitución formal.
- **Partida Doble Absoluta**: A nivel de entidad de dominio y capa de persistencia, la diferencia aritmética entre débitos y créditos debe ser igual a cero.
