"use client";

import React, { useState } from 'react';
import { useTenant } from '@/components/TenantContext';

export default function PolizasPage() {
  const { empresaActiva } = useTenant();
  const tenantRfc = empresaActiva?.rfc || 'DEMO010101DEM';
  const [concepto, setConcepto] = useState('');
  const [loading, setLoading] = useState(false);
  const [msg, setMsg] = useState('');
  const [collisionWarning, setCollisionWarning] = useState(false);
  const [polizaGuardada, setPolizaGuardada] = useState<any>(null);

  const guardarPoliza = async () => {
    setLoading(true);
    setMsg('');
    setCollisionWarning(false);
    
    // UUID Generation for Idempotency
    const idempotencyKey = crypto.randomUUID();

    try {
      // Mocking the endpoint to /api/polizas
      const res = await fetch('http://localhost:5123/api/polizas', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          'X-Tenant-RFC': tenantRfc || 'DEMO',
          'X-Idempotency-Key': idempotencyKey,
        },
        body: JSON.stringify({
          concepto,
          fecha: new Date().toISOString(),
          version: polizaGuardada?.version || 0 
        }),
      });

      if (res.status === 409) {
        setCollisionWarning(true);
        return;
      }

      if (res.ok) {
        const data = await res.json();
        setMsg(data.Mensaje || 'Póliza guardada exitosamente.');
        setPolizaGuardada(data.Poliza);
      } else {
        setMsg('Error al guardar la póliza.');
      }
    } catch (e) {
      setMsg('Error de red al guardar.');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="p-8 max-w-4xl mx-auto">
      <h1 className="text-2xl font-bold mb-6">Registro de Pólizas (Alta Concurrencia)</h1>

      {collisionWarning && (
        <div className="bg-red-50 border-l-4 border-red-500 p-4 mb-6">
          <h3 className="text-red-800 font-bold">¡Colisión Detectada! (HTTP 409)</h3>
          <p className="text-red-700">
            Otro usuario ha modificado este registro recientemente o está intentando conciliarlo. 
            El servidor ha bloqueado tu cambio mediante Concurrencia Optimista.
          </p>
          <div className="mt-4 flex gap-4">
            <button className="px-4 py-2 bg-red-600 text-white rounded text-sm hover:bg-red-700">
              Forzar Sobrescritura
            </button>
            <button onClick={() => setCollisionWarning(false)} className="px-4 py-2 bg-white border border-red-300 text-red-700 rounded text-sm hover:bg-red-50">
              Recargar Datos (Recomendado)
            </button>
          </div>
        </div>
      )}

      <div className="bg-white p-6 border rounded shadow-sm">
        <div className="mb-4">
          <label className="block text-sm font-medium text-gray-700 mb-1">Concepto de la Póliza</label>
          <input 
            type="text" 
            value={concepto}
            onChange={(e) => setConcepto(e.target.value)}
            className="w-full border p-2 rounded focus:ring focus:ring-indigo-200"
            placeholder="Ej. Provisión de Nómina Quincenal..."
          />
        </div>

        <button 
          onClick={guardarPoliza}
          disabled={loading || !concepto}
          className="bg-indigo-600 text-white px-6 py-2 rounded font-medium hover:bg-indigo-700 disabled:opacity-50"
        >
          {loading ? 'Guardando...' : 'Asentar Póliza'}
        </button>

        {msg && <p className="mt-4 text-green-700 font-medium">{msg}</p>}
      </div>
    </div>
  );
}
