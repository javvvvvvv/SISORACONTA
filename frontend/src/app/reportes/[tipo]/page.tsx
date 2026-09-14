"use client";

import React, { useState } from 'react';
import { useParams, useRouter } from 'next/navigation';
import { Download, MessageSquare, ChevronRight, FileText } from 'lucide-react';
import Link from 'next/link';

export default function VisorReportePage() {
  const params = useParams();
  const router = useRouter();
  const tipo = params.tipo as string;
  const [periodo, setPeriodo] = useState('2026-09');

  // Helper title
  const titulos: Record<string, string> = {
    'balance-general': 'Balance General',
    'estado-resultados': 'Estado de Resultados Integral',
    'balanza-comprobacion': 'Balanza de Comprobación Anexo 24',
    'auxiliares': 'Auxiliares Analíticos de Mayor',
    'iva-diot': 'Cédula Definitiva de IVA y DIOT',
    'deduccion-inversiones': 'Deducción de Inversiones (INPC)'
  };
  
  const titulo = titulos[tipo] || 'Reporte Financiero';

  return (
    <div className="h-full flex flex-col gap-4">
      {/* Breadcrumb & Header */}
      <div className="flex items-center justify-between bg-white p-4 rounded-xl shadow-sm border">
        <div>
          <div className="flex items-center gap-2 text-sm text-gray-500 mb-1">
            <Link href="/reportes" className="hover:text-blue-600">Reportes</Link>
            <ChevronRight size={14} />
            <span className="font-semibold text-gray-700">{titulo}</span>
          </div>
          <h1 className="text-2xl font-bold text-gray-800">{titulo}</h1>
        </div>

        <div className="flex items-center gap-4">
          <input 
            type="month" 
            value={periodo}
            onChange={e => setPeriodo(e.target.value)}
            className="border-gray-300 rounded-lg text-sm shadow-sm"
          />
          <button className="p-2 text-gray-500 hover:text-blue-600 hover:bg-blue-50 rounded-lg transition-colors" title="Comentarios Contextuales">
            <MessageSquare size={20} />
          </button>
          <button className="flex items-center gap-2 bg-green-600 text-white px-4 py-2 rounded-lg text-sm font-bold shadow hover:bg-green-700">
            <Download size={16} />
            Excel Limpio
          </button>
        </div>
      </div>

      {/* Grid Analítico (Mock Drilldown 3 niveles) */}
      <div className="flex-1 bg-white border rounded-xl shadow-sm overflow-hidden flex flex-col">
        <div className="bg-gray-50 p-3 border-b text-sm font-bold text-gray-600 flex justify-between">
          <span>Estructura Analítica</span>
          <span>Saldos</span>
        </div>
        <div className="p-4 overflow-auto">
          {/* Nivel 1: Rubro */}
          <div className="mb-2">
            <div className="flex justify-between font-bold text-gray-800 border-b pb-1">
              <span>ACTIVO CIRCULANTE</span>
              <span>$ 1,500,000.00</span>
            </div>
            
            {/* Nivel 2: Cuenta */}
            <div className="ml-4 mt-2">
              <div className="flex justify-between font-semibold text-gray-700 border-b pb-1 hover:bg-gray-50 cursor-pointer">
                <span>102.01 Bancos Nacionales</span>
                <span>$ 1,200,000.00</span>
              </div>
              
              {/* Nivel 3: Detalle Auxiliar / Drilldown */}
              <div className="ml-4 mt-1 border-l-2 border-blue-200 pl-4 py-2 space-y-2">
                <div className="flex justify-between text-sm text-gray-600 hover:bg-blue-50 cursor-pointer p-1 rounded">
                  <div className="flex items-center gap-2">
                    <FileText size={14} className="text-blue-500" />
                    <span>Poliza Diario #12 (Cobro Factura A-102)</span>
                  </div>
                  <span className="font-mono">$ 500,000.00</span>
                </div>
                <div className="flex justify-between text-sm text-gray-600 hover:bg-blue-50 cursor-pointer p-1 rounded">
                  <div className="flex items-center gap-2">
                    <FileText size={14} className="text-blue-500" />
                    <span>Poliza Egresos #05 (Pago Proveedor B)</span>
                  </div>
                  <span className="font-mono text-red-500">-$ 200,000.00</span>
                </div>
                <div className="flex justify-between text-sm text-gray-600 hover:bg-blue-50 cursor-pointer p-1 rounded">
                  <div className="flex items-center gap-2">
                    <FileText size={14} className="text-blue-500" />
                    <span>Poliza Diario #14 (Cobro Factura A-103)</span>
                  </div>
                  <span className="font-mono">$ 900,000.00</span>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}
