# Especificación: App Shell, Autenticación, Selector de Empresas y Colaboración

## 1. Arquitectura de Autenticación y Layout Global (Next.js 15)

### A. Pantalla de Inicio de Sesión (`/login`)
- **Diseño Visual**: Pantalla dividida elegante en modo claro/oscuro. Panel izquierdo con métricas operativas y branding corporativo; panel derecho con formulario limpio de acceso.
- **Campos**: Correo institucional, contraseña, selector de entorno y botón para inicio de sesión con token JWT emitido por ASP.NET Core Identity / .NET 9 Web API.
- **Persistencia**: Manejo de sesión mediante cookies seguras HTTP-only y almacenamiento en memoria del token para interceptores de llamadas API.

### B. Header Persistente y Selector Global de Empresa (Company Switcher)
- **Top Bar (56px)**:
  - **Selector de Empresa / RFC**: Componente desplegable con buscador rápido (`Cmd + E` o `Ctrl + E`). Muestra logotipo de la compañía, Razón Social, RFC y régimen tributario. Al cambiar de empresa, conmuta el contexto global (`TenantContext`) y actualiza el encabezado `X-Tenant-RFC` en menos de 200 ms sin recargar la página.
  - **Selector de Ejercicio y Periodo Activo**: Desplegable con el año fiscal y mes en curso (1 al 12, y 13 para cierre), con indicador visual si el periodo está `ABIERTO` (verde) o `BLOQUEADO / CERRADO` (rojo).
  - **Buscador Global (`Cmd + K` / `Ctrl + K`)**: Paleta universal para saltar a cualquier póliza, cuenta del catálogo, cliente o reporte.
  - **Centro de Notificaciones y Alertas Fiscales**: Campana con contador de comprobantes cancelados en el SAT, proveedores en lista 69-B y tareas vencidas.
  - **Drawer de Colaboración y Chat**: Botón de acceso directo al chat de equipo y panel de tareas.
  - **Perfil de Usuario**: Avatar con rol activo (`Contador General`, `Auxiliar`, `Auditor`) y opción de cierre de sesión.

### C. Sidebar de Navegación Jerárquica (Hub de Herramientas)
Menú lateral colapsable (64px colapsado / 250px expandido) organizado en 8 grandes módulos con badges de acceso rápido:

1. **Dashboard Financiero**: Resumen de liquidez, semáforo de riesgo fiscal SAT, comprobantes del mes y KPIs.
2. **Pólizas & Contabilidad**:
   - Estación de Captura de Pólizas (Split-Screen).
   - Contabilizador Dinámico de CFDI (Importador masivo).
   - Catálogo de Pólizas Modelo y Predefinidas.
   - Reclasificador Masivo de Movimientos.
   - Pólizas de Cierre y Traspasos.
3. **Catálogo & Cuentas**:
   - Árbol Jerárquico del Catálogo de Cuentas.
   - Mapeo de Códigos Agrupadores SAT (Anexo 24).
   - Catálogo de Centros de Costos y Proyectos.
   - Catálogo de Monedas y Tipos de Cambio Banxico.
4. **Tesorería & Conciliación**:
   - Conciliación Bancaria Algorítmica de 3 Vías.
   - Importador de Extractos Bancarios (CSV / PDF / API).
   - Emisor Masivo de Complementos de Recepción de Pagos (REP 2.0).
   - Dispersión Bancaria y Control de Chequeras.
5. **Auditoría & Fiscal SAT**:
   - Papel de Trabajo Definitivo de IVA y Flujo de Efectivo.
   - Generador y Validador de la DIOT (Formato A-29).
   - Monitor de Listas Negras (EFOS - Art. 69-B del CFF).
   - Balanza de Comprobación XML del SAT (Mes 1 al 13).
   - Cédulas de Retenciones de ISR e IVA a Terceros.
6. **Activos Fijos & Costos**:
   - Expedientes de Activos y Depreciación Contable NIF C-6.
   - Cédula Fiscal Anual de Deducción de Inversiones con INPC.
   - Inventarios Perpetuos, Valuación Kardex (PEPS / Promedio) y Costo de Ventas.
7. **Reportes & Estados Financieros**:
   - Balance General Clasificado (NIF B-6) con Drill-Down.
   - Estado de Resultados Integral (NIF B-3) Multidimensional.
   - Estado de Flujos de Efectivo (Método Directo e Indirecto).
   - Balanza de Comprobación Multinivel Virtualizada.
   - Libros Auxiliares Analíticos y Diarios Transaccionales.
   - Exportador Limpio a Hojas de Cálculo (ClosedXML).
8. **Equipo & Práctica Contable**:
   - Chat Interno y Canales de Discusión.
   - Gestor de Tareas y Checklists de Cierre Fiscal.
   - Medición de Tiempos y Rentabilidad por Cliente (Timesheets).
   - Portal de Autoservicio para Clientes del Despacho.

---

## 2. Sistema de Colaboración, Tareas y Comentarios Contextuales

### A. Entidades de Colaboración en C# (.NET Core)

```csharp
namespace SistemaContable.Domain.Entities;

public enum TipoDestinoComentario
{
    Poliza = 1,
    RenglonPartida = 2,
    CuentaContable = 3,
    ReporteFinanciero = 4,
    MovimientoBancario = 5,
    DocumentoCfdi = 6
}

public class ComentarioContextual
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string EntidadRfc { get; set; }
    public TipoDestinoComentario DestinoTipo { get; set; }
    public required string DestinoId { get; set; } // UUID de póliza, cuenta o reporte
    public Guid UsuarioId { get; set; }
    public required string NombreUsuario { get; set; }
    public required string Mensaje { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public bool Resuelto { get; set; } = false;
    public Guid? ResueltoPorUsuarioId { get; set; }
    
    // Soporte de hilos de conversación
    public Guid? ComentarioPadreId { get; set; }
    public ICollection<ComentarioContextual> Respuestas { get; set; } = new List<ComentarioContextual>();
}

public enum EstadoTareaFiscal
{
    Pendiente = 1,
    EnProceso = 2,
    EnRevision = 3,
    Completada = 4,
    Rechazada = 5
}

public class TareaColaborativa
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string EntidadRfc { get; set; }
    public required string Titulo { get; set; }
    public string? Descripcion { get; set; }
    public EstadoTareaFiscal Estado { get; set; } = EstadoTareaFiscal.Pendiente;
    public DateTime FechaLimite { get; set; }
    public Guid AsignadoAUsuarioId { get; set; }
    public Guid CreadoPorUsuarioId { get; set; }
    public string? EnlaceDirectoModulo { get; set; } // Ruta a la póliza o reporte asociado
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}

public class MensajeChatInterno
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string? CanalNombre { get; set; } // "General", "Cierre Fiscal", o el RFC de la empresa
    public Guid UsuarioEmisorId { get; set; }
    public required string NombreEmisor { get; set; }
    public required string Contenido { get; set; }
    public DateTimeOffset Timestamp { get; set; } = DateTimeOffset.UtcNow;
}
```

### B. Hilos de Comentarios Anclados en Pantallas (Contextual Thread Drawer)
- Al lado de cada póliza, renglón de balance, balanza de comprobación o comprobante fiscal, existirá un icono discreto de comentario con contador (`💬 3`).
- Al hacer clic, se abre un panel lateral deslizable (*Drawer*) sin salir del reporte:
  - Muestra el historial de mensajes de los auditores y auxiliares.
  - Permite escribir preguntas, adjuntar observaciones y marcar comentarios como `Resuelto`.
  - Soporte de menciones con `@nombre` que disparan notificaciones en tiempo real al usuario mencionado.

### C. Chat Interno y Gestor de Tareas de Cierre
- Chat en tiempo real impulsado por SignalR organizado por canales:
  - Canal General de la Firma / Empresa.
  - Canal temático por cliente (filtrado por RFC).
- Tablero de Tareas integrado:
  - Lista de verificación para el cierre mensual (ej. *"Conciliar cuenta de Banorte"*, *"Revisar pólizas de gastos sin CFDI"*, *"Presentar Balanza XML"*).
  - Los supervisores pueden aprobar o rechazar tareas con notas explicativas.