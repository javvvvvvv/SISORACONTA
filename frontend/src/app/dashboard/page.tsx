"use client";

import React from 'react';
import { useTenant } from '@/components/TenantContext';
import { TrendingUp, Users, Activity, FileText } from 'lucide-react';

export default function DashboardPage() {
  const { empresaActiva } = useTenant();
  const tenantRfc = empresaActiva?.rfc || 'Desconocido';

  return (
    <div className="flex flex-col gap-6">
      <div className="flex justify-between items-end">
        <div>
          <h1 className="text-2xl font-bold text-gray-800">Dashboard</h1>
          <p className="text-gray-500 text-sm mt-1">Resumen general operativo de {empresaActiva?.razonSocial}</p>
        </div>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-4 gap-4">
        {[
          { title: "Ventas del Mes", amount: "$1,245,000", icon: TrendingUp, color: "text-green-600" },
          { title: "Gastos Operativos", amount: "$824,000", icon: Activity, color: "text-blue-600" },
          { title: "Pólizas Procesadas", amount: "452", icon: FileText, color: "text-orange-600" },
          { title: "Nómina (Empleados)", amount: "42", icon: Users, color: "text-purple-600" },
        ].map(kpi => (
          <div key={kpi.title} className="bg-white rounded-xl shadow-sm border p-5 flex items-center justify-between">
            <div>
              <p className="text-sm text-gray-500 font-medium mb-1">{kpi.title}</p>
              <h3 className="text-xl font-bold text-gray-900">{kpi.amount}</h3>
            </div>
            <kpi.icon size={32} className={`opacity-80 ${kpi.color}`} />
          </div>
        ))}
      </div>

      <div className="bg-white rounded-xl shadow-sm border p-8 flex flex-col items-center justify-center min-h-[300px]">
        <h2 className="text-lg font-bold text-gray-400">Gráfico de Flujo de Efectivo (Próximamente)</h2>
        <p className="text-gray-400 mt-2 text-sm max-w-md text-center">Navegue a través del menú lateral para consultar Pólizas, Bancos, Declaraciones Anuales o Reportería Financiera de {tenantRfc}.</p>
      </div>
    </div>
  );
}
