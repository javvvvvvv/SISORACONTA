"use client";

import React, { useState } from 'react';
import { useRouter } from 'next/navigation';

export default function NominaImportador() {
  const [file, setFile] = useState<File | null>(null);
  const [loading, setLoading] = useState(false);
  const [result, setResult] = useState<any>(null);

  const handleFileChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    if (e.target.files && e.target.files.length > 0) {
      setFile(e.target.files[0]);
    }
  };

  const handleUpload = async () => {
    if (!file) return;
    setLoading(true);

    const formData = new FormData();
    formData.append('file', file);

    try {
      const res = await fetch('/api/nomina/contabilizar-lote', {
        method: 'POST',
        headers: {
          'X-Tenant-RFC': 'AAA010101AAA' // Simulating tenant
        },
        body: formData
      });

      if (!res.ok) {
        const err = await res.text();
        alert('Error: ' + err);
        return;
      }

      const data = await res.json();
      setResult(data);
    } catch (error) {
      alert('Error al procesar el archivo');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="p-8 max-w-6xl mx-auto">
      <h1 className="text-2xl font-bold mb-6">Importador y Contabilizador de Nómina (CFDI 4.0)</h1>

      {!result ? (
        <div className="border-2 border-dashed border-gray-300 rounded-lg p-12 text-center">
          <h3 className="text-lg font-semibold text-gray-700 mb-2">Arrastra el archivo ZIP con los XML de nómina</h3>
          <p className="text-gray-500 mb-4">Soporta CFDI 4.0 con Complemento de Nómina 1.2</p>
          <input 
            type="file" 
            accept=".zip" 
            onChange={handleFileChange}
            className="block w-full text-sm text-slate-500
              file:mr-4 file:py-2 file:px-4
              file:rounded-full file:border-0
              file:text-sm file:font-semibold
              file:bg-blue-50 file:text-blue-700
              hover:file:bg-blue-100 mx-auto max-w-xs"
          />
          {file && (
            <button 
              onClick={handleUpload}
              disabled={loading}
              className="mt-6 px-6 py-2 bg-blue-600 text-white font-semibold rounded shadow hover:bg-blue-700 disabled:opacity-50"
            >
              {loading ? 'Procesando y Calculando...' : 'Procesar y Contabilizar'}
            </button>
          )}
        </div>
      ) : (
        <div className="space-y-6">
          <div className="grid grid-cols-1 md:grid-cols-4 gap-4">
            <div className="bg-white p-4 rounded-lg border shadow-sm">
              <p className="text-sm text-gray-500">Recibos Procesados</p>
              <p className="text-2xl font-bold">{result.totalRecibos}</p>
            </div>
            <div className="bg-white p-4 rounded-lg border shadow-sm">
              <p className="text-sm text-gray-500">Total Percepciones</p>
              <p className="text-2xl font-bold text-blue-600">${result.resumen.percepciones.toFixed(2)}</p>
            </div>
            <div className="bg-white p-4 rounded-lg border shadow-sm">
              <p className="text-sm text-gray-500">Total Retenciones (ISR/IMSS)</p>
              <p className="text-2xl font-bold text-red-600">${(result.resumen.isr + result.resumen.imss).toFixed(2)}</p>
            </div>
            <div className="bg-white p-4 rounded-lg border shadow-sm">
              <p className="text-sm text-gray-500">Neto Pagado (SAT Visor)</p>
              <p className="text-2xl font-bold text-green-600">${result.resumen.netoPagado.toFixed(2)}</p>
            </div>
          </div>

          <div className="bg-white p-6 rounded-lg border shadow-sm">
            <h3 className="text-lg font-bold mb-4">Póliza Propuesta (Partida Doble)</h3>
            <p className="text-sm text-gray-500 mb-4">{result.poliza.concepto}</p>
            
            <table className="w-full text-sm text-left">
              <thead className="bg-gray-50 border-b">
                <tr>
                  <th className="px-4 py-2">Concepto</th>
                  <th className="px-4 py-2 text-right">Cargo (Debe)</th>
                  <th className="px-4 py-2 text-right">Abono (Haber)</th>
                </tr>
              </thead>
              <tbody>
                {result.poliza.detalles.map((det: any, idx: number) => (
                  <tr key={idx} className="border-b">
                    <td className="px-4 py-2">{det.conceptoPartida}</td>
                    <td className="px-4 py-2 text-right text-blue-600">{det.debe > 0 ? `$${det.debe.toFixed(2)}` : ''}</td>
                    <td className="px-4 py-2 text-right text-green-600">{det.haber > 0 ? `$${det.haber.toFixed(2)}` : ''}</td>
                  </tr>
                ))}
              </tbody>
              <tfoot className="bg-gray-50 font-bold">
                <tr>
                  <td className="px-4 py-2 text-right">TOTALES:</td>
                  <td className="px-4 py-2 text-right">${result.poliza.detalles.reduce((s:number, d:any)=>s+d.debe,0).toFixed(2)}</td>
                  <td className="px-4 py-2 text-right">${result.poliza.detalles.reduce((s:number, d:any)=>s+d.haber,0).toFixed(2)}</td>
                </tr>
              </tfoot>
            </table>

            <div className="mt-6 flex justify-end gap-3">
              <button onClick={() => setResult(null)} className="px-4 py-2 text-gray-600 border rounded hover:bg-gray-50">Descartar</button>
              <button className="px-4 py-2 bg-green-600 text-white rounded shadow hover:bg-green-700">Asentar en Firme</button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
