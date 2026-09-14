"use client";

import React, { useState, useEffect } from 'react';
import * as XLSX from 'xlsx';

export default function CopilotoDrawer() {
  const [isOpen, setIsOpen] = useState(false);
  const [prompt, setPrompt] = useState('');
  const [loading, setLoading] = useState(false);
  const [response, setResponse] = useState<any>(null);

  useEffect(() => {
    const handleKeyDown = (e: KeyboardEvent) => {
      if ((e.metaKey || e.ctrlKey) && e.key.toLowerCase() === 'j') {
        e.preventDefault();
        setIsOpen((prev) => !prev);
      }
    };
    window.addEventListener('keydown', handleKeyDown);
    return () => window.removeEventListener('keydown', handleKeyDown);
  }, []);

  const handleConsultar = async () => {
    if (!prompt.trim()) return;
    setLoading(true);
    setResponse(null);

    try {
      const res = await fetch('/api/copiloto/consulta', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          'X-Tenant-RFC': 'AAA010101AAA'
        },
        body: JSON.stringify({ prompt })
      });
      
      const json = await res.json();
      if (!res.ok) throw new Error(json.error || 'Error en la consulta');
      
      setResponse(json);
    } catch (e: any) {
      setResponse({ error: e.message });
    } finally {
      setLoading(false);
    }
  };

  const handleExportarExcel = () => {
    if (!response || !response.datos || response.datos.length === 0) return;
    const ws = XLSX.utils.json_to_sheet(response.datos);
    const wb = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, "ResultadosCopiloto");
    XLSX.writeFile(wb, "CopilotoFinanciero.xlsx");
  };

  if (!isOpen) return null;

  return (
    <div className="fixed inset-y-0 right-0 w-full md:w-[600px] bg-white shadow-2xl border-l z-50 flex flex-col transform transition-transform duration-300">
      <div className="bg-gradient-to-r from-blue-900 to-blue-700 text-white p-4 flex justify-between items-center shadow-md">
        <div className="flex items-center gap-2">
          <svg className="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M13 10V3L4 14h7v7l9-11h-7z"></path></svg>
          <h2 className="text-xl font-bold">Copiloto Financiero AI</h2>
        </div>
        <button onClick={() => setIsOpen(false)} className="text-blue-100 hover:text-white bg-blue-800 p-1 rounded">
          <svg className="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M6 18L18 6M6 6l12 12"></path></svg>
        </button>
      </div>

      <div className="p-4 flex-1 overflow-y-auto bg-gray-50">
        <p className="text-sm text-gray-500 mb-4 text-center">
          Haz preguntas en lenguaje natural sobre tus saldos, gastos, proveedores o rentabilidad.
        </p>
        
        <div className="flex flex-col space-y-4">
          <textarea
            value={prompt}
            onChange={(e) => setPrompt(e.target.value)}
            placeholder="Ej. ¿Cuáles fueron los 3 gastos que más crecieron en administración este mes comparado con el anterior?"
            className="w-full h-24 p-3 border border-gray-300 rounded-lg shadow-inner focus:ring focus:ring-blue-200 resize-none"
            onKeyDown={(e) => {
              if (e.key === 'Enter' && !e.shiftKey) {
                e.preventDefault();
                handleConsultar();
              }
            }}
          />
          <button
            onClick={handleConsultar}
            disabled={loading}
            className="w-full py-3 bg-blue-600 text-white font-bold rounded-lg shadow disabled:opacity-50 hover:bg-blue-700 transition"
          >
            {loading ? 'Consultando AI...' : 'Preguntar (Enter)'}
          </button>
        </div>

        {response && response.error && (
          <div className="mt-6 p-4 bg-red-100 border border-red-300 text-red-900 rounded-lg shadow-sm">
            <strong>Violación de Seguridad Detectada:</strong><br/>
            {response.error}
          </div>
        )}

        {response && !response.error && (
          <div className="mt-6 animate-fade-in">
            <div className="bg-white p-4 rounded-lg shadow-sm border mb-4">
              <p className="text-gray-800">{response.explicacion}</p>
              <div className="mt-3 p-2 bg-gray-900 text-green-400 font-mono text-xs rounded overflow-x-auto">
                {response.queryGenerado}
              </div>
            </div>

            {response.datos && response.datos.length > 0 ? (
              <div className="bg-white border rounded-lg shadow-sm overflow-hidden">
                <div className="bg-gray-100 p-2 flex justify-end border-b">
                  <button onClick={handleExportarExcel} className="text-sm bg-green-600 text-white px-3 py-1 rounded shadow hover:bg-green-700 flex items-center gap-1">
                    <svg className="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M12 10v6m0 0l-3-3m3 3l3-3m2 8H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z"></path></svg>
                    Exportar a Excel
                  </button>
                </div>
                <div className="overflow-x-auto p-2">
                  <table className="w-full text-left text-sm whitespace-nowrap">
                    <thead>
                      <tr className="border-b">
                        {Object.keys(response.datos[0]).map(k => <th key={k} className="p-2 font-bold text-gray-700">{k}</th>)}
                      </tr>
                    </thead>
                    <tbody>
                      {response.datos.map((row: any, i: number) => (
                        <tr key={i} className="border-b hover:bg-gray-50">
                          {Object.values(row).map((v: any, j: number) => (
                            <td key={j} className="p-2 text-gray-600">{String(v)}</td>
                          ))}
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>
              </div>
            ) : (
              <p className="mt-4 text-center text-gray-500 italic">La consulta no devolvió registros.</p>
            )}
          </div>
        )}
      </div>
    </div>
  );
}
