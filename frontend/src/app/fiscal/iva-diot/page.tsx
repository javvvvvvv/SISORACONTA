"use client";
import React from "react";

// Mock Data
const ivaData = {
  trasladadoCobrado: 450000.50,
  acreditablePagado: 280000.20,
  resultadoFiscal: 450000.50 - 280000.20
};

const proveedores = [
  { id: 1, rfc: "GOMP890101XYZ", base: 15000.00, retencion: 0.00, rfcValido: true },
  { id: 2, rfc: "MME920101QWE", base: 5000.00, retencion: 533.33, rfcValido: true },
  { id: 3, rfc: "EFOS000000MAL", base: 100000.00, retencion: 0.00, rfcValido: false } // RFC en Lista Negra
];

export default function IvaDiotPage() {
  
  const handleDescargarDiot = async () => {
    try {
      const response = await fetch("http://localhost:3005/api/fiscal/diot/exportar?periodo=9&ejercicio=2026");
      if (!response.ok) throw new Error("Error en descarga");
      
      const blob = await response.blob();
      const url = window.URL.createObjectURL(blob);
      const a = document.createElement("a");
      a.href = url;
      a.download = "DIOT_2026_09.txt";
      document.body.appendChild(a);
      a.click();
      document.body.removeChild(a);
      window.URL.revokeObjectURL(url);
    } catch (err) {
      alert("Error al descargar el Layout DIOT.");
    }
  };

  return (
    <div className="flex flex-col h-screen bg-slate-50 text-sm font-sans p-6 overflow-auto">
      <header className="flex justify-between items-center mb-8">
        <h1 className="font-bold text-2xl text-slate-800">🏛️ Determinación de Impuestos y DIOT</h1>
        <button 
          onClick={handleDescargarDiot}
          className="bg-indigo-600 hover:bg-indigo-700 text-white font-bold py-2 px-4 rounded shadow transition-colors"
        >
          ⬇ Descargar Layout DIOT (.txt)
        </button>
      </header>

      {/* 1. Resumen Ejecutivo (3 Tarjetas) */}
      <div className="grid grid-cols-3 gap-6 mb-8">
        <div className="bg-white p-6 rounded-xl shadow-sm border border-slate-200 flex flex-col justify-between">
          <span className="text-slate-500 font-semibold uppercase tracking-wider text-xs">IVA Trasladado Cobrado</span>
          <span className="text-3xl font-bold text-slate-800 mt-2">${ivaData.trasladadoCobrado.toLocaleString()}</span>
          <div className="text-xs text-emerald-600 font-bold mt-2">▲ Base PUE + REP Recibidos</div>
        </div>
        
        <div className="bg-white p-6 rounded-xl shadow-sm border border-slate-200 flex flex-col justify-between">
          <span className="text-slate-500 font-semibold uppercase tracking-wider text-xs">IVA Acreditable Pagado</span>
          <span className="text-3xl font-bold text-slate-800 mt-2">${ivaData.acreditablePagado.toLocaleString()}</span>
          <div className="text-xs text-blue-600 font-bold mt-2">▼ Base Erogaciones + REP Emitidos</div>
        </div>

        <div className={`p-6 rounded-xl shadow-sm border flex flex-col justify-between text-white ${ivaData.resultadoFiscal > 0 ? 'bg-rose-600 border-rose-700' : 'bg-emerald-600 border-emerald-700'}`}>
          <span className="font-semibold uppercase tracking-wider text-xs opacity-80">Resultado Fiscal del Mes</span>
          <span className="text-3xl font-bold mt-2">${Math.abs(ivaData.resultadoFiscal).toLocaleString()}</span>
          <div className="text-xs font-bold mt-2">
            {ivaData.resultadoFiscal > 0 ? '⚠️ IVA A CARGO (Pagar al SAT)' : '✓ SALDO A FAVOR'}
          </div>
        </div>
      </div>

      {/* 2. Grilla de Proveedores para DIOT */}
      <div className="bg-white rounded-xl shadow-sm border border-slate-200 overflow-hidden flex-1 flex flex-col">
        <div className="bg-slate-100 p-4 font-bold text-slate-700 border-b flex justify-between items-center shrink-0">
          <span>Relación de Proveedores (Operaciones con Terceros)</span>
          <span className="bg-white text-xs px-2 py-1 rounded shadow-sm border">Septiembre 2026</span>
        </div>
        <div className="overflow-auto p-0">
          <table className="w-full text-left border-collapse">
            <thead className="bg-slate-50 text-slate-600 text-xs uppercase sticky top-0 shadow-sm">
              <tr>
                <th className="p-3 border-b">Estatus RFC</th>
                <th className="p-3 border-b">RFC Proveedor</th>
                <th className="p-3 border-b text-right">Base Gravada (Actos)</th>
                <th className="p-3 border-b text-right">IVA Retenido</th>
              </tr>
            </thead>
            <tbody>
              {proveedores.map(p => (
                <tr key={p.id} className="border-b hover:bg-slate-50 transition-colors">
                  <td className="p-3">
                    {p.rfcValido 
                      ? <span className="bg-emerald-100 text-emerald-800 px-2 py-1 rounded text-xs font-bold">✓ Válido</span>
                      : <span className="bg-rose-100 text-rose-800 px-2 py-1 rounded text-xs font-bold">❌ EFOS / 69-B</span>
                    }
                  </td>
                  <td className="p-3 font-mono font-bold text-slate-700">{p.rfc}</td>
                  <td className="p-3 text-right text-slate-700">${p.base.toLocaleString()}</td>
                  <td className="p-3 text-right text-rose-600">${p.retencion.toLocaleString()}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
}
