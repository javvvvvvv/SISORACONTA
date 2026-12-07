"use client";

import useSWR, { SWRConfiguration } from "swr";
import { apiClient } from "@/lib/api";
import { ApiListResponse, Poliza, ApiPaginationParams } from "@/types/api";

interface UsePolizasOptions extends Omit<SWRConfiguration, "fetcher"> {
  params?: ApiPaginationParams;
}

export const usePolizas = (options?: UsePolizasOptions) => {
  return useSWR(
    ["/contabilidad/polizas", options?.params],
    async () => {
      const result = await apiClient.getPolizas(options?.params);
      return result as ApiListResponse<Poliza>;
    },
    {
      revalidateOnFocus: false,
      dedupingInterval: 5000,
      ...options,
    }
  );
};

export const usePoliza = (id: string | null) => {
  return useSWR(
    id ? `/contabilidad/polizas/${id}` : null,
    async () => {
      if (!id) return null;
      const result = await apiClient.getPoliza(id);
      return result.data;
    }
  );
};

export const useCreatePoliza = () => {
  return async (data: any) => {
    return apiClient.crearPoliza(data);
  };
};

export const useUpdatePoliza = () => {
  return async (id: string, data: any) => {
    return apiClient.actualizarPoliza(id, data);
  };
};

export const useDeletePoliza = () => {
  return async (id: string) => {
    return apiClient.eliminarPoliza(id);
  };
};
