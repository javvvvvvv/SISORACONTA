"use client";
import React, { useState } from "react";

// Mock Data
const activos = [
  { id: "ACT-001", clave: "EQC-01", descripcion: "Servidor Dell PowerEdge", moi: 150000.00, depAcumulada: 30000.00, saldo: 120000.00, fechaAdq: "2025-06-15", vidaUtil: 40, inpcAdq: 130.50, inpcMitad: 135.20, factor: 1.0360, dedFiscal: 38850.00 },
  { id: "ACT-002", clave: "MOB-05", descripcion: "Mobiliario Sala de Juntas", moi: 80000.00, depAcumulada: 10000.00, saldo: 70000.00, fechaAdq: "2025-12-01", vidaUtil: 120, inpcAdq: 132.80, inpcMitad: 135.20, factor: 1.0180, dedFiscal: 8144.00 }
];

export default function ActivosFijosPage() {
  const [activeTab, setActiveTab] = useState<'contable' | 'fiscal'>('contable');

  const handleGenerarPoliza = () => {
    alert("✓ ÉXITO: Póliza de Depreciación Mensual generada y provisionada a los Centros de Costos correspondientes.");
  };

  return (
    <div className="flex flex-col h-screen bg-slate-50 text-sm font-sans p-6 overflow-auto">
      <header className="flex justify-between items-center mb-6">
        <div>
          <h1 className="font-bold text-2xl text-slate-800">🏗️ Módulo de Activos Fijos</h1>
          <p className="text-slate-500">Control Contable (NIF C-6) y Deducción de Inversiones (LISR)</p>
        </div>
        <button 
          onClick={handleGenerarPoliza}
          className="bg-indigo-600 hover:bg-indigo-700 text-white font-bold py-2 px-4 rounded shadow transition-colors"
        >
          ⚡ Generar Póliza de Depreciación Mensual
        </button>
      </header>

      {/* Tabs */}
      <div className="flex gap-4 mb-4 border-b border-slate-300 pb-2">
        <button 
          onClick={() => setActiveTab('contable')}
          className={`px-4 py-2 font-bold rounded-t-lg transition-colors ${activeTab === 'contable' ? 'bg-white text-indigo-700 border-t border-l border-r border-slate-300' : 'text-slate-500 hover:text-slate-700'}`}
        >
          📘 Control Contable
        </button>
        <button 
          onClick={() => setActiveTab('fiscal')}
          className={`px-4 py-2 font-bold rounded-t-lg transition-colors ${activeTab === 'fiscal' ? 'bg-white text-indigo-700 border-t border-l border-r border-slate-300' : 'text-slate-500 hover:text-slate-700'}`}
        >
          📕 Papel de Trabajo Anual LISR
        </button>
      </div>

      <div className="bg-white rounded-xl shadow-sm border border-slate-200 overflow-hidden flex-1 flex flex-col">
        <div className="overflow-auto">
          {activeTab === 'contable' ? (
            <table className="w-full text-left border-collapse">
              <thead className="bg-slate-50 text-slate-600 text-xs uppercase sticky top-0 shadow-sm">
                <tr>
                  <th className="p-3 border-b">Clave</th>
                  <th className="p-3 border-b">Descripción del Bien</th>
                  <th className="p-3 border-b">Adquisición</th>
                  <th className="p-3 border-b text-right">MOI (Inversión)</th>
                  <th className="p-3 border-b text-right">Deprec. Acumulada</th>
                  <th className="p-3 border-b text-right">Saldo por Depreciar</th>
                </tr>
              </thead>
              <tbody>
                {activos.map(a => (
                  <tr key={a.id} className="border-b hover:bg-slate-50">
                    <td className="p-3 font-mono text-slate-700 font-bold">{a.clave}</td>
                    <td className="p-3 text-slate-700">{a.descripcion}</td>
                    <td className="p-3 text-slate-500">{a.fechaAdq}</td>
                    <td className="p-3 text-right font-bold text-slate-800">${a.moi.toLocaleString()}</td>
                    <td className="p-3 text-right text-rose-600">-${a.depAcumulada.toLocaleString()}</td>
                    <td className="p-3 text-right text-emerald-600 font-bold">${a.saldo.toLocaleString()}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          ) : (
            <table className="w-full text-left border-collapse">
              <thead className="bg-slate-50 text-slate-600 text-xs uppercase sticky top-0 shadow-sm">
                <tr>
                  <th className="p-3 border-b">Descripción del Bien</th>
                  <th className="p-3 border-b text-right">MOI</th>
                  <th className="p-3 border-b text-center">INPC Adq.</th>
                  <th className="p-3 border-b text-center">INPC Mitad Uso</th>
                  <th className="p-3 border-b text-center">Factor Ajuste</th>
                  <th className="p-3 border-b text-right text-indigo-700">Deducción Fiscal (LISR)</th>
                </tr>
              </thead>
              <tbody>
                {activos.map(a => (
                  <tr key={a.id} className="border-b hover:bg-slate-50">
                    <td className="p-3 text-slate-700 font-bold">{a.descripcion}</td>
                    <td className="p-3 text-right">${a.moi.toLocaleString()}</td>
                    <td className="p-3 text-center text-slate-500">{a.inpcAdq.toFixed(4)}</td>
                    <td className="p-3 text-center text-slate-500">{a.inpcMitad.toFixed(4)}</td>
                    <td className="p-3 text-center font-mono font-bold bg-amber-50 text-amber-800">{a.factor.toFixed(4)}</td>
                    <td className="p-3 text-right font-bold text-indigo-700">${a.dedFiscal.toLocaleString()}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}
        </div>
      </div>
    </div>
  );
}
