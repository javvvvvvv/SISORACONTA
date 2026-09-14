"use client";

import React, { useState } from 'react';

export default function PortalCliente() {
  const [file, setFile] = useState<File | null>(null);
  const [uploading, setUploading] = useState(false);
  const [success, setSuccess] = useState(false);

  const handleUpload = async () => {
    if (!file) return;
    setUploading(true);
    setSuccess(false);
    
    try {
      const formData = new FormData();
      formData.append('file', file);
      formData.append('tipo', 'FacturaGasto');

      // POST to our endpoint
      const res = await fetch('/api/portal/subir-documento', {
        method: 'POST',
        headers: {
          'X-Tenant-RFC': 'AAA010101AAA' // Simulating logged in client RFC
        },
        body: formData
      });

      if (!res.ok) throw new Error('Error al subir');
      
      setSuccess(true);
      setFile(null);
    } catch (e) {
      alert("Error al subir archivo");
    } finally {
      setUploading(false);
    }
  };

  return (
    <div className="min-h-screen bg-gray-50 flex flex-col items-center pt-12">
      <div className="w-full max-w-4xl">
        <div className="bg-white rounded-xl shadow-lg border overflow-hidden">
          <div className="bg-blue-800 text-white p-6 flex justify-between items-center">
            <div>
              <h1 className="text-2xl font-light">Portal de Autoservicio</h1>
              <p className="font-bold text-lg mt-1">Empresa A S.A. de C.V. (AAA010101AAA)</p>
            </div>
            <div className="text-right">
              <p className="text-sm opacity-80">Despacho Contable Asignado</p>
              <p className="font-semibold">Firmas & Asociados S.C.</p>
            </div>
          </div>

          <div className="p-8 grid grid-cols-1 md:grid-cols-2 gap-12">
            
            {/* Upload Zone */}
            <div>
              <h2 className="text-xl font-bold text-gray-800 mb-4">1. Enviar Documentación</h2>
              <p className="text-sm text-gray-600 mb-6">Sube facturas extranjeras, comprobantes de viáticos o estados de cuenta bancarios. Tu contador será notificado para contabilizarlos.</p>
              
              <div className="border-2 border-dashed border-gray-300 rounded-lg p-8 text-center bg-gray-50 hover:bg-gray-100 transition-colors">
                <input 
                  type="file" 
                  id="fileUpload" 
                  className="hidden" 
                  onChange={(e) => setFile(e.target.files?.[0] || null)}
                />
                <label htmlFor="fileUpload" className="cursor-pointer">
                  <div className="text-blue-600 mx-auto mb-3">
                    <svg className="w-12 h-12 mx-auto" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M7 16a4 4 0 01-.88-7.903A5 5 0 1115.9 6L16 6a5 5 0 011 9.9M15 13l-3-3m0 0l-3 3m3-3v12"></path></svg>
                  </div>
                  <span className="font-semibold text-blue-700 underline">Selecciona un archivo PDF o ZIP</span>
                </label>
                {file && <p className="mt-4 text-sm font-bold text-gray-800">{file.name}</p>}
              </div>

              <button 
                disabled={!file || uploading}
                onClick={handleUpload}
                className="mt-6 w-full py-3 bg-blue-600 disabled:bg-gray-400 text-white font-bold rounded-lg shadow transition-colors"
              >
                {uploading ? 'Enviando...' : 'Enviar al Contador'}
              </button>

              {success && (
                <div className="mt-4 p-3 bg-green-100 text-green-800 border border-green-200 rounded font-semibold text-center">
                  ¡Documento enviado con éxito!
                </div>
              )}
            </div>

            {/* Downloads Zone */}
            <div>
              <h2 className="text-xl font-bold text-gray-800 mb-4">2. Descargar Reportes y Pagos</h2>
              <p className="text-sm text-gray-600 mb-6">Consulta tus estados financieros ejecutivos y descarga las Líneas de Captura para pagar tus impuestos en el banco.</p>

              <div className="space-y-4">
                <div className="border rounded-lg p-4 flex justify-between items-center bg-white shadow-sm hover:shadow transition-shadow">
                  <div>
                    <h3 className="font-bold text-gray-800">Estado de Resultados (Agosto 2026)</h3>
                    <p className="text-xs text-gray-500">Publicado hace 2 días</p>
                  </div>
                  <button className="px-4 py-2 text-sm font-semibold text-blue-700 bg-blue-50 hover:bg-blue-100 rounded">
                    Descargar PDF
                  </button>
                </div>

                <div className="border border-red-200 rounded-lg p-4 flex justify-between items-center bg-red-50 shadow-sm hover:shadow transition-shadow">
                  <div>
                    <h3 className="font-bold text-red-800">Línea de Captura ISR/IVA (Agosto)</h3>
                    <p className="text-xs text-red-600 font-bold">Vence Hoy (17 de Sept)</p>
                  </div>
                  <button className="px-4 py-2 text-sm font-semibold text-white bg-red-600 hover:bg-red-700 rounded shadow">
                    Pagar / Descargar
                  </button>
                </div>
              </div>
            </div>

          </div>
        </div>
      </div>
    </div>
  );
}
