"use client";
import React, { useState, useEffect } from "react";

interface PresupuestoFila {
  centroCostosId: string;
  cuentaId: string;
  presupuestoAutorizado: number;
  gastoEjercido: number;
  saldoDisponible: number;
  estado: string; // "Verde", "Amarillo", "Rojo"
}

export default function PresupuestosPage() {
  const [datos, setDatos] = useState<PresupuestoFila[]>([]);
  const [loading, setLoading] = useState(true);
  const [ejercicio, setEjercicio] = useState(2026);
  const [mes, setMes] = useState(9);

  useEffect(() => {
    // Simulando carga desde la API o usando datos mock si no hay backend activo
    setLoading(true);
    setTimeout(() => {
      setDatos([
        { centroCostosId: "CC-ADMIN", cuentaId: "601.01", presupuestoAutorizado: 100000, gastoEjercido: 45000, saldoDisponible: 55000, estado: "Verde" },
        { centroCostosId: "CC-VENTAS", cuentaId: "601.02", presupuestoAutorizado: 50000, gastoEjercido: 48000, saldoDisponible: 2000, estado: "Amarillo" },
        { centroCostosId: "CC-TI", cuentaId: "601.03", presupuestoAutorizado: 20000, gastoEjercido: 25000, saldoDisponible: -5000, estado: "Rojo" },
      ]);
      setLoading(false);
    }, 800);
  }, [ejercicio, mes]);

  const getBadgeColor = (estado: string) => {
    if (estado === "Verde") return "bg-emerald-100 text-emerald-800 border-emerald-300";
    if (estado === "Amarillo") return "bg-amber-100 text-amber-800 border-amber-300";
    if (estado === "Rojo") return "bg-rose-100 text-rose-800 border-rose-300";
    return "bg-slate-100 text-slate-800 border-slate-300";
  };

  return (
    <div className="flex flex-col h-screen bg-slate-50">
      <header className="bg-slate-900 text-white p-4 shadow-md flex justify-between items-center shrink-0">
        <div>
          <h1 className="text-xl font-bold font-mono">Panel de Control Presupuestal</h1>
          <p className="text-xs text-slate-400">AnÃ¡lisis de Consumo y Sobreejercicio</p>
        </div>
        <div className="flex gap-4">
          <div className="flex flex-col">
            <label className="text-[10px] text-slate-400">Ejercicio</label>
            <select className="bg-slate-800 border border-slate-700 rounded px-2 py-1 text-sm" value={ejercicio} onChange={e => setEjercicio(Number(e.target.value))}>
              <option value={2026}>2026</option>
              <option value={2025}>2025</option>
            </select>
          </div>
          <div className="flex flex-col">
            <label className="text-[10px] text-slate-400">Mes</label>
            <select className="bg-slate-800 border border-slate-700 rounded px-2 py-1 text-sm" value={mes} onChange={e => setMes(Number(e.target.value))}>
              <option value={9}>Septiembre</option>
              <option value={10}>Octubre</option>
            </select>
          </div>
        </div>
      </header>

      <main className="flex-1 overflow-auto p-6">
        <div className="bg-white rounded-lg shadow border border-slate-200">
          <table className="w-full text-left border-collapse">
            <thead className="bg-slate-100 border-b border-slate-200 text-xs uppercase text-slate-600 font-semibold">
              <tr>
                <th className="p-4 border-r">Centro Costos</th>
                <th className="p-4 border-r">Cuenta</th>
                <th className="p-4 text-right border-r">Presupuesto</th>
                <th className="p-4 text-right border-r">Ejercido</th>
                <th className="p-4 text-right border-r">Disponible</th>
                <th className="p-4 w-48 border-r text-center">Consumo (%)</th>
                <th className="p-4 text-center">Estado</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-100 text-sm">
              {loading ? (
                <tr><td colSpan={7} className="p-8 text-center text-slate-500 animate-pulse">Cargando datos presupuestales...</td></tr>
              ) : (
                datos.map((fila, i) => {
                  const pct = fila.presupuestoAutorizado > 0 ? (fila.gastoEjercido / fila.presupuestoAutorizado) * 100 : 0;
                  const barColor = fila.estado === "Verde" ? "bg-emerald-500" : fila.estado === "Amarillo" ? "bg-amber-400" : "bg-rose-500";
                  
                  return (
                    <tr key={i} className="hover:bg-slate-50 transition-colors">
                      <td className="p-4 font-mono font-bold text-slate-700 border-r">{fila.centroCostosId}</td>
                      <td className="p-4 font-mono text-slate-600 border-r">{fila.cuentaId}</td>
                      <td className="p-4 text-right font-mono text-slate-700 border-r">${fila.presupuestoAutorizado.toLocaleString('en-US', {minimumFractionDigits: 2})}</td>
                      <td className="p-4 text-right font-mono font-bold text-slate-800 border-r">${fila.gastoEjercido.toLocaleString('en-US', {minimumFractionDigits: 2})}</td>
                      <td className={`p-4 text-right font-mono font-bold border-r ${fila.saldoDisponible < 0 ? 'text-rose-600' : 'text-slate-700'}`}>
                        ${fila.saldoDisponible.toLocaleString('en-US', {minimumFractionDigits: 2})}
                      </td>
                      <td className="p-4 border-r">
                        <div className="flex items-center gap-2">
                          <span className="w-12 text-right font-mono text-xs">{pct.toFixed(1)}%</span>
                          <div className="flex-1 h-3 bg-slate-200 rounded-full overflow-hidden">
                            <div className={`h-full ${barColor} transition-all duration-1000`} style={{ width: `${Math.min(pct, 100)}%` }}></div>
                          </div>
                        </div>
                      </td>
                      <td className="p-4 text-center">
                        <span className={`px-3 py-1 rounded-full text-xs font-bold border shadow-sm ${getBadgeColor(fila.estado)}`}>
                          {fila.estado.toUpperCase()}
                        </span>
                      </td>
                    </tr>
                  );
                })
              )}
            </tbody>
          </table>
        </div>
      </main>
    </div>
  );
}
