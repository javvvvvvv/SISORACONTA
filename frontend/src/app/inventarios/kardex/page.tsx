"use client";

import React, { useState } from 'react';
import { ScatterChart, Scatter, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer } from 'recharts';

export default function KardexInventarios() {
  const [sku, setSku] = useState('');
  const [articuloId, setArticuloId] = useState(''); // Normally we'd look this up
  const [data, setData] = useState<any>(null);
  const [loading, setLoading] = useState(false);

  const handleSearch = async () => {
    if (!articuloId) {
      alert('Por favor ingresa un ID de Artículo válido.');
      return;
    }
    setLoading(true);
    try {
      const res = await fetch(`/api/inventarios/kardex/${articuloId}`, {
        headers: { 'X-Tenant-RFC': 'AAA010101AAA' }
      });
      if (!res.ok) throw new Error(await res.text());
      const json = await res.json();
      setData(json);
    } catch (error: any) {
      alert('Error: ' + error.message);
    } finally {
      setLoading(false);
    }
  };

  // Convert for scatter
  const chartData = data?.movimientos?.map((m: any, idx: number) => ({
    x: idx + 1,
    y: m.costoUnitario,
    fecha: new Date(m.fecha).toLocaleDateString(),
    tipo: m.tipoMovimiento === 1 ? 'Entrada' : 'Salida'
  })) || [];

  return (
    <div className="p-8 max-w-7xl mx-auto">
      <h1 className="text-2xl font-bold mb-6">Kardex de Inventarios (NIF C-4)</h1>

      <div className="bg-white p-4 rounded shadow-sm border flex gap-4 items-end mb-6">
        <div className="flex-1">
          <label className="block text-sm font-semibold text-gray-700 mb-1">ID de Artículo</label>
          <input 
            type="text" 
            className="w-full border rounded p-2"
            value={articuloId}
            onChange={(e) => setArticuloId(e.target.value)}
            placeholder="Ej. GUID del artículo"
          />
        </div>
        <button 
          onClick={handleSearch}
          className="px-6 py-2 bg-blue-600 text-white font-semibold rounded hover:bg-blue-700"
        >
          {loading ? 'Buscando...' : 'Consultar Kardex'}
        </button>
      </div>

      {data && (
        <>
          <div className="bg-blue-50 border border-blue-100 p-4 rounded mb-6 flex justify-between">
            <div>
              <h2 className="text-xl font-bold">{data.articulo.sku} - {data.articulo.descripcion}</h2>
              <p className="text-sm text-gray-600">Método de Valuación: {data.articulo.metodoValuacion === 1 ? 'PEPS (Primeras Entradas, Primeras Salidas)' : 'Costo Promedio Ponderado'}</p>
            </div>
            <div className="text-right">
              <p className="text-sm text-gray-600">Existencia Actual</p>
              <p className="text-2xl font-bold text-blue-700">{data.movimientos[data.movimientos.length - 1]?.existenciaFisica ?? 0} {data.articulo.unidadMedidaSat}</p>
            </div>
          </div>

          <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
            <div className="lg:col-span-2 bg-white rounded shadow-sm border p-4">
              <h3 className="font-bold mb-4">Movimientos del Periodo</h3>
              <div className="overflow-x-auto">
                <table className="w-full text-sm text-left whitespace-nowrap">
                  <thead className="bg-gray-50 border-b">
                    <tr>
                      <th className="px-3 py-2">Fecha</th>
                      <th className="px-3 py-2">Documento</th>
                      <th className="px-3 py-2">Movimiento</th>
                      <th className="px-3 py-2 text-right">Cant.</th>
                      <th className="px-3 py-2 text-right">Existencia</th>
                      <th className="px-3 py-2 text-right">Costo Unit.</th>
                      <th className="px-3 py-2 text-right">Debe</th>
                      <th className="px-3 py-2 text-right">Haber</th>
                      <th className="px-3 py-2 text-right">Saldo</th>
                    </tr>
                  </thead>
                  <tbody>
                    {data.movimientos.map((m: any) => (
                      <tr key={m.id} className="border-b hover:bg-gray-50">
                        <td className="px-3 py-2">{new Date(m.fecha).toLocaleDateString()}</td>
                        <td className="px-3 py-2 font-mono">{m.folioDocumento ?? '-'}</td>
                        <td className="px-3 py-2">
                          <span className={`px-2 py-1 rounded text-xs ${m.tipoMovimiento === 1 ? 'bg-green-100 text-green-800' : 'bg-red-100 text-red-800'}`}>
                            {m.tipoMovimiento === 1 ? 'ENTRADA' : 'SALIDA'}
                          </span>
                        </td>
                        <td className="px-3 py-2 text-right font-bold">{m.cantidad}</td>
                        <td className="px-3 py-2 text-right">{m.existenciaFisica}</td>
                        <td className="px-3 py-2 text-right">${m.costoUnitario.toFixed(2)}</td>
                        <td className="px-3 py-2 text-right text-blue-600">{m.tipoMovimiento === 1 ? `$${m.costoTotal.toFixed(2)}` : ''}</td>
                        <td className="px-3 py-2 text-right text-green-600">{m.tipoMovimiento === 2 ? `$${m.costoTotal.toFixed(2)}` : ''}</td>
                        <td className="px-3 py-2 text-right font-bold">${m.saldoMonetario.toFixed(2)}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </div>

            <div className="bg-white rounded shadow-sm border p-4">
              <h3 className="font-bold mb-4">Dispersión de Precios Unitarios</h3>
              <div className="h-64">
                <ResponsiveContainer width="100%" height="100%">
                  <ScatterChart margin={{ top: 20, right: 20, bottom: 20, left: 20 }}>
                    <CartesianGrid />
                    <XAxis type="number" dataKey="x" name="Índice" />
                    <YAxis type="number" dataKey="y" name="Precio" />
                    <Tooltip cursor={{ strokeDasharray: '3 3' }} content={({ active, payload }) => {
                      if (active && payload && payload.length) {
                        return (
                          <div className="bg-white border p-2 text-sm shadow">
                            <p>{payload[0].payload.tipo} - {payload[0].payload.fecha}</p>
                            <p className="font-bold text-blue-600">${payload[0].payload.y.toFixed(2)}</p>
                          </div>
                        );
                      }
                      return null;
                    }} />
                    <Scatter name="Precios" data={chartData} fill="#3b82f6" />
                  </ScatterChart>
                </ResponsiveContainer>
              </div>
              <p className="text-xs text-gray-500 mt-4 text-center">Evolución de los costos en el tiempo según método de valuación.</p>
            </div>
          </div>
        </>
      )}
    </div>
  );
}
