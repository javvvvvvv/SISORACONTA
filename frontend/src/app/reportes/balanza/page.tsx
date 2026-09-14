"use client";
import React, { useState } from "react";

// Mock Data
const balanceData = [
  { 
    id: "100-000", nombre: "ACTIVO", saldoInicial: 100000, cargos: 50000, abonos: 20000, saldoFinal: 130000,
    subcuentas: [
      { id: "102-000", nombre: "Bancos", saldoInicial: 80000, cargos: 40000, abonos: 15000, saldoFinal: 105000 },
      { id: "105-000", nombre: "Cuentas por Cobrar", saldoInicial: 20000, cargos: 10000, abonos: 5000, saldoFinal: 25000 }
    ]
  },
  { 
    id: "200-000", nombre: "PASIVO", saldoInicial: 40000, cargos: 10000, abonos: 5000, saldoFinal: 35000,
    subcuentas: [
      { id: "201-000", nombre: "Proveedores", saldoInicial: 30000, cargos: 10000, abonos: 0, saldoFinal: 20000 }
    ]
  }
];

const partidasMock = [
  { id: "POL-001", fecha: "2026-09-01", concepto: "Cobro Factura A", monto: 15000, tipo: "Cargo" },
  { id: "POL-002", fecha: "2026-09-05", concepto: "Pago Nómina", monto: -5000, tipo: "Abono" }
];

export default function BalanzaReportPage() {
  const [expanded, setExpanded] = useState<Record<string, boolean>>({});
  const [selectedSub, setSelectedSub] = useState<unknown>(null);
  const [selectedPoliza, setSelectedPoliza] = useState<unknown>(null);

  const toggleExpand = (id: string) => setExpanded(p => ({ ...p, [id]: !p[id] }));

  const handleExportExcel = async () => {
    try {
      // Mock data being sent. In reality, it would be the active dataset.
      const payload = balanceData.map(c => ({
        CodigoCuenta: c.id, CodigoAgrupadorSat: "100.01", NombreCuenta: c.nombre, 
        SaldoInicial: c.saldoInicial, Cargos: c.cargos, Abonos: c.abonos, SaldoFinal: c.saldoFinal
      }));
      
      const response = await fetch("http://localhost:3005/api/exportar/excel", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(payload)
      });
      
      if (!response.ok) throw new Error("Error exportando excel");
      
      const blob = await response.blob();
      const url = window.URL.createObjectURL(blob);
      const a = document.createElement("a");
      a.href = url;
      a.download = "Balanza.xlsx";
      document.body.appendChild(a);
      a.click();
      document.body.removeChild(a);
      window.URL.revokeObjectURL(url);
    } catch (error) {
      alert("Error en la descarga del layout de Excel.");
    }
  };

  return (
    <div className="flex h-screen bg-slate-50 text-sm font-sans overflow-hidden">
      
      {/* 1. Nivel Principal: Balanza de Comprobación */}
      <div className={`flex flex-col border-r border-slate-300 bg-white transition-all duration-300 ${selectedSub ? 'w-1/2' : 'w-full'}`}>
        <header className="bg-indigo-900 text-white p-4 shrink-0 shadow-md flex justify-between items-center">
          <h1 className="font-bold text-lg">Balanza de Comprobación Interactiva</h1>
          <div className="flex gap-2">
            <button className="bg-slate-700 hover:bg-slate-600 px-3 py-1 rounded text-xs">⬇ XML Anexo 24</button>
            <button onClick={handleExportExcel} className="bg-emerald-600 hover:bg-emerald-500 px-3 py-1 rounded text-xs font-bold shadow-sm">
              ⬇ Exportar Excel Limpio
            </button>
          </div>
        </header>

        <div className="p-4 overflow-auto">
          <table className="w-full border-collapse">
            <thead className="bg-slate-100 text-slate-700 text-xs text-left">
              <tr>
                <th className="p-2 border-b">Cuenta</th>
                <th className="p-2 border-b text-right">Saldo Inicial</th>
                <th className="p-2 border-b text-right">Cargos</th>
                <th className="p-2 border-b text-right">Abonos</th>
                <th className="p-2 border-b text-right">Saldo Final</th>
              </tr>
            </thead>
            <tbody>
              {balanceData.map(cta => (
                <React.Fragment key={cta.id}>
                  <tr className="border-b bg-slate-50 hover:bg-indigo-50 font-bold cursor-pointer" onClick={() => toggleExpand(cta.id)}>
                    <td className="p-2">{expanded[cta.id] ? '▼' : '▶'} {cta.id} - {cta.nombre}</td>
                    <td className="p-2 text-right">${cta.saldoInicial.toLocaleString()}</td>
                    <td className="p-2 text-right text-emerald-600">${cta.cargos.toLocaleString()}</td>
                    <td className="p-2 text-right text-rose-600">${cta.abonos.toLocaleString()}</td>
                    <td className="p-2 text-right">${cta.saldoFinal.toLocaleString()}</td>
                  </tr>
                  {expanded[cta.id] && cta.subcuentas.map(sub => (
                    <tr 
                      key={sub.id} 
                      className={`border-b cursor-pointer transition-colors ${selectedSub?.id === sub.id ? 'bg-indigo-100' : 'hover:bg-slate-100'}`}
                      onClick={() => setSelectedSub(sub)}
                    >
                      <td className="p-2 pl-8 text-slate-600">↳ {sub.id} - {sub.nombre}</td>
                      <td className="p-2 text-right text-slate-600">${sub.saldoInicial.toLocaleString()}</td>
                      <td className="p-2 text-right text-emerald-500">${sub.cargos.toLocaleString()}</td>
                      <td className="p-2 text-right text-rose-500">${sub.abonos.toLocaleString()}</td>
                      <td className="p-2 text-right text-slate-600 font-bold">${sub.saldoFinal.toLocaleString()}</td>
                    </tr>
                  ))}
                </React.Fragment>
              ))}
            </tbody>
          </table>
        </div>
      </div>

      {/* 2. Nivel Secundario: Panel Lateral de Partidas (Auxiliar) */}
      {selectedSub && (
        <div className={`flex flex-col border-r border-slate-300 bg-slate-50 transition-all duration-300 ${selectedPoliza ? 'w-1/4' : 'w-1/2'}`}>
          <header className="bg-slate-800 text-white p-4 shrink-0 shadow-md flex justify-between items-center">
            <h2 className="font-bold">Auxiliar: {selectedSub.nombre}</h2>
            <button onClick={() => setSelectedSub(null)} className="text-slate-400 hover:text-white">✕</button>
          </header>
          
          <div className="p-4 overflow-auto space-y-3">
            <div className="bg-white p-3 rounded shadow-sm border border-slate-200">
              <span className="text-xs text-slate-500">Saldo Inicial</span>
              <div className="font-bold text-lg">${selectedSub.saldoInicial.toLocaleString()}</div>
            </div>
            
            {partidasMock.map(p => (
              <div 
                key={p.id} 
                className={`p-3 rounded shadow-sm border cursor-pointer transition-all ${selectedPoliza?.id === p.id ? 'bg-blue-50 border-blue-400 ring-2 ring-blue-200' : 'bg-white hover:border-slate-400'}`}
                onClick={() => setSelectedPoliza(p)}
              >
                <div className="flex justify-between text-xs text-slate-500 mb-1">
                  <span>{p.fecha}</span>
                  <span className="font-mono">{p.id}</span>
                </div>
                <div className="font-semibold text-slate-800">{p.concepto}</div>
                <div className={`text-right font-bold mt-2 ${p.tipo === 'Cargo' ? 'text-emerald-600' : 'text-rose-600'}`}>
                  {p.tipo === 'Cargo' ? '+' : '-'}${Math.abs(p.monto).toLocaleString()}
                </div>
              </div>
            ))}
          </div>
        </div>
      )}

      {/* 3. Nivel Terciario: Split-Screen Póliza Source */}
      {selectedPoliza && (
        <div className="w-1/4 flex flex-col bg-white">
          <header className="bg-slate-900 text-emerald-400 p-4 shrink-0 shadow-md flex justify-between items-center">
            <h3 className="font-bold text-sm">Inspección Origen: {selectedPoliza.id}</h3>
            <button onClick={() => setSelectedPoliza(null)} className="text-slate-400 hover:text-white">✕</button>
          </header>
          
          <div className="flex-1 p-4 bg-slate-100 flex flex-col gap-4">
             {/* Simulación CFDI */}
             <div className="flex-1 border-2 border-dashed border-slate-300 rounded flex flex-col items-center justify-center text-slate-400 bg-white shadow-inner relative overflow-hidden">
                <div className="text-4xl mb-2">📄</div>
                <p className="font-bold">CFDI 4.0 Fuente</p>
                <span className="text-xs">UUID: 8F...39A</span>
             </div>

             {/* Simulación Asiento Contable */}
             <div className="bg-white p-3 border rounded shadow-sm">
               <h4 className="font-bold text-xs text-slate-500 mb-2 border-b pb-1">Asiento Contable</h4>
               <div className="flex justify-between text-xs font-mono mb-1">
                 <span>102-000 Bancos</span>
                 <span className="text-emerald-600">15,000.00</span>
               </div>
               <div className="flex justify-between text-xs font-mono">
                 <span>401-000 Ventas</span>
                 <span className="text-rose-600">15,000.00</span>
               </div>
             </div>
             
             <button className="w-full bg-slate-800 hover:bg-slate-700 text-white py-2 rounded text-xs font-bold transition-colors">
               Abrir en Estación de Captura ↗
             </button>
          </div>
        </div>
      )}
    </div>
  );
}
