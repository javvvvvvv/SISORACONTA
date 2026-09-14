"use client";

import React, { useState } from 'react';
import { useTenant } from '@/components/TenantContext';
import { FileText, Download, CheckCircle, AlertTriangle, Book, FileCheck, Layers } from 'lucide-react';

export default function ContabilidadElectronicaPage() {
  const { empresaActiva } = useTenant();
  const [ejercicio, setEjercicio] = useState(new Date().getFullYear());
  const [mes, setMes] = useState(new Date().getMonth() + 1);
  const [tipoSolicitud, setTipoSolicitud] = useState('AF');
  const [numOrden, setNumOrden] = useState('');
  const [tab, setTab] = useState('polizas');
  
  const [loading, setLoading] = useState(false);
  const [xmlData, setXmlData] = useState('');
  const [warnings, setWarnings] = useState<string[]>([]);
  const [cuentaInicio, setCuentaInicio] = useState('102.01.000');
  const [cuentaFin, setCuentaFin] = useState('102.01.999');

  const generarXml = async () => {
    if (!empresaActiva) return;
    setLoading(true);
    setXmlData('');
    setWarnings([]);

    try {
      let url = '';
      if (tab === 'polizas') {
        url = `http://localhost:5123/api/fiscal/anexo24/polizas-xml?ejercicio=${ejercicio}&mes=${mes}&tipoSolicitud=${tipoSolicitud}&numOrden=${numOrden}`;
      } else if (tab === 'cuentas') {
        url = `http://localhost:5123/api/fiscal/anexo24/auxiliar-cuentas-xml?ejercicio=${ejercicio}&mes=${mes}&cuentaInicio=${cuentaInicio}&cuentaFin=${cuentaFin}`;
      } else if (tab === 'folios') {
        url = `http://localhost:5123/api/fiscal/anexo24/auxiliar-folios-xml?ejercicio=${ejercicio}&mes=${mes}`;
      }

      const res = await fetch(url, {
        headers: { 'X-Tenant-RFC': empresaActiva.rfc }
      });
      if (!res.ok) throw new Error('Error al generar XML');
      const data = await res.json();
      
      setXmlData(data.xml);
      setWarnings(data.warnings || []);
    } catch (err) {
      console.error(err);
      setWarnings(['Error de conexión con el motor de Contabilidad Electrónica.']);
    } finally {
      setLoading(false);
    }
  };

  const descargarZip = () => {
    if (!xmlData) return;
    // En un escenario real, aquí generaríamos un .zip usando JSZip o desde el backend.
    // Simulamos descarga del XML directo
    const blob = new Blob([xmlData], { type: 'application/xml' });
    const url = URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = `${empresaActiva?.rfc}_${ejercicio}${mes.toString().padStart(2, '0')}_${tab}.xml`;
    document.body.appendChild(a);
    a.click();
    document.body.removeChild(a);
    URL.revokeObjectURL(url);
  };

  return (
    <div className="p-6 space-y-6 max-w-6xl mx-auto">
      <div>
        <h1 className="text-2xl font-bold flex items-center gap-2">
          <FileCheck className="h-7 w-7 text-green-600" />
          Contabilidad Electrónica (Anexo 24)
        </h1>
        <p className="text-gray-500 mt-1">
          Generación y validación sintáctica de XMLs para auditorías y requerimientos del SAT.
        </p>
      </div>

      <div className="flex border-b">
        {[
          { id: 'polizas', label: 'Pólizas del Periodo', icon: FileText },
          { id: 'cuentas', label: 'Auxiliar de Cuentas', icon: Book },
          { id: 'folios', label: 'Auxiliar de Folios', icon: Layers },
        ].map(t => (
          <button
            key={t.id}
            onClick={() => setTab(t.id)}
            className={`px-4 py-3 font-medium text-sm flex items-center gap-2 ${
              tab === t.id ? 'border-b-2 border-blue-600 text-blue-700' : 'text-gray-500 hover:text-gray-700'
            }`}
          >
            <t.icon className="h-4 w-4" />
            {t.label}
          </button>
        ))}
      </div>

      <div className="bg-white p-5 border rounded-xl shadow-sm space-y-4">
        <h2 className="font-semibold text-gray-800">Parámetros de Generación</h2>
        <div className="grid grid-cols-1 md:grid-cols-4 gap-4">
          <div>
            <label className="block text-xs text-gray-500 mb-1">Ejercicio</label>
            <select value={ejercicio} onChange={e => setEjercicio(Number(e.target.value))} className="w-full p-2 border rounded">
              <option value={2026}>2026</option>
              <option value={2025}>2025</option>
            </select>
          </div>
          <div>
            <label className="block text-xs text-gray-500 mb-1">Mes</label>
            <select value={mes} onChange={e => setMes(Number(e.target.value))} className="w-full p-2 border rounded">
              {Array.from({ length: 12 }, (_, i) => (
                <option key={i+1} value={i+1}>Mes {i+1}</option>
              ))}
            </select>
          </div>
          
          {tab === 'polizas' && (
            <>
              <div>
                <label className="block text-xs text-gray-500 mb-1">Tipo de Solicitud</label>
                <select value={tipoSolicitud} onChange={e => setTipoSolicitud(e.target.value)} className="w-full p-2 border rounded">
                  <option value="AF">Acto de Fiscalización (AF)</option>
                  <option value="FC">Fiscalización Compulsa (FC)</option>
                  <option value="DE">Devolución (DE)</option>
                  <option value="CO">Compensación (CO)</option>
                </select>
              </div>
              <div>
                <label className="block text-xs text-gray-500 mb-1">Núm. Orden / Trámite</label>
                <input 
                  type="text" 
                  value={numOrden} 
                  onChange={e => setNumOrden(e.target.value)} 
                  placeholder="ABC1234567/89" 
                  className="w-full p-2 border rounded"
                />
              </div>
            </>
          )}

          {tab === 'cuentas' && (
            <>
              <div>
                <label className="block text-xs text-gray-500 mb-1">Cuenta Inicial</label>
                <input type="text" value={cuentaInicio} onChange={e => setCuentaInicio(e.target.value)} className="w-full p-2 border rounded" />
              </div>
              <div>
                <label className="block text-xs text-gray-500 mb-1">Cuenta Final</label>
                <input type="text" value={cuentaFin} onChange={e => setCuentaFin(e.target.value)} className="w-full p-2 border rounded" />
              </div>
            </>
          )}
        </div>

        <div className="flex justify-end pt-2">
          <button 
            onClick={generarXml} 
            disabled={loading}
            className="px-4 py-2 bg-blue-600 text-white rounded-md font-medium hover:bg-blue-700 transition"
          >
            {loading ? 'Generando...' : 'Generar y Validar XML'}
          </button>
        </div>
      </div>

      {warnings.length > 0 && (
        <div className="bg-yellow-50 border-l-4 border-yellow-400 p-4 rounded-md">
          <div className="flex items-center gap-2 mb-2">
            <AlertTriangle className="h-5 w-5 text-yellow-600" />
            <h3 className="text-yellow-800 font-semibold text-sm">Advertencias de Validación XSD</h3>
          </div>
          <ul className="list-disc list-inside text-sm text-yellow-700 space-y-1 pl-2">
            {warnings.map((w, i) => <li key={i}>{w}</li>)}
          </ul>
        </div>
      )}

      {xmlData && warnings.length === 0 && (
        <div className="bg-green-50 border-l-4 border-green-400 p-4 rounded-md flex justify-between items-center">
          <div className="flex items-center gap-2">
            <CheckCircle className="h-5 w-5 text-green-600" />
            <span className="text-green-800 font-medium text-sm">Validación sintáctica correcta. Cero errores estructurales.</span>
          </div>
          <button onClick={descargarZip} className="flex items-center gap-2 text-sm bg-white border border-green-300 text-green-700 px-3 py-1 rounded hover:bg-green-50">
            <Download className="h-4 w-4" />
            Descargar Paquete .ZIP
          </button>
        </div>
      )}

      {xmlData && (
        <div className="bg-gray-900 rounded-xl overflow-hidden shadow-sm">
          <div className="bg-gray-800 px-4 py-2 flex justify-between items-center">
            <span className="text-gray-300 text-xs font-mono">Pre-visualización XML</span>
          </div>
          <pre className="p-4 text-green-400 font-mono text-xs overflow-x-auto max-h-96">
            {xmlData}
          </pre>
        </div>
      )}
    </div>
  );
}
