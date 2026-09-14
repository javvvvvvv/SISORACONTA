"use client";

import React, { useState, useEffect } from 'react';
import { useTenant } from '@/components/TenantContext';
import { ArrowRightLeft, TrendingUp, AlertCircle, RefreshCw } from 'lucide-react';
import { LineChart, Line, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer } from 'recharts';

interface RevaluacionItemResult {
  cuentaId: string;
  cuentaNombre: string;
  monedaId: string;
  saldoExtranjero: number;
  saldoMxn: number;
  tipoCambioFix: number;
  saldoRevaluadoMxn: number;
  variacionNeta: number;
  cuentaComplementariaId: string;
}

const mockChartData = [
  { name: 'Ene', fix: 17.10 },
  { name: 'Feb', fix: 17.05 },
  { name: 'Mar', fix: 16.80 },
  { name: 'Abr', fix: 16.50 },
  { name: 'May', fix: 16.70 },
  { name: 'Jun', fix: 18.20 },
  { name: 'Jul', fix: 18.50 },
  { name: 'Ago', fix: 19.30 },
  { name: 'Sep', fix: 19.90 },
];

export default function RevaluacionCambiariaPage() {
  const { empresaActiva } = useTenant();
  const [ejercicio, setEjercicio] = useState(new Date().getFullYear());
  const [mes, setMes] = useState(new Date().getMonth() + 1);
  const [loading, setLoading] = useState(false);
  const [generating, setGenerating] = useState(false);
  const [resultados, setResultados] = useState<RevaluacionItemResult[]>([]);
  const [error, setError] = useState('');
  const [mensaje, setMensaje] = useState('');

  const cargarRevaluacion = async () => {
    if (!empresaActiva) return;
    setLoading(true);
    setError('');
    setMensaje('');
    try {
      const res = await fetch(`http://localhost:5123/api/monedas/calcular-revaluacion-cierre?ejercicio=${ejercicio}&mes=${mes}`, {
        method: 'POST',
        headers: { 'X-Tenant-RFC': empresaActiva.rfc }
      });
      if (!res.ok) throw new Error('Error al calcular revaluación cambiaria.');
      const data = await res.json();
      setResultados(data);
    } catch (err: any) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    cargarRevaluacion();
  }, [empresaActiva, ejercicio, mes]);

  const generarPoliza = async () => {
    if (!empresaActiva) return;
    setGenerating(true);
    setError('');
    setMensaje('');
    try {
      const res = await fetch(`http://localhost:5123/api/monedas/generar-poliza-revaluacion?ejercicio=${ejercicio}&mes=${mes}&reversion=true`, {
        method: 'POST',
        headers: { 'X-Tenant-RFC': empresaActiva.rfc }
      });
      if (!res.ok) throw new Error('Error al generar póliza.');
      const data = await res.json();
      setMensaje(data.mensaje);
      setResultados([]); // Limpiar tras generar
    } catch (err: any) {
      setError(err.message);
    } finally {
      setGenerating(false);
    }
  };

  const formatearMonto = (valor: number) => {
    return new Intl.NumberFormat('es-MX', { style: 'currency', currency: 'MXN' }).format(valor);
  };
  const formatearDolar = (valor: number) => {
    return new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(valor);
  };

  return (
    <div className="p-6 space-y-6 max-w-7xl mx-auto">
      <div className="flex flex-col md:flex-row md:items-center justify-between gap-4">
        <div>
          <h1 className="text-2xl font-bold flex items-center gap-2">
            <ArrowRightLeft className="h-6 w-6 text-blue-600" />
            Revaluación Cambiaria NIF B-15
          </h1>
          <p className="text-gray-500">
            Motor de fluctuación cambiaria y revaluación de saldos en moneda extranjera al cierre de mes.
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
            <option value={2024}>2024</option>
          </select>
          <button 
            onClick={cargarRevaluacion} 
            disabled={loading} 
            className="px-4 py-2 bg-gray-100 hover:bg-gray-200 border border-gray-300 rounded-md font-medium flex items-center justify-center transition-colors disabled:opacity-50"
          >
            {loading ? <RefreshCw className="animate-spin h-4 w-4" /> : 'Calcular'}
          </button>
        </div>
      </div>

      {error && (
        <div className="bg-red-50 text-red-700 p-4 rounded-md flex items-center gap-2 border border-red-200">
          <AlertCircle className="h-5 w-5" />
          {error}
        </div>
      )}
      
      {mensaje && (
        <div className="bg-green-50 text-green-700 p-4 rounded-md flex items-center gap-2 border border-green-200">
          <AlertCircle className="h-5 w-5" />
          {mensaje}
        </div>
      )}

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        <div className="lg:col-span-2 bg-white rounded-xl shadow-sm border border-gray-200 overflow-hidden">
          <div className="p-6 border-b border-gray-100">
            <h2 className="text-lg font-semibold text-gray-900">Cuentas Sujetas a Revaluación ({resultados.length})</h2>
          </div>
          <div className="p-0">
            {resultados.length === 0 ? (
              <div className="text-center py-10 text-gray-500">
                No hay cuentas con saldos en moneda extranjera en este periodo o ya fueron revaluadas.
              </div>
            ) : (
              <div className="overflow-x-auto">
                <table className="w-full text-sm text-left">
                  <thead className="text-xs text-gray-700 uppercase bg-gray-50">
                    <tr>
                      <th className="px-4 py-3">Cuenta</th>
                      <th className="px-4 py-3 text-right">Saldo Divisa</th>
                      <th className="px-4 py-3 text-right">TC FIX Cierre</th>
                      <th className="px-4 py-3 text-right">Saldo MXN Actual</th>
                      <th className="px-4 py-3 text-right">Saldo MXN Revaluado</th>
                      <th className="px-4 py-3 text-right">Variación Neta</th>
                    </tr>
                  </thead>
                  <tbody>
                    {resultados.map((item, idx) => (
                      <tr key={idx} className="border-b hover:bg-gray-50">
                        <td className="px-4 py-3 font-medium text-gray-900">{item.cuentaNombre}</td>
                        <td className="px-4 py-3 text-right font-mono text-blue-600">{formatearDolar(item.saldoExtranjero)} {item.monedaId}</td>
                        <td className="px-4 py-3 text-right font-mono">{item.tipoCambioFix.toFixed(4)}</td>
                        <td className="px-4 py-3 text-right font-mono text-gray-500">{formatearMonto(item.saldoMxn)}</td>
                        <td className="px-4 py-3 text-right font-mono text-gray-900 font-semibold">{formatearMonto(item.saldoRevaluadoMxn)}</td>
                        <td className={`px-4 py-3 text-right font-mono font-bold ${item.variacionNeta > 0 ? 'text-green-600' : 'text-red-600'}`}>
                          {item.variacionNeta > 0 ? '+' : ''}{formatearMonto(item.variacionNeta)}
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            )}
          </div>
        </div>

        <div className="bg-white rounded-xl shadow-sm border border-gray-200 overflow-hidden">
          <div className="p-6 border-b border-gray-100">
            <h2 className="text-lg font-semibold text-gray-900 flex items-center gap-2">
              <TrendingUp className="h-5 w-5 text-indigo-500" />
              Histórico FIX (SF43718)
            </h2>
          </div>
          <div className="p-6">
            <div className="h-64 w-full">
              <ResponsiveContainer width="100%" height="100%">
                <LineChart data={mockChartData}>
                  <CartesianGrid strokeDasharray="3 3" vertical={false} />
                  <XAxis dataKey="name" axisLine={false} tickLine={false} tick={{fontSize: 12}} />
                  <YAxis domain={['auto', 'auto']} axisLine={false} tickLine={false} tick={{fontSize: 12}} width={40}/>
                  <Tooltip 
                    formatter={(value: number) => [`$${value.toFixed(4)}`, 'TC FIX']}
                    contentStyle={{borderRadius: '8px', border: 'none', boxShadow: '0 4px 6px -1px rgb(0 0 0 / 0.1)'}}
                  />
                  <Line type="monotone" dataKey="fix" stroke="#4f46e5" strokeWidth={3} dot={{r: 4, strokeWidth: 2}} activeDot={{r: 6}} />
                </LineChart>
              </ResponsiveContainer>
            </div>
            
            <div className="mt-8 pt-4 border-t border-gray-100">
              <button 
                className="w-full bg-blue-600 hover:bg-blue-700 text-white font-medium py-3 px-4 rounded-md flex items-center justify-center transition-colors disabled:opacity-50 disabled:cursor-not-allowed" 
                onClick={generarPoliza}
                disabled={resultados.length === 0 || generating}
              >
                {generating ? <RefreshCw className="animate-spin mr-2 h-5 w-5" /> : null}
                Generar Póliza de Revaluación
              </button>
              <p className="text-xs text-center text-gray-500 mt-3">
                Generará póliza automática al último día del mes y la contrapóliza de reversión el 1er día del mes siguiente.
              </p>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}
