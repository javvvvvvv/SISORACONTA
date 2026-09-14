"use client";

import React, { useState } from 'react';
import { useTenant } from '@/components/TenantContext';
import { Download, Upload, ShieldAlert, CheckCircle, Database } from 'lucide-react';

export default function RespaldosPage() {
  const { empresaActiva } = useTenant();
  const tenantRfc = empresaActiva?.rfc || 'Desconocido';
  
  const [downloading, setDownloading] = useState(false);
  const [showRestoreModal, setShowRestoreModal] = useState(false);
  const [confirmText, setConfirmText] = useState('');
  const [restoreFile, setRestoreFile] = useState<File | null>(null);
  const [expectedHash, setExpectedHash] = useState('');
  const [restoring, setRestoring] = useState(false);
  const [restoreMessage, setRestoreMessage] = useState<{ type: 'success' | 'error', text: string } | null>(null);

  const respaldosMock = [
    { fecha: '2026-09-13 23:00', tipo: 'Automático (Cierre de mes)', tamaño: '14.2 MB', responsable: 'Sistema' },
    { fecha: '2026-09-10 15:30', tipo: 'Manual', tamaño: '14.0 MB', responsable: 'Juan Pérez' }
  ];

  const handleDownload = async () => {
    try {
      setDownloading(true);
      const res = await fetch('http://localhost:5123/api/mantenimiento/respaldos/generar', {
        method: 'POST',
        headers: { 'X-Tenant-RFC': tenantRfc }
      });

      if (!res.ok) throw new Error('Error al generar el respaldo');

      const blob = await res.blob();
      const url = window.URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.href = url;
      a.download = `backup_${tenantRfc}_${new Date().getTime()}.bak`;
      document.body.appendChild(a);
      a.click();
      a.remove();
    } catch (error) {
      alert("Error descargando respaldo");
    } finally {
      setDownloading(false);
    }
  };

  const handleRestore = async () => {
    if (confirmText !== 'RESTAURAR') return;
    if (!restoreFile || !expectedHash) {
      setRestoreMessage({ type: 'error', text: 'Debes seleccionar un archivo y proporcionar su hash SHA-256' });
      return;
    }

    try {
      setRestoring(true);
      setRestoreMessage(null);

      const formData = new FormData();
      formData.append('file', restoreFile);
      formData.append('expectedHash', expectedHash);

      const res = await fetch('http://localhost:5123/api/mantenimiento/respaldos/restaurar', {
        method: 'POST',
        headers: { 'X-Tenant-RFC': tenantRfc },
        body: formData
      });

      const data = await res.json();
      if (!res.ok) throw new Error(data.error || 'Error desconocido al restaurar');

      setRestoreMessage({ type: 'success', text: 'Restauración completada con éxito. Todos los datos han sido recuperados.' });
      setConfirmText('');
      setRestoreFile(null);
      setExpectedHash('');
    } catch (error: any) {
      setRestoreMessage({ type: 'error', text: error.message });
    } finally {
      setRestoring(false);
    }
  };

  return (
    <div className="flex flex-col gap-6 max-w-5xl mx-auto">
      <div className="flex justify-between items-end">
        <div>
          <h1 className="text-2xl font-bold text-gray-800">Resguardos y Recuperación (DRP)</h1>
          <p className="text-gray-500 text-sm mt-1">Gestión de snapshots cifrados AES-256-GCM para {empresaActiva?.razonSocial}</p>
        </div>
        <button 
          onClick={handleDownload}
          disabled={downloading}
          className="bg-blue-600 hover:bg-blue-700 text-white px-4 py-2 rounded shadow flex items-center gap-2 disabled:opacity-50"
        >
          <Download size={18} />
          {downloading ? 'Generando y Cifrando...' : 'Generar Respaldo (.bak)'}
        </button>
      </div>

      <div className="bg-white border rounded-xl overflow-hidden shadow-sm">
        <div className="px-6 py-4 border-b bg-gray-50 flex items-center gap-2">
          <Database size={20} className="text-gray-500"/>
          <h2 className="font-bold text-gray-700">Historial de Snapshots</h2>
        </div>
        <table className="w-full text-left text-sm text-gray-600">
          <thead className="bg-gray-100/50">
            <tr>
              <th className="px-6 py-3 font-semibold">Fecha</th>
              <th className="px-6 py-3 font-semibold">Tipo</th>
              <th className="px-6 py-3 font-semibold">Tamaño</th>
              <th className="px-6 py-3 font-semibold">Responsable</th>
            </tr>
          </thead>
          <tbody className="divide-y">
            {respaldosMock.map((r, i) => (
              <tr key={i} className="hover:bg-gray-50">
                <td className="px-6 py-3 font-mono text-xs">{r.fecha}</td>
                <td className="px-6 py-3">{r.tipo}</td>
                <td className="px-6 py-3">{r.tamaño}</td>
                <td className="px-6 py-3">{r.responsable}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      <div className="bg-red-50 border border-red-200 rounded-xl p-6 flex flex-col md:flex-row gap-6 items-start">
        <div className="bg-red-100 p-3 rounded-full text-red-600 shrink-0">
          <ShieldAlert size={32} />
        </div>
        <div className="flex-1">
          <h3 className="text-lg font-bold text-red-800">Restauración Crítica de Datos</h3>
          <p className="text-red-600 text-sm mt-1 mb-4">
            Advertencia: Restaurar un respaldo eliminará destructivamente todos los catálogos y pólizas actuales de la empresa en operación, sustituyéndolos por el contenido del snapshot. Esta operación es irreversible.
          </p>
          <button 
            onClick={() => setShowRestoreModal(!showRestoreModal)}
            className="bg-red-600 hover:bg-red-700 text-white font-bold py-2 px-6 rounded transition"
          >
            Iniciar Asistente de Restauración
          </button>
        </div>
      </div>

      {showRestoreModal && (
        <div className="bg-white border-2 border-red-300 rounded-xl p-6 shadow-lg">
          <h4 className="font-bold text-gray-800 mb-4 text-lg">Asistente de Restauración de Snapshot</h4>
          
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4 mb-4">
            <div>
              <label className="block text-sm font-semibold mb-1">Archivo de Respaldo (.bak)</label>
              <input 
                type="file" 
                onChange={e => setRestoreFile(e.target.files?.[0] || null)}
                className="w-full border rounded p-2 text-sm"
              />
            </div>
            <div>
              <label className="block text-sm font-semibold mb-1">Firma Criptográfica SHA-256</label>
              <input 
                type="text" 
                value={expectedHash}
                onChange={e => setExpectedHash(e.target.value)}
                placeholder="Ej. a4f5b2..."
                className="w-full border rounded p-2 text-sm font-mono"
              />
            </div>
          </div>

          <div className="bg-gray-50 border rounded p-4 mb-4">
            <p className="text-sm text-gray-700 mb-2">Para confirmar que comprende que <strong>toda la información actual se borrará</strong>, escriba la palabra <strong>RESTAURAR</strong>:</p>
            <input 
              type="text"
              value={confirmText}
              onChange={e => setConfirmText(e.target.value)}
              className="border p-2 rounded text-sm font-bold w-full md:w-1/2"
              placeholder="RESTAURAR"
            />
          </div>

          <div className="flex justify-end gap-3">
            <button 
              onClick={() => setShowRestoreModal(false)}
              className="text-gray-500 hover:text-gray-700 font-semibold px-4"
            >
              Cancelar
            </button>
            <button 
              onClick={handleRestore}
              disabled={confirmText !== 'RESTAURAR' || restoring}
              className="bg-red-600 text-white font-bold px-6 py-2 rounded hover:bg-red-700 disabled:opacity-50 flex items-center gap-2"
            >
              <Upload size={18} />
              {restoring ? 'Desencriptando y Restaurando...' : 'Ejecutar Restauración Crítica'}
            </button>
          </div>

          {restoreMessage && (
            <div className={`mt-4 p-4 rounded flex items-start gap-2 ${restoreMessage.type === 'error' ? 'bg-red-100 text-red-800' : 'bg-green-100 text-green-800'}`}>
              {restoreMessage.type === 'error' ? <ShieldAlert size={20} className="shrink-0 mt-0.5" /> : <CheckCircle size={20} className="shrink-0 mt-0.5" />}
              <span className="font-semibold">{restoreMessage.text}</span>
            </div>
          )}
        </div>
      )}

    </div>
  );
}
