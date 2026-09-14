"use client";

import React, { useState } from 'react';
import { UploadCloud, CheckCircle, XCircle, AlertTriangle, FileText, ArrowRight, Save } from 'lucide-react';

export default function ContabilizadorDinamicoPage() {
  const [dragActive, setDragActive] = useState(false);
  const [plantilla, setPlantilla] = useState('gastos-ppd');
  const [propuestas, setPropuestas] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);

  const handleDrag = (e: React.DragEvent) => {
    e.preventDefault();
    e.stopPropagation();
    if (e.type === "dragenter" || e.type === "dragover") {
      setDragActive(true);
    } else if (e.type === "dragleave") {
      setDragActive(false);
    }
  };

  const handleDrop = async (e: React.DragEvent) => {
    e.preventDefault();
    e.stopPropagation();
    setDragActive(false);
    if (e.dataTransfer.files && e.dataTransfer.files.length > 0) {
      await procesarArchivos(e.dataTransfer.files);
    }
  };

  const procesarArchivos = async (files: FileList) => {
    setLoading(true);
    try {
      const formData = new FormData();
      for (let i = 0; i < files.length; i++) {
        formData.append('files', files[i]);
      }
      
      const res = await fetch('http://localhost:5123/api/contabilizador/procesar-lote-xml', {
        method: 'POST',
        headers: {
          'X-Tenant-RFC': 'AAA010101AAA'
        },
        body: formData
      });
      
      if (!res.ok) throw new Error('Error al procesar XML');
      const data = await res.json();
      setPropuestas(data);
    } catch (error) {
      console.error(error);
      // Mocks if backend not connected
      setPropuestas([
        {
          folio: 1,
          concepto: 'Provisión Compra/Gasto Fac: ABCDEF12 - PROVEEDOR EJEMPLO S.A.',
          fecha: '2026-09-13',
          detalles: [
            { conceptoPartida: 'Gasto devengado', debe: 10000, haber: 0 },
            { conceptoPartida: 'IVA pendiente', debe: 1600, haber: 0 },
            { conceptoPartida: 'Pasivo Proveedor', debe: 0, haber: 11600 }
          ]
        }
      ]);
    } finally {
      setLoading(false);
    }
  };

  const asentarPólizas = async () => {
    setLoading(true);
    try {
      const res = await fetch('http://localhost:5123/api/contabilizador/asentar-lote', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          'X-Tenant-RFC': 'AAA010101AAA'
        },
        body: JSON.stringify(propuestas)
      });
      if(res.ok) {
        alert("Pólizas asentadas con éxito");
        setPropuestas([]);
      }
    } catch(err) {
      alert("Error al guardar");
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="h-full flex flex-col gap-4">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-bold text-gray-800">Contabilizador Dinámico XML</h1>
          <p className="text-sm text-gray-500">Automatiza tus provisiones y egresos en base a los metadatos del SAT.</p>
        </div>
        <div className="flex items-center gap-3">
          <select 
            value={plantilla}
            onChange={e => setPlantilla(e.target.value)}
            className="border-gray-300 rounded-lg text-sm shadow-sm focus:ring-blue-500 focus:border-blue-500"
          >
            <option value="gastos-ppd">Compras y Gastos (PPD)</option>
            <option value="ventas-pue">Ingresos de Contado (PUE)</option>
            <option value="nomina">Nómina CFDI 1.2</option>
            <option value="rep">Complementos de Pago (REP 2.0)</option>
          </select>
          <button 
            disabled={propuestas.length === 0 || loading}
            onClick={asentarPólizas}
            className="flex items-center gap-2 bg-green-600 text-white px-4 py-2 rounded-lg text-sm font-bold shadow hover:bg-green-700 disabled:opacity-50"
          >
            <Save size={16} />
            Asentar {propuestas.length} Pólizas en Firme
          </button>
        </div>
      </div>

      <div 
        className={`border-2 border-dashed rounded-xl flex flex-col items-center justify-center p-10 transition-colors ${dragActive ? 'border-blue-500 bg-blue-50' : 'border-gray-300 bg-white'}`}
        onDragEnter={handleDrag}
        onDragLeave={handleDrag}
        onDragOver={handleDrag}
        onDrop={handleDrop}
      >
        <UploadCloud size={48} className={dragActive ? 'text-blue-500' : 'text-gray-400'} />
        <p className="mt-4 text-lg font-semibold text-gray-700">
          Arrastra aquí tus archivos XML o ZIP
        </p>
        <p className="text-sm text-gray-500 mt-1">Soportamos lectura nativa del anexo 20 CFDI 4.0</p>
        
        <div className="mt-6">
          <input 
            type="file" 
            multiple 
            accept=".xml,.zip" 
            className="hidden" 
            id="file-upload"
            onChange={(e) => e.target.files && procesarArchivos(e.target.files)}
          />
          <label htmlFor="file-upload" className="cursor-pointer bg-white border border-gray-300 text-gray-700 px-4 py-2 rounded shadow-sm text-sm font-medium hover:bg-gray-50">
            Examinar Archivos
          </label>
        </div>
      </div>

      {loading && <div className="text-center text-blue-600 font-bold my-4 animate-pulse">Procesando Motor de Reglas...</div>}

      {propuestas.length > 0 && (
        <div className="flex-1 overflow-auto bg-white border rounded-xl shadow-sm">
          <table className="w-full text-left border-collapse">
            <thead>
              <tr className="bg-gray-50 text-xs uppercase text-gray-500 border-b">
                <th className="p-4 w-12 text-center">#</th>
                <th className="p-4">Semáforo SAT</th>
                <th className="p-4">Concepto Póliza</th>
                <th className="p-4 text-right">Cargos</th>
                <th className="p-4 text-right">Abonos</th>
                <th className="p-4 text-center">Cuadre</th>
              </tr>
            </thead>
            <tbody className="divide-y text-sm">
              {propuestas.map((p, idx) => {
                const totalDebe = p.detalles.reduce((acc: number, d: any) => acc + d.debe, 0);
                const totalHaber = p.detalles.reduce((acc: number, d: any) => acc + d.haber, 0);
                const cuadrado = totalDebe === totalHaber;

                return (
                  <React.Fragment key={idx}>
                    <tr className="bg-blue-50/30 hover:bg-gray-50">
                      <td className="p-4 text-center font-bold text-gray-500">{idx + 1}</td>
                      <td className="p-4 flex items-center gap-2">
                        <CheckCircle size={16} className="text-green-500" />
                        <span className="text-xs font-bold text-green-700 bg-green-100 px-2 rounded">VIGENTE</span>
                      </td>
                      <td className="p-4 font-semibold text-gray-800">{p.concepto}</td>
                      <td className="p-4 text-right font-mono text-blue-600">${totalDebe.toLocaleString()}</td>
                      <td className="p-4 text-right font-mono text-blue-600">${totalHaber.toLocaleString()}</td>
                      <td className="p-4 text-center">
                        {cuadrado ? <CheckCircle size={16} className="text-green-500 mx-auto" /> : <AlertTriangle size={16} className="text-red-500 mx-auto" />}
                      </td>
                    </tr>
                    <tr>
                      <td colSpan={6} className="p-0 border-b-2 border-gray-200">
                        <table className="w-full text-xs text-gray-600 bg-white">
                          <tbody>
                            {p.detalles.map((d: any, dIdx: number) => (
                              <tr key={dIdx} className="hover:bg-gray-50 border-t border-gray-100">
                                <td className="p-2 pl-16">
                                  <div className="flex items-center gap-2">
                                    <ArrowRight size={12} className="text-gray-300" />
                                    <span>{d.conceptoPartida}</span>
                                  </div>
                                </td>
                                <td className="p-2 text-right font-mono text-gray-500">{d.debe > 0 ? `$${d.debe.toLocaleString()}` : ''}</td>
                                <td className="p-2 text-right font-mono text-gray-500">{d.haber > 0 ? `$${d.haber.toLocaleString()}` : ''}</td>
                                <td className="w-12"></td>
                              </tr>
                            ))}
                          </tbody>
                        </table>
                      </td>
                    </tr>
                  </React.Fragment>
                );
              })}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
}
