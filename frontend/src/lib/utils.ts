import { type ClassValue, clsx } from "clsx";
import { twMerge } from "tailwind-merge";
import { format, parseISO, formatDistanceToNow } from "date-fns";
import { es } from "date-fns/locale";

// TailwindCSS utilities
export function cn(...inputs: ClassValue[]) {
  return twMerge(clsx(inputs));
}

// Currency formatting
export const formatCurrency = (
  value: number,
  currency: string = "MXN",
  locale: string = "es-MX"
) => {
  return new Intl.NumberFormat(locale, {
    style: "currency",
    currency,
    minimumFractionDigits: 2,
    maximumFractionDigits: 2,
  }).format(value);
};

export const parseCurrency = (value: string): number => {
  return parseFloat(value.replace(/[^\d.-]/g, ""));
};

// Number formatting
export const formatNumber = (
  value: number,
  decimals: number = 2,
  locale: string = "es-MX"
) => {
  return new Intl.NumberFormat(locale, {
    minimumFractionDigits: decimals,
    maximumFractionDigits: decimals,
  }).format(value);
};

export const formatPercent = (value: number, decimals: number = 2) => {
  return `${formatNumber(value * 100, decimals)}%`;
};

// Date formatting
export const formatDate = (date: string | Date, formatStr: string = "dd/MM/yyyy") => {
  try {
    const dateObj = typeof date === "string" ? parseISO(date) : date;
    return format(dateObj, formatStr, { locale: es });
  } catch {
    return "Fecha inválida";
  }
};

export const formatDateTime = (
  date: string | Date,
  formatStr: string = "dd/MM/yyyy HH:mm"
) => {
  try {
    const dateObj = typeof date === "string" ? parseISO(date) : date;
    return format(dateObj, formatStr, { locale: es });
  } catch {
    return "Fecha inválida";
  }
};

export const formatRelativeDate = (date: string | Date) => {
  try {
    const dateObj = typeof date === "string" ? parseISO(date) : date;
    return formatDistanceToNow(dateObj, { locale: es, addSuffix: true });
  } catch {
    return "Fecha inválida";
  }
};

// RFC formatting & validation
export const formatRFC = (rfc: string): string => {
  return rfc.toUpperCase().trim();
};

export const getRFCInitials = (rfc: string): string => {
  const formatted = formatRFC(rfc);
  return formatted.substring(0, 4).toUpperCase();
};

// Account number formatting
export const maskAccountNumber = (account: string): string => {
  if (account.length < 8) return account;
  const visible = account.substring(account.length - 4);
  const hidden = "*".repeat(account.length - 4);
  return `${hidden}${visible}`;
};

export const maskClabe = (clabe: string): string => {
  if (clabe.length < 8) return clabe;
  const visible = clabe.substring(clabe.length - 4);
  const hidden = "*".repeat(clabe.length - 4);
  return `${hidden}${visible}`;
};

// CLABE validation
export const validateClabe = (clabe: string): boolean => {
  if (clabe.length !== 18) return false;
  if (!/^\d{18}$/.test(clabe)) return false;

  // Calculate and verify check digit using CLABE algorithm
  const weights = [3, 7, 1, 3, 7, 1, 3, 7, 1, 3, 7, 1, 3, 7, 1, 3, 7];
  let checksum = 0;

  for (let i = 0; i < 17; i++) {
    const digit = parseInt(clabe[i], 10);
    const weight = weights[i];
    const product = (digit * weight) % 10;
    checksum += product;
  }

  const checkDigit = (10 - (checksum % 10)) % 10;
  return parseInt(clabe[17], 10) === checkDigit;
};

// Status badges
export const getStatusColor = (status: string) => {
  const statusLower = status.toLowerCase();
  const colorMap: Record<string, string> = {
    activo: "bg-green-100 text-green-800",
    inactivo: "bg-gray-100 text-gray-800",
    pendiente: "bg-yellow-100 text-yellow-800",
    completado: "bg-green-100 text-green-800",
    cancelado: "bg-red-100 text-red-800",
    rechazado: "bg-red-100 text-red-800",
    aprobado: "bg-green-100 text-green-800",
    revisión: "bg-blue-100 text-blue-800",
    borrador: "bg-gray-100 text-gray-800",
    pagado: "bg-green-100 text-green-800",
    vencido: "bg-red-100 text-red-800",
    parcial: "bg-orange-100 text-orange-800",
  };
  return colorMap[statusLower] || "bg-gray-100 text-gray-800";
};

export const getStatusLabel = (status: string): string => {
  const labels: Record<string, string> = {
    activo: "Activo",
    inactivo: "Inactivo",
    pendiente: "Pendiente",
    completado: "Completado",
    cancelado: "Cancelado",
    rechazado: "Rechazado",
    aprobado: "Aprobado",
    revisión: "En Revisión",
    borrador: "Borrador",
    pagado: "Pagado",
    vencido: "Vencido",
    parcial: "Parcial",
  };
  return labels[status.toLowerCase()] || status;
};

// Modal utilities
export const stopPropagation = (e: React.MouseEvent) => {
  e.stopPropagation();
};

// Form utilities
export const getFieldError = (
  errors: Record<string, any>,
  fieldName: string
): string | undefined => {
  return errors?.[fieldName]?.message;
};

// Keyboard shortcuts
export const isCtrlOrCmd = (e: KeyboardEvent): boolean => {
  return e.ctrlKey || e.metaKey;
};

export const isKeyCombo = (
  e: KeyboardEvent,
  key: string,
  ctrl: boolean = false,
  shift: boolean = false,
  alt: boolean = false
): boolean => {
  return (
    e.key === key &&
    (ctrl ? isCtrlOrCmd(e) : !isCtrlOrCmd(e)) &&
    e.shiftKey === shift &&
    e.altKey === alt
  );
};

// Pluralization
export const pluralize = (count: number, singular: string, plural?: string): string => {
  const pluralForm = plural || `${singular}s`;
  return count === 1 ? singular : pluralForm;
};

// Sleep utility
export const sleep = (ms: number) => new Promise((resolve) => setTimeout(resolve, ms));

// Retry utility
export async function retry<T>(
  fn: () => Promise<T>,
  maxAttempts: number = 3,
  delayMs: number = 1000
): Promise<T> {
  let lastError: Error;
  for (let i = 0; i < maxAttempts; i++) {
    try {
      return await fn();
    } catch (error) {
      lastError = error as Error;
      if (i < maxAttempts - 1) {
        await sleep(delayMs * (i + 1)); // exponential backoff
      }
    }
  }
  throw lastError!;
}

// Debounce
export function debounce<T extends (...args: any[]) => any>(
  func: T,
  wait: number
): (...args: Parameters<T>) => void {
  let timeout: NodeJS.Timeout | null = null;

  return function executedFunction(...args: Parameters<T>) {
    const later = () => {
      timeout = null;
      func(...args);
    };

    if (timeout) clearTimeout(timeout);
    timeout = setTimeout(later, wait);
  };
}

// Throttle
export function throttle<T extends (...args: any[]) => any>(
  func: T,
  limit: number
): (...args: Parameters<T>) => void {
  let inThrottle: boolean;

  return function (...args: Parameters<T>) {
    if (!inThrottle) {
      func(...args);
      inThrottle = true;
      setTimeout(() => (inThrottle = false), limit);
    }
  };
}
