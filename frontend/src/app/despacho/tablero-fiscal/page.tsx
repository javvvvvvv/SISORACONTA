"use client";

import React, { useState } from 'react';

export default function TableroFiscalDespacho() {
  const [clientes] = useState([
    {
      rfc: 'AAA010101AAA',
      nombre: 'Empresa A S.A. de C.V.',
      obligaciones: [
        { tipo: 'Pago Provisional ISR', estado: 'Pendiente', limite: '2026-10-17' },
        { tipo: 'DIOT', estado: 'Completada', limite: '2026-10-31' },
        { tipo: 'Balanza SAT', estado: 'En Revision', limite: '2026-10-05' }
      ],
      rentabilidad: { margen: 8000, costo: 7000 }
    },
    {
      rfc: 'BBB020202BBB',
      nombre: 'Comercializadora B S.C.',
      obligaciones: [
        { tipo: 'Pago Provisional ISR', estado: 'Pendiente', limite: '2026-10-17' },
        { tipo: 'Pago Provisional IVA', estado: 'Pendiente', limite: '2026-10-17' },
      ],
      rentabilidad: { margen: -1500, costo: 16500 } // Perdiendo dinero con este cliente
    }
  ]);

  const getStatusColor = (estado: string) => {
    switch (estado) {
      case 'Completada': return 'bg-green-100 text-green-800 border-green-200';
      case 'En Revision': return 'bg-yellow-100 text-yellow-800 border-yellow-200';
      default: return 'bg-red-100 text-red-800 border-red-200';
    }
  };

  return (
    <div className="p-8 max-w-7xl mx-auto">
      <h1 className="text-3xl font-bold mb-8 text-gray-800">Tablero de Control Fiscal (Practice Management)</h1>

      <div className="grid grid-cols-1 md:grid-cols-2 gap-8">
        {clientes.map(c => (
          <div key={c.rfc} className="bg-white rounded-lg shadow border p-6">
            <div className="flex justify-between items-start mb-4 border-b pb-4">
              <div>
                <h2 className="text-xl font-bold text-gray-800">{c.nombre}</h2>
                <p className="text-sm text-gray-500">{c.rfc}</p>
              </div>
              <div className={`text-right p-2 rounded ${c.rentabilidad.margen >= 0 ? 'bg-green-50' : 'bg-red-50'}`}>
                <p className="text-xs font-bold uppercase text-gray-500">Rentabilidad Mensual</p>
                <p className={`font-black text-lg ${c.rentabilidad.margen >= 0 ? 'text-green-700' : 'text-red-700'}`}>
                  ${c.rentabilidad.margen.toLocaleString('es-MX')}
                </p>
                <p className="text-xs text-gray-400">Costo H-H: ${c.rentabilidad.costo.toLocaleString('es-MX')}</p>
              </div>
            </div>

            <h3 className="font-semibold text-gray-700 mb-3">Matriz de Obligaciones</h3>
            <div className="space-y-3">
              {c.obligaciones.map((o, idx) => (
                <div key={idx} className={`p-3 rounded border flex justify-between items-center ${getStatusColor(o.estado)}`}>
                  <div>
                    <p className="font-bold">{o.tipo}</p>
                    <p className="text-xs opacity-80">Vence: {o.limite}</p>
                  </div>
                  <div>
                    <span className="font-semibold text-sm uppercase tracking-wider">{o.estado}</span>
                  </div>
                </div>
              ))}
            </div>
            <button className="mt-4 w-full py-2 bg-gray-100 hover:bg-gray-200 text-gray-800 font-semibold rounded text-sm transition-colors">
              Registrar Timesheet / Actividad
            </button>
          </div>
        ))}
      </div>
    </div>
  );
}
