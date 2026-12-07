"use client";

import useSWR, { SWRConfiguration, SWRResponse } from "swr";
import { apiClient } from "@/lib/api";
import { ApiListResponse, CatCuenta, ApiPaginationParams } from "@/types/api";

interface UseCuentasOptions extends Omit<SWRConfiguration, "fetcher"> {
  params?: ApiPaginationParams;
}

export const useCuentas = (
  options?: UseCuentasOptions
): SWRResponse<ApiListResponse<CatCuenta>, Error> => {
  return useSWR(
    ["/cuentas", options?.params],
    async () => {
      const result = await apiClient.getCuentas(options?.params);
      return result as ApiListResponse<CatCuenta>;
    },
    {
      revalidateOnFocus: false,
      dedupingInterval: 5000,
      focusThrottleInterval: 300000, // 5 minutes
      ...options,
    }
  );
};

export const useCuenta = (id: string | null) => {
  return useSWR(
    id ? `/cuentas/${id}` : null,
    async () => {
      if (!id) return null;
      const result = await apiClient.getCuenta(id);
      return result.data;
    }
  );
};

export const useCreateCuenta = () => {
  return async (data: any) => {
    return apiClient.crearCuenta(data);
  };
};

export const useUpdateCuenta = () => {
  return async (id: string, data: any) => {
    return apiClient.actualizarCuenta(id, data);
  };
};

export const useDeleteCuenta = () => {
  return async (id: string) => {
    return apiClient.eliminarCuenta(id);
  };
};
