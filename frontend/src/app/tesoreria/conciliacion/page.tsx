"use client";
import React, { useState } from "react";

// Mock data
const mockBanco = [
  { id: 1, fecha: "2026-09-10", concepto: "PAGO PROVEEDOR A", referencia: "SPEI123", monto: -1500.00, matchId: null, score: 75, justificacion: "Monto (+50), Días (+15), Levenshtein (+10)" },
  { id: 2, fecha: "2026-09-11", concepto: "COM. SPEI BXI", referencia: "COM11", monto: -15.00, matchId: 2, score: 100, justificacion: "Auto-Póliza Regex" },
  { id: 3, fecha: "2026-09-12", concepto: "DEPOSITO CLIENTE X", referencia: "DEP99", monto: 5000.00, matchId: null, score: 0, justificacion: "" }
];

const mockLibro = [
  { id: 101, fecha: "2026-09-08", concepto: "PAGO PROVEEDORES", referencia: "DIFERENTE", monto: -1500.00, estado: "Pendiente" },
  { id: 102, fecha: "2026-09-11", concepto: "COMISION BANCARIA", referencia: "COM11", monto: -15.00, estado: "Reconciled" },
  { id: 103, fecha: "2026-09-15", concepto: "PAGO NOMINA", referencia: "NOM", monto: -10000.00, estado: "Pendiente" }
];

export default function ConciliacionPage() {
  const [bancoData, setBancoData] = useState(mockBanco);
  const [libroData, setLibroData] = useState(mockLibro);

  const saldoBancos = 125000.00;
  const saldoLibros = 121500.00;
  const partidasTransito = 3500.00; // (Ej: Depositos no conciliados o cheques en transito)
  const diferenciaNeta = Math.abs(saldoBancos - (saldoLibros + partidasTransito));
  const conciliado = diferenciaNeta === 0;

  const handleVincular = (bancoId: number, libroId: number) => {
    setBancoData(prev => prev.map(b => b.id === bancoId ? { ...b, matchId: libroId, score: 100 } : b));
    setLibroData(prev => prev.map(l => l.id === libroId ? { ...l, estado: "Reconciled" } : l));
    alert("Movimiento Vinculado Manualmente");
  };

  return (
    <div className="flex flex-col h-screen bg-slate-50 text-sm font-sans">
      <header className="h-[60px] bg-indigo-900 text-white flex items-center px-6 shrink-0 shadow-md z-10 justify-between">
        <h1 className="font-bold text-xl flex items-center gap-2">
          🏦 Conciliación de Tres Vías (Bancos vs Contabilidad vs SAT)
        </h1>
        <button className="bg-indigo-700 hover:bg-indigo-600 px-4 py-2 rounded shadow transition-colors font-semibold text-sm">
          Auto-Match Algorítmico
        </button>
      </header>

      <div className="flex flex-1 overflow-hidden">
        {/* Columna Bancos */}
        <div className="w-1/2 flex flex-col border-r border-slate-300 bg-white">
          <div className="bg-slate-100 p-3 font-bold text-slate-700 border-b flex justify-between items-center">
            <span>Extracto Bancario (Cuenta 123456789)</span>
            <span className="text-xs bg-white border px-2 py-1 rounded shadow-sm text-slate-500">Septiembre 2026</span>
          </div>
          <div className="overflow-auto flex-1 p-4 space-y-4">
            {bancoData.map(mov => (
              <div key={mov.id} className="border rounded-lg p-3 shadow-sm hover:shadow-md transition-shadow bg-white flex flex-col gap-2">
                <div className="flex justify-between items-start">
                  <div>
                    <div className="text-xs text-slate-400">{mov.fecha} | Ref: {mov.referencia}</div>
                    <div className="font-semibold text-slate-800">{mov.concepto}</div>
                  </div>
                  <div className={`font-bold ${mov.monto < 0 ? 'text-rose-600' : 'text-emerald-600'}`}>
                    ${mov.monto.toFixed(2)}
                  </div>
                </div>
                
                {/* Sugerencias de Match */}
                {mov.matchId === null && mov.score >= 70 && mov.score < 95 && (
                  <div className="bg-yellow-50 border border-yellow-200 rounded p-2 flex justify-between items-center mt-2">
                     <div className="flex flex-col">
                        <span className="text-yellow-800 font-bold text-xs flex items-center gap-1">
                          ⚠️ Coincidencia Sugerida ({mov.score} pts)
                        </span>
                        <span className="text-[10px] text-yellow-600">{mov.justificacion}</span>
                     </div>
                     <button onClick={() => handleVincular(mov.id, 101)} className="bg-yellow-400 hover:bg-yellow-500 text-yellow-900 px-3 py-1 text-xs font-bold rounded shadow-sm transition-colors">
                        Vincular
                     </button>
                  </div>
                )}

                {mov.matchId !== null && (
                   <div className="bg-emerald-50 border border-emerald-200 rounded p-2 text-emerald-800 text-xs font-bold flex justify-between">
                     <span>✓ Reconciliado Automáticamente</span>
                     <span className="text-emerald-600 font-normal">Score: {mov.score}</span>
                   </div>
                )}
              </div>
            ))}
          </div>
        </div>

        {/* Columna Libros */}
        <div className="w-1/2 flex flex-col bg-slate-50">
          <div className="bg-slate-100 p-3 font-bold text-slate-700 border-b flex justify-between items-center">
            <span>Mayor Contable (Cta. 102.01 Bancos)</span>
          </div>
          <div className="overflow-auto flex-1 p-4 space-y-4">
            {libroData.map(partida => (
              <div key={partida.id} className={`border rounded-lg p-3 shadow-sm transition-shadow flex flex-col gap-2 ${partida.estado === 'Reconciled' ? 'bg-emerald-50/30 border-emerald-200' : 'bg-white'}`}>
                <div className="flex justify-between items-start">
                  <div>
                    <div className="text-xs text-slate-400">{partida.fecha} | Poliza: {partida.id}</div>
                    <div className="font-semibold text-slate-800">{partida.concepto}</div>
                  </div>
                  <div className={`font-bold ${partida.monto < 0 ? 'text-rose-600' : 'text-emerald-600'}`}>
                    ${partida.monto.toFixed(2)}
                  </div>
                </div>
                {partida.estado === 'Reconciled' ? (
                  <div className="text-xs font-bold text-emerald-600 mt-2">✓ Partida Conciliada</div>
                ) : (
                  <div className="text-xs font-bold text-slate-400 mt-2">⏳ Pendiente de Conciliar en Banco</div>
                )}
              </div>
            ))}
          </div>
        </div>
      </div>

      {/* Barra Inferior */}
      <footer className={`h-[60px] px-8 shrink-0 flex items-center justify-between text-white shadow-[0_-4px_6px_-1px_rgba(0,0,0,0.1)] z-20 transition-colors duration-300 ${conciliado ? 'bg-emerald-600' : 'bg-slate-800'}`}>
        <div className="flex items-center gap-10 font-mono">
          <div className="flex flex-col">
            <span className="text-[10px] text-slate-400 uppercase tracking-widest">Saldo en Bancos</span>
            <span className="text-lg font-bold text-blue-300">${saldoBancos.toFixed(2)}</span>
          </div>
          <div className="text-2xl text-slate-500 font-light">=</div>
          <div className="flex flex-col">
            <span className="text-[10px] text-slate-400 uppercase tracking-widest">Saldo en Libros</span>
            <span className="text-lg font-bold text-white">${saldoLibros.toFixed(2)}</span>
          </div>
          <div className="text-2xl text-slate-500 font-light">+</div>
          <div className="flex flex-col">
            <span className="text-[10px] text-slate-400 uppercase tracking-widest">Partidas en Tránsito</span>
            <span className="text-lg font-bold text-yellow-300">${partidasTransito.toFixed(2)}</span>
          </div>
        </div>
        
        <div className="flex items-center gap-4">
          {!conciliado && (
            <div className="bg-rose-500 px-4 py-2 rounded text-sm font-bold flex items-center gap-3 shadow-inner">
              <span className="w-2.5 h-2.5 rounded-full bg-white animate-ping"></span>
              DIFERENCIA NETA: ${diferenciaNeta.toFixed(2)}
            </div>
          )}
          {conciliado && (
            <div className="bg-emerald-700 px-4 py-2 rounded text-sm font-bold border-2 border-emerald-400 flex gap-2 items-center">
              <span className="w-3 h-3 rounded-full bg-white"></span>
              CONCILIACIÓN PERFECTA
            </div>
          )}
        </div>
      </footer>
    </div>
  );
}
