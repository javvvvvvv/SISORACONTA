import { z } from "zod";

// Shared validators
export const uuidSchema = z.string().uuid();
export const emailSchema = z.string().email("Email inválido");
export const phoneSchema = z.string().regex(/^[\d\s\-\+\(\)]+$/, "Formato de teléfono inválido");
export const rfcSchema = z
  .string()
  .regex(/^[A-ZÑ&]{3,4}\d{6}(?:[A-Z0-9]{3})?$/, "RFC inválido");

export const currencySchema = z.number().nonnegative("El monto debe ser positivo");
export const accountNumberSchema = z.string().min(10, "Número de cuenta inválido");
export const clabeSchema = z
  .string()
  .length(18, "CLABE debe tener 18 dígitos")
  .regex(/^\d{18}$/, "CLABE debe contener solo dígitos");

// Banking
export const cuentaBancariaSchema = z.object({
  rfc: rfcSchema,
  numeroCuenta: accountNumberSchema,
  numeroClabe: clabeSchema,
  nombreBanco: z.string().min(1, "El nombre del banco es requerido"),
  codigoBanco: z.string().length(3, "Código de banco debe tener 3 dígitos"),
  moneda: z.enum(["MXN", "USD", "EUR", "CAD", "GBP"]),
  tipoCuenta: z.enum(["Checking", "Savings", "Credit"]),
  titular: z.string().min(1, "El titular es requerido"),
  saldoInicial: currencySchema,
  activa: z.boolean().default(true),
  diaConciliacion: z.number().int().min(1).max(31),
  fechaApertura: z.string().datetime(),
});

export type CuentaBancariaFormData = z.infer<typeof cuentaBancariaSchema>;

export const movimientoBancarioSchema = z.object({
  cuentaBancariaId: uuidSchema,
  tipo: z.enum(["Deposito", "Retiro", "Transferencia", "Cheque", "Comisión"]),
  referencia: z.string().min(1, "La referencia es requerida"),
  descripcion: z.string().min(1, "La descripción es requerida"),
  fechaMovimiento: z.string().datetime(),
  moneda: z.enum(["MXN", "USD", "EUR"]),
  monto: currencySchema,
  comisiones: currencySchema.default(0),
  nombreTercero: z.string().optional(),
  rfcTercero: rfcSchema.optional(),
});

export type MovimientoBancarioFormData = z.infer<typeof movimientoBancarioSchema>;

// Terceros
export const proveedorSchema = z.object({
  rfc: rfcSchema,
  razonSocial: z.string().min(1, "La razón social es requerida"),
  nombreComercial: z.string().optional(),
  correo: emailSchema,
  telefono: phoneSchema,
  calle: z.string().min(1, "La calle es requerida"),
  numeroExterior: z.string().min(1, "El número exterior es requerido"),
  numeroInterior: z.string().optional(),
  colonia: z.string().min(1, "La colonia es requerida"),
  municipio: z.string().min(1, "El municipio es requerido"),
  estado: z.string().min(1, "El estado es requerido"),
  codigoPostal: z.string().regex(/^\d{5}$/, "Código postal debe tener 5 dígitos"),
  pais: z.string().default("México"),
  diasCredito: z.number().int().min(0).default(0),
  limiteCredito: currencySchema.default(0),
});

export type ProveedorFormData = z.infer<typeof proveedorSchema>;

export const clienteSchema = proveedorSchema.extend({
  tipoCliente: z.enum(["Empresa", "PersonaFisica", "Extranjero"]).default("Empresa"),
});

export type ClienteFormData = z.infer<typeof clienteSchema>;

// Chart of Accounts
export const catCuentaSchema = z.object({
  codigoCuenta: z
    .string()
    .regex(/^\d{1,3}(?:\.\d{1,3})*$/, "Formato de código de cuenta inválido"),
  nombre: z.string().min(1, "El nombre de la cuenta es requerido"),
  naturaleza: z.enum(["D", "A"], {
    errorMap: () => ({ message: "La naturaleza debe ser Deudora (D) o Acreedora (A)" }),
  }),
  nivel: z.number().int().min(1).max(6),
  cuentaPadreId: uuidSchema.optional(),
  permiteMovimientos: z.boolean().default(true),
  monedaId: z.enum(["MXN", "USD", "EUR"]).default("MXN"),
  activa: z.boolean().default(true),
});

export type CatCuentaFormData = z.infer<typeof catCuentaSchema>;

// Pólizas
export const polizaDetalleSchema = z.object({
  cuentaId: uuidSchema,
  cargo: currencySchema.default(0),
  abono: currencySchema.default(0),
  concepto: z.string().optional(),
});

export const polizaSchema = z.object({
  fecha: z.string().datetime(),
  tipo: z.enum(["Diario", "Ingresos", "Egresos", "Bancos", "Periódica"]),
  concepto: z.string().min(1, "El concepto es requerido"),
  detalles: z
    .array(polizaDetalleSchema)
    .min(2, "Debe tener al menos 2 líneas (cargo y abono)")
    .refine(
      (detalles) => {
        const totalCargos = detalles.reduce((sum, d) => sum + d.cargo, 0);
        const totalAbonos = detalles.reduce((sum, d) => sum + d.abono, 0);
        return Math.abs(totalCargos - totalAbonos) < 0.01; // floating point tolerance
      },
      { message: "Los cargos y abonos no están equilibrados" }
    ),
});

export type PolizaFormData = z.infer<typeof polizaSchema>;

// Orders
export const ordenCompraDetalleSchema = z.object({
  descripcion: z.string().min(1, "La descripción es requerida"),
  cantidad: z.number().positive("La cantidad debe ser positiva"),
  precioUnitario: currencySchema,
  porcentajeDescuento: z.number().min(0).max(100).default(0),
});

export const ordenCompraSchema = z.object({
  proveedorId: uuidSchema,
  fechaEmision: z.string().datetime(),
  fechaEntregaEsperada: z.string().datetime(),
  diasCredito: z.number().int().min(0).default(0),
  moneda: z.enum(["MXN", "USD", "EUR"]).default("MXN"),
  detalles: z.array(ordenCompraDetalleSchema).min(1, "Debe agregar al menos un producto"),
});

export type OrdenCompraFormData = z.infer<typeof ordenCompraSchema>;

// Common validation functions
export function validateRFC(rfc: string): boolean {
  return rfcSchema.safeParse(rfc).success;
}

export function validateEmail(email: string): boolean {
  return emailSchema.safeParse(email).success;
}

export function validateClabe(clabe: string): boolean {
  return clabeSchema.safeParse(clabe).success;
}

export function validateBalance(cargos: number[], abonos: number[]): boolean {
  const totalCargos = cargos.reduce((a, b) => a + b, 0);
  const totalAbonos = abonos.reduce((a, b) => a + b, 0);
  return Math.abs(totalCargos - totalAbonos) < 0.01;
}
