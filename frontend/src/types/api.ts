// Global API Response Types

export interface ApiResponse<T> {
  success: boolean;
  data?: T;
  error?: string;
  message?: string;
  statusCode?: number;
}

export interface ApiListResponse<T> {
  items: T[];
  total: number;
  page: number;
  pageSize: number;
  totalPages: number;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
}

export interface ApiPaginationParams {
  page?: number;
  pageSize?: number;
  sortBy?: string;
  sortOrder?: "asc" | "desc";
  search?: string;
  filter?: Record<string, any>;
}

// Multi-tenancy
export interface Tenant {
  id: string;
  rfc: string;
  razonSocial: string;
  nombreComercial?: string;
  logo?: string;
}

// Banking Domain
export interface CuentaBancaria {
  id: string;
  entidadRfc: string;
  rfc: string;
  numeroCuenta: string;
  numeroClabe: string;
  nombreBanco: string;
  codigoBanco: string;
  moneda: string;
  tipoCuenta: string;
  titular: string;
  saldoInicial: number;
  saldoActual: number;
  fechaUltimaOperacion?: string;
  fechaApertura: string;
  fechaCierre?: string;
  activa: boolean;
  diaConciliacion: number;
}

export interface MovimientoBancario {
  id: string;
  cuentaBancariaId: string;
  polizaId?: string;
  tipo: string;
  referencia: string;
  descripcion: string;
  fechaMovimiento: string;
  fechaValor: string;
  moneda: string;
  monto: number;
  comisiones: number;
  impuestosRetenidos: number;
  saldoAnterior: number;
  saldoActual: number;
  nombreTercero?: string;
  rfcTercero?: string;
  conciliado: boolean;
}

export interface ConciliacionBancaria {
  id: string;
  cuentaBancariaId: string;
  fechaInicio: string;
  fechaFin: string;
  fechaConciliacion: string;
  saldoSistema: number;
  saldoBanco: number;
  diferencia: number;
  estado: "Pendiente" | "Conciliado" | "Diferencias" | "Revisión";
  conciliada: boolean;
}

// Terceros (Suppliers & Customers)
export interface Proveedor {
  id: string;
  rfc: string;
  razonSocial: string;
  nombreComercial?: string;
  correo: string;
  telefono: string;
  calle: string;
  numeroExterior: string;
  numeroInterior?: string;
  colonia: string;
  municipio: string;
  estado: string;
  codigoPostal: string;
  pais: string;
  activo: boolean;
  saldoActual: number;
  diasCredito: number;
}

export interface Cliente {
  id: string;
  rfc: string;
  razonSocial: string;
  nombreComercial?: string;
  correo: string;
  telefono: string;
  calle: string;
  numeroExterior: string;
  numeroInterior?: string;
  colonia: string;
  municipio: string;
  estado: string;
  codigoPostal: string;
  pais: string;
  activo: boolean;
  saldoActual: number;
  saldoVencido: number;
  diasCredito: number;
}

// Chart of Accounts
export interface CatCuenta {
  id: string;
  entidadRfc: string;
  codigoCuenta: string;
  nombre: string;
  nivel: number;
  naturaleza: "D" | "A";
  cuentaPadreId?: string;
  permiteMovimientos: boolean;
  monedaId: string;
  activa: boolean;
}

// Accounting Documents
export interface Poliza {
  id: string;
  entidadRfc: string;
  folio: number;
  tipo: string;
  concepto: string;
  fecha: string;
  estado: string;
  total: number;
  detalles: PolizaDetalle[];
}

export interface PolizaDetalle {
  id: string;
  polizaId: string;
  cuentaId: string;
  cargo: number;
  abono: number;
  concepto: string;
  orden: number;
}

// Orders
export interface OrdenCompra {
  id: string;
  folio: string;
  fechaEmision: string;
  proveedorId: string;
  total: number;
  estado: string;
}

export interface OrdenVenta {
  id: string;
  folio: string;
  fechaEmision: string;
  clienteId: string;
  total: number;
  estado: string;
}

// Invoices (CFDI)
export interface Factura {
  id: string;
  folio: string;
  serie: string;
  fechaEmision: string;
  tipo: string;
  uuidCfdi: string;
  total: number;
  estado: string;
}

// Error Response
export interface ErrorResponse {
  statusCode: number;
  message: string;
  errors?: Record<string, string[]>;
  timestamp?: string;
  path?: string;
}
