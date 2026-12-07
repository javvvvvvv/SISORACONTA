import axios, { AxiosInstance, AxiosError } from "axios";
import { ApiResponse, ApiListResponse, ApiPaginationParams, ErrorResponse } from "@/types/api";

const API_BASE_URL = process.env.NEXT_PUBLIC_API_URL || "http://localhost:5000/api";

class ApiClient {
  private client: AxiosInstance;
  private tenantRfc: string | null = null;

  constructor(baseURL: string = API_BASE_URL) {
    this.client = axios.create({
      baseURL,
      timeout: 30000,
      headers: {
        "Content-Type": "application/json",
      },
    });

    // Request interceptor: Add tenant header
    this.client.interceptors.request.use((config) => {
      if (this.tenantRfc) {
        config.headers["X-Tenant-RFC"] = this.tenantRfc;
      }
      return config;
    });

    // Response interceptor: Handle errors
    this.client.interceptors.response.use(
      (response) => response,
      (error: AxiosError) => {
        return Promise.reject(this.handleError(error));
      }
    );
  }

  setTenant(rfc: string) {
    this.tenantRfc = rfc;
  }

  getTenant(): string | null {
    return this.tenantRfc;
  }

  private handleError(error: AxiosError): ErrorResponse {
    const defaultError: ErrorResponse = {
      statusCode: error.status || 500,
      message: error.message || "Error desconocido",
    };

    if (error.response?.data) {
      return {
        ...(error.response.data as ErrorResponse),
        statusCode: error.response.status,
      };
    }

    return defaultError;
  }

  // Generic methods
  async get<T>(
    url: string,
    params?: Record<string, any>
  ): Promise<ApiResponse<T>> {
    const response = await this.client.get<ApiResponse<T>>(url, { params });
    return response.data;
  }

  async list<T>(
    url: string,
    pagination?: ApiPaginationParams
  ): Promise<ApiListResponse<T>> {
    const response = await this.client.get<ApiListResponse<T>>(url, {
      params: pagination,
    });
    return response.data;
  }

  async post<T>(url: string, data?: any): Promise<ApiResponse<T>> {
    const response = await this.client.post<ApiResponse<T>>(url, data);
    return response.data;
  }

  async put<T>(url: string, data: any): Promise<ApiResponse<T>> {
    const response = await this.client.put<ApiResponse<T>>(url, data);
    return response.data;
  }

  async delete<T>(url: string): Promise<ApiResponse<T>> {
    const response = await this.client.delete<ApiResponse<T>>(url);
    return response.data;
  }

  async patch<T>(url: string, data: any): Promise<ApiResponse<T>> {
    const response = await this.client.patch<ApiResponse<T>>(url, data);
    return response.data;
  }

  // Banking endpoints
  async getBancos() {
    return this.list("/bancos");
  }

  async getBanco(id: string) {
    return this.get(`/bancos/${id}`);
  }

  async crearBanco(data: any) {
    return this.post("/bancos", data);
  }

  async actualizarBanco(id: string, data: any) {
    return this.put(`/bancos/${id}`, data);
  }

  async eliminarBanco(id: string) {
    return this.delete(`/bancos/${id}`);
  }

  // Accounts endpoints
  async getCuentas(params?: ApiPaginationParams) {
    return this.list("/cuentas", params);
  }

  async getCuenta(id: string) {
    return this.get(`/cuentas/${id}`);
  }

  async crearCuenta(data: any) {
    return this.post("/cuentas", data);
  }

  async actualizarCuenta(id: string, data: any) {
    return this.put(`/cuentas/${id}`, data);
  }

  async eliminarCuenta(id: string) {
    return this.delete(`/cuentas/${id}`);
  }

  // Pólizas endpoints
  async getPolizas(params?: ApiPaginationParams) {
    return this.list("/contabilidad/polizas", params);
  }

  async getPoliza(id: string) {
    return this.get(`/contabilidad/polizas/${id}`);
  }

  async crearPoliza(data: any) {
    return this.post("/contabilidad/polizas", data);
  }

  async actualizarPoliza(id: string, data: any) {
    return this.put(`/contabilidad/polizas/${id}`, data);
  }

  async eliminarPoliza(id: string) {
    return this.delete(`/contabilidad/polizas/${id}`);
  }

  // Proveedores endpoints
  async getProveedores(params?: ApiPaginationParams) {
    return this.list("/proveedores", params);
  }

  async getProveedor(id: string) {
    return this.get(`/proveedores/${id}`);
  }

  async crearProveedor(data: any) {
    return this.post("/proveedores", data);
  }

  async actualizarProveedor(id: string, data: any) {
    return this.put(`/proveedores/${id}`, data);
  }

  async eliminarProveedor(id: string) {
    return this.delete(`/proveedores/${id}`);
  }

  // Clientes endpoints
  async getClientes(params?: ApiPaginationParams) {
    return this.list("/clientes", params);
  }

  async getCliente(id: string) {
    return this.get(`/clientes/${id}`);
  }

  async crearCliente(data: any) {
    return this.post("/clientes", data);
  }

  async actualizarCliente(id: string, data: any) {
    return this.put(`/clientes/${id}`, data);
  }

  async eliminarCliente(id: string) {
    return this.delete(`/clientes/${id}`);
  }
}

// Export singleton instance
export const apiClient = new ApiClient();

// Hook for components
import { useCallback } from "react";

export function useApi() {
  const setTenant = useCallback((rfc: string) => {
    apiClient.setTenant(rfc);
  }, []);

  return {
    api: apiClient,
    setTenant,
  };
}
