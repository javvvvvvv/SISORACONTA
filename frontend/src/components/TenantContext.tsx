"use client";

import React, { createContext, useContext, useState, ReactNode } from 'react';

type Empresa = {
  rfc: string;
  razonSocial: string;
  regimen: string;
};

type TenantContextType = {
  empresas: Empresa[];
  empresaActiva: Empresa | null;
  setEmpresaActiva: (empresa: Empresa) => void;
  ejercicio: number;
  setEjercicio: (ejercicio: number) => void;
  periodo: number; // 1-13
  setPeriodo: (periodo: number) => void;
  periodoBloqueado: boolean;
};

const TenantContext = createContext<TenantContextType | undefined>(undefined);

export const TenantProvider = ({ children }: { children: ReactNode }) => {
  const [empresas] = useState<Empresa[]>([
    { rfc: "AAA010101AAA", razonSocial: "Empresa de Prueba S.A.", regimen: "General de Ley Personas Morales" },
    { rfc: "BBB020202BBB", razonSocial: "Filial Operativa S.C.", regimen: "Régimen Simplificado de Confianza" }
  ]);
  
  const [empresaActiva, setEmpresaActiva] = useState<Empresa | null>(null);
  const [ejercicio, setEjercicio] = useState(2026);
  const [periodo, setPeriodo] = useState(9); // Septiembre
  
  // Lógica ficticia: Periodos anteriores al mes actual bloqueados
  const periodoBloqueado = periodo < 9;

  return (
    <TenantContext.Provider value={{
      empresas,
      empresaActiva,
      setEmpresaActiva,
      ejercicio,
      setEjercicio,
      periodo,
      setPeriodo,
      periodoBloqueado
    }}>
      {children}
    </TenantContext.Provider>
  );
};

export const useTenant = () => {
  const context = useContext(TenantContext);
  if (context === undefined) throw new Error("useTenant must be used within TenantProvider");
  return context;
};
