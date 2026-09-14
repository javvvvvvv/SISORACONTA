"use client";

import React from 'react';
import Link from 'next/link';
import { 
  BarChart2, 
  PieChart, 
  FileSpreadsheet, 
  BookOpen, 
  Landmark, 
  Calculator,
  ArrowRight
} from 'lucide-react';

const REPORTES = [
  { id: 'balance-general', nombre: 'Balance General (NIF B-6)', desc: 'Situación financiera clasificada por circulante/no circulante.', icono: Landmark, color: 'text-indigo-600', bg: 'bg-indigo-100' },
  { id: 'estado-resultados', nombre: 'Estado de Resultados (NIF B-3)', desc: 'Integral con márgenes de utilidad operativa y neta.', icono: PieChart, color: 'text-emerald-600', bg: 'bg-emerald-100' },
  { id: 'balanza-comprobacion', nombre: 'Balanza de Comprobación', desc: 'Saldos iniciales, cargos, abonos y finales (Anexo 24).', icono: FileSpreadsheet, color: 'text-blue-600', bg: 'bg-blue-100' },
  { id: 'auxiliares', nombre: 'Auxiliares de Mayor', desc: 'Detalle transaccional de cada póliza afectando una cuenta.', icono: BookOpen, color: 'text-orange-600', bg: 'bg-orange-100' },
  { id: 'iva-diot', nombre: 'Cédula de IVA / DIOT', desc: 'Análisis de flujo de efectivo y base gravable para el SAT.', icono: BarChart2, color: 'text-purple-600', bg: 'bg-purple-100' },
  { id: 'deduccion-inversiones', nombre: 'Depreciación e Inversiones', desc: 'Cédula de depreciación con actualización de INPC.', icono: Calculator, color: 'text-rose-600', bg: 'bg-rose-100' },
];

export default function ReportesHubPage() {
  return (
    <div className="h-full flex flex-col gap-6">
      <div className="flex flex-col gap-1">
        <h1 className="text-2xl font-bold text-gray-800">Centro de Reportería Financiera</h1>
        <p className="text-sm text-gray-500">Selecciona el reporte analítico a consultar. Todos operan bajo esquemas NIF y fiscales del SAT.</p>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
        {REPORTES.map((r) => (
          <Link href={`/reportes/${r.id}`} key={r.id}>
            <div className="bg-white p-6 rounded-2xl border shadow-sm hover:shadow-md transition-shadow cursor-pointer h-full flex flex-col group">
              <div className={`w-12 h-12 rounded-xl flex items-center justify-center mb-4 ${r.bg}`}>
                <r.icono className={r.color} size={24} />
              </div>
              <h2 className="text-lg font-bold text-gray-800 mb-2">{r.nombre}</h2>
              <p className="text-sm text-gray-500 flex-1">{r.desc}</p>
              
              <div className="mt-4 flex items-center gap-2 text-sm font-semibold text-blue-600 opacity-80 group-hover:opacity-100 transition-opacity">
                Generar Reporte <ArrowRight size={16} />
              </div>
            </div>
          </Link>
        ))}
      </div>
    </div>
  );
}
