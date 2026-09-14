"use client";

import React, { useState, useEffect, useMemo } from 'react';
import { useTenant } from '@/components/TenantContext';
import { ShieldAlert, AlertTriangle, Info, RefreshCw, CheckCircle, Search, FileText } from 'lucide-react';

interface Discrepancia {
  id: string;
  categoria: string;
  uuidCfdi: string | null;
  detalles: string;
  fechaDeteccion: string;
  estatus: string;
  severidad?: string; 
}

export default function AuditorDiscrepanciasPage() {
  const { empresaActiva } = useTenant();
  const [ejercicio, setEjercicio] = useState(new Date().getFullYear());
  const [mes, setMes] = useState(new Date().getMonth() + 1);
  const [loading, setLoading] = useState(false);
  const [discrepancias, setDiscrepancias] = useState<Discrepancia[]>([]);
  const [filtroSeveridad, setFiltroSeveridad] = useState<string>('Todas');

  const cargarDiscrepancias = async () => {
    if (!empresaActiva) return;
    setLoading(true);
    try {
      const res = await fetch(`http://localhost:5123/api/fiscal/auditoria/discrepancias?ejercicio=${ejercicio}&mes=${mes}`, {
        headers: { 'X-Tenant-RFC': empresaActiva.rfc }
      });
      if (!res.ok) throw new Error('Failed to fetch');
      const data: Discrepancia[] = await res.json();
      
      // Asignar severidad mapeando la categoría
      const mapeadas = data.map(d => {
        let severidad = 'Informativo';
        if (d.categoria === 'CancelacionesNoReflejadas') severidad = 'Crítico';
        if (d.categoria === 'ComprobantesHuerfanos') severidad = 'Advertencia';
        if (d.categoria === 'InconsistenciaMetodoPago') severidad = 'Advertencia';
        if (d.categoria === 'DiscrepanciaRetenciones') severidad = 'Crítico';
        return { ...d, severidad };
      });
      
      setDiscrepancias(mapeadas);
    } catch (err) {
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    cargarDiscrepancias();
  }, [empresaActiva, ejercicio, mes]);

  const filtradas = useMemo(() => {
    if (filtroSeveridad === 'Todas') return discrepancias;
    return discrepancias.filter(d => d.severidad === filtroSeveridad);
  }, [discrepancias, filtroSeveridad]);

  const totalesPorCategoria = useMemo(() => {
    return {
      CancelacionesNoReflejadas: discrepancias.filter(d => d.categoria === 'CancelacionesNoReflejadas').length,
      ComprobantesHuerfanos: discrepancias.filter(d => d.categoria === 'ComprobantesHuerfanos').length,
      InconsistenciaMetodoPago: discrepancias.filter(d => d.categoria === 'InconsistenciaMetodoPago').length,
      DiscrepanciaRetenciones: discrepancias.filter(d => d.categoria === 'DiscrepanciaRetenciones').length,
    };
  }, [discrepancias]);

  return (
    <div className="p-6 space-y-6 max-w-7xl mx-auto">
      <div className="flex flex-col md:flex-row md:items-center justify-between gap-4">
        <div>
          <h1 className="text-2xl font-bold flex items-center gap-2">
            <ShieldAlert className="h-7 w-7 text-red-600" />
            Auditoría Fiscal Continua
          </h1>
          <p className="text-gray-500 mt-1">
            Supervisión automática contra contingencias tributarias y discrepancias con el SAT.
          </p>
        </div>
        
        <div className="flex gap-2 items-center">
          <select 
            value={mes} 
            onChange={(e) => setMes(Number(e.target.value))}
            className="p-2 border rounded-md"
          >
            {Array.from({ length: 12 }, (_, i) => (
              <option key={i+1} value={i+1}>Mes {i+1}</option>
            ))}
          </select>
          <select 
            value={ejercicio} 
            onChange={(e) => setEjercicio(Number(e.target.value))}
            className="p-2 border rounded-md"
          >
            <option value={2026}>2026</option>
            <option value={2025}>2025</option>
          </select>
          <button 
            onClick={cargarDiscrepancias} 
            disabled={loading} 
            className="px-4 py-2 bg-gray-100 hover:bg-gray-200 border border-gray-300 rounded-md font-medium flex items-center gap-2"
          >
            {loading ? <RefreshCw className="animate-spin h-4 w-4" /> : <Search className="h-4 w-4" />}
            Escanear
          </button>
        </div>
      </div>

      {/* 4 Tarjetas Semafóricas */}
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
        <div className="bg-red-50 border border-red-200 rounded-xl p-4 flex flex-col justify-between">
          <div className="flex justify-between items-start">
            <h3 className="text-red-800 font-medium text-sm">Cancelaciones No Reflejadas</h3>
            <AlertTriangle className="h-5 w-5 text-red-500" />
          </div>
          <span className="text-3xl font-bold text-red-700 mt-2">{totalesPorCategoria.CancelacionesNoReflejadas}</span>
        </div>
        
        <div className="bg-orange-50 border border-orange-200 rounded-xl p-4 flex flex-col justify-between">
          <div className="flex justify-between items-start">
            <h3 className="text-orange-800 font-medium text-sm">Comprobantes Huérfanos</h3>
            <Info className="h-5 w-5 text-orange-500" />
          </div>
          <span className="text-3xl font-bold text-orange-700 mt-2">{totalesPorCategoria.ComprobantesHuerfanos}</span>
        </div>

        <div className="bg-amber-50 border border-amber-200 rounded-xl p-4 flex flex-col justify-between">
          <div className="flex justify-between items-start">
            <h3 className="text-amber-800 font-medium text-sm">Inconsistencia PUE vs Flujo</h3>
            <AlertTriangle className="h-5 w-5 text-amber-500" />
          </div>
          <span className="text-3xl font-bold text-amber-700 mt-2">{totalesPorCategoria.InconsistenciaMetodoPago}</span>
        </div>

        <div className="bg-rose-50 border border-rose-200 rounded-xl p-4 flex flex-col justify-between">
          <div className="flex justify-between items-start">
            <h3 className="text-rose-800 font-medium text-sm">Discrepancia Retenciones</h3>
            <ShieldAlert className="h-5 w-5 text-rose-500" />
          </div>
          <span className="text-3xl font-bold text-rose-700 mt-2">{totalesPorCategoria.DiscrepanciaRetenciones}</span>
        </div>
      </div>

      <div className="bg-white border rounded-xl overflow-hidden shadow-sm">
        <div className="p-4 border-b bg-gray-50 flex justify-between items-center">
          <h2 className="font-semibold text-gray-800">Cuadrícula de Resolución Rápida</h2>
          
          <div className="flex bg-white rounded-md border shadow-sm p-1">
            {['Todas', 'Crítico', 'Advertencia', 'Informativo'].map(sev => (
              <button
                key={sev}
                onClick={() => setFiltroSeveridad(sev)}
                className={`px-3 py-1 text-sm font-medium rounded-sm transition-colors ${
                  filtroSeveridad === sev 
                    ? 'bg-blue-100 text-blue-700' 
                    : 'text-gray-500 hover:text-gray-700'
                }`}
              >
                {sev}
              </button>
            ))}
          </div>
        </div>

        <div className="overflow-x-auto">
          <table className="w-full text-sm text-left">
            <thead className="text-xs text-gray-500 uppercase bg-gray-100">
              <tr>
                <th className="px-4 py-3">Severidad</th>
                <th className="px-4 py-3">Categoría</th>
                <th className="px-4 py-3">Detalle del Hallazgo</th>
                <th className="px-4 py-3">UUID Involucrado</th>
                <th className="px-4 py-3 text-right">Acciones Directas</th>
              </tr>
            </thead>
            <tbody>
              {filtradas.length === 0 ? (
                <tr>
                  <td colSpan={5} className="px-4 py-8 text-center text-gray-500">
                    <CheckCircle className="h-10 w-10 text-green-400 mx-auto mb-2" />
                    No se encontraron anomalías con estos filtros. Todo está en orden.
                  </td>
                </tr>
              ) : (
                filtradas.map(d => (
                  <tr key={d.id} className="border-b hover:bg-gray-50">
                    <td className="px-4 py-3">
                      <span className={`px-2 py-1 rounded-full text-xs font-semibold ${
                        d.severidad === 'Crítico' ? 'bg-red-100 text-red-700' :
                        d.severidad === 'Advertencia' ? 'bg-orange-100 text-orange-700' :
                        'bg-blue-100 text-blue-700'
                      }`}>
                        {d.severidad}
                      </span>
                    </td>
                    <td className="px-4 py-3 font-medium text-gray-800">{d.categoria}</td>
                    <td className="px-4 py-3 text-gray-600 max-w-md break-words">{d.detalles}</td>
                    <td className="px-4 py-3 font-mono text-xs text-gray-500">{d.uuidCfdi ?? 'N/A'}</td>
                    <td className="px-4 py-3 text-right space-x-2">
                      <button className="text-xs bg-white border shadow-sm px-2 py-1 rounded hover:bg-gray-50 text-indigo-600">
                        Ver Póliza
                      </button>
                      <button className="text-xs bg-white border shadow-sm px-2 py-1 rounded hover:bg-gray-50 text-orange-600">
                        Solicitar Reemisión
                      </button>
                      <button className="text-xs bg-white border shadow-sm px-2 py-1 rounded hover:bg-red-50 text-red-600">
                        Hacer No Deducible
                      </button>
                    </td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
}
