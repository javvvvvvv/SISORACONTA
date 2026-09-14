"use client";

import React, { useState } from 'react';

export default function DeclaracionAnual() {
  const [activeTab, setActiveTab] = useState('conciliacion');

  // Dummy state for Conciliacion
  const [utilidad, setUtilidad] = useState(1000000);
  const [ingresosFiscales, setIngresosFiscales] = useState(50000);
  const [deduccionesContables, setDeduccionesContables] = useState(130000);
  const [deduccionesFiscales, setDeduccionesFiscales] = useState(120000);
  const [ingresosContables, setIngresosContables] = useState(0);

  const resFiscal = utilidad + ingresosFiscales + deduccionesContables - deduccionesFiscales - ingresosContables;

  return (
    <div className="p-8 max-w-7xl mx-auto">
      <h1 className="text-3xl font-bold mb-6 text-gray-800">Declaración Anual - Título II LISR</h1>

      <div className="flex space-x-4 border-b mb-6">
        <button 
          onClick={() => setActiveTab('ajuste')}
          className={`px-4 py-2 font-semibold ${activeTab === 'ajuste' ? 'border-b-2 border-blue-600 text-blue-600' : 'text-gray-500 hover:text-blue-500'}`}
        >
          Ajuste Anual por Inflación
        </button>
        <button 
          onClick={() => setActiveTab('cufin')}
          className={`px-4 py-2 font-semibold ${activeTab === 'cufin' ? 'border-b-2 border-blue-600 text-blue-600' : 'text-gray-500 hover:text-blue-500'}`}
        >
          CUFIN y CUCA
        </button>
        <button 
          onClick={() => setActiveTab('conciliacion')}
          className={`px-4 py-2 font-semibold ${activeTab === 'conciliacion' ? 'border-b-2 border-blue-600 text-blue-600' : 'text-gray-500 hover:text-blue-500'}`}
        >
          Conciliación Contable-Fiscal
        </button>
      </div>

      {activeTab === 'ajuste' && (
        <div className="bg-white p-6 rounded shadow border">
          <h2 className="text-xl font-bold mb-4 text-gray-700">Cédula: Ajuste Anual por Inflación (Art. 44, 45 y 46 LISR)</h2>
          <div className="grid grid-cols-2 gap-8">
            <div>
              <h3 className="font-semibold bg-gray-100 p-2 text-center border">Saldos de Créditos (Art. 45)</h3>
              <table className="w-full text-sm text-right mt-2">
                <tbody>
                  {[...Array(12)].map((_, i) => (
                    <tr key={i} className="border-b"><td className="p-2 text-left">Mes {i+1}</td><td className="p-2">$100,000.00</td></tr>
                  ))}
                  <tr className="font-bold bg-gray-50 border-t-2"><td className="p-2 text-left">Suma</td><td className="p-2">$1,200,000.00</td></tr>
                  <tr className="font-bold text-blue-700"><td className="p-2 text-left">Promedio Anual</td><td className="p-2">$100,000.00</td></tr>
                </tbody>
              </table>
            </div>
            <div>
              <h3 className="font-semibold bg-gray-100 p-2 text-center border">Saldos de Deudas (Art. 46)</h3>
              <table className="w-full text-sm text-right mt-2">
                <tbody>
                  {[...Array(12)].map((_, i) => (
                    <tr key={i} className="border-b"><td className="p-2 text-left">Mes {i+1}</td><td className="p-2">$150,000.00</td></tr>
                  ))}
                  <tr className="font-bold bg-gray-50 border-t-2"><td className="p-2 text-left">Suma</td><td className="p-2">$1,800,000.00</td></tr>
                  <tr className="font-bold text-blue-700"><td className="p-2 text-left">Promedio Anual</td><td className="p-2">$150,000.00</td></tr>
                </tbody>
              </table>
            </div>
          </div>
          <div className="mt-8 bg-blue-50 p-4 border rounded text-lg">
            <p><strong>Diferencia:</strong> $50,000.00 (Mayor Promedio de Deudas)</p>
            <p><strong>Factor de Ajuste (INPC):</strong> 0.0833</p>
            <p className="mt-2 text-2xl font-black text-red-600">Ajuste Anual Acumulable: $4,165.00</p>
          </div>
        </div>
      )}

      {activeTab === 'cufin' && (
        <div className="bg-white p-6 rounded shadow border">
          <h2 className="text-xl font-bold mb-4 text-gray-700">Actualización Histórica de CUFIN y CUCA</h2>
          <div className="relative border-l-2 border-blue-500 ml-4 pl-6 space-y-8">
            <div>
              <span className="absolute -left-3 bg-blue-500 w-6 h-6 rounded-full border-4 border-white"></span>
              <h3 className="font-bold">Saldo Inicial 2025</h3>
              <p className="text-sm text-gray-600">CUFIN: $1,000,000.00 | CUCA: $500,000.00</p>
            </div>
            <div>
              <span className="absolute -left-3 bg-green-500 w-6 h-6 rounded-full border-4 border-white"></span>
              <h3 className="font-bold">Actualización por Inflación (Factor 1.0833)</h3>
              <p className="text-sm text-gray-600">CUFIN Actualizada: $1,083,300.00 | CUCA Actualizada: $541,650.00</p>
            </div>
            <div>
              <span className="absolute -left-3 bg-yellow-500 w-6 h-6 rounded-full border-4 border-white"></span>
              <h3 className="font-bold">UFIN del Ejercicio (+) / Dividendos (-)</h3>
              <p className="text-sm text-gray-600">+ $200,000.00 (UFIN) | - $50,000.00 (Pago de Dividendos)</p>
            </div>
            <div>
              <span className="absolute -left-3 bg-blue-500 w-6 h-6 rounded-full border-4 border-white"></span>
              <h3 className="font-bold text-lg text-blue-700">Saldo Final Actualizado 2026</h3>
              <p className="text-lg font-bold">CUFIN: $1,233,300.00 | CUCA: $641,650.00</p>
            </div>
          </div>
        </div>
      )}

      {activeTab === 'conciliacion' && (
        <div className="bg-white p-6 rounded shadow border">
          <h2 className="text-xl font-bold mb-4 text-gray-700">Conciliación Contable-Fiscal (Vaciado SAT)</h2>
          
          <div className="space-y-4 max-w-3xl text-sm">
            <div className="flex justify-between items-center border-b pb-2">
              <span className="font-semibold text-base">Utilidad Neta del Ejercicio (Contable)</span>
              <input type="number" className="border rounded p-1 text-right bg-gray-50" readOnly value={utilidad} />
            </div>

            <div className="flex justify-between items-center text-blue-700 pl-4">
              <span>(+) Ingresos Fiscales No Contables (Ajuste Anual, Anticipos)</span>
              <input type="number" className="border rounded p-1 text-right" value={ingresosFiscales} onChange={e=>setIngresosFiscales(Number(e.target.value))} />
            </div>

            <div className="flex justify-between items-center text-blue-700 pl-4">
              <span>(+) Deducciones Contables No Fiscales (Depreciación Contable, No deducibles)</span>
              <input type="number" className="border rounded p-1 text-right" value={deduccionesContables} onChange={e=>setDeduccionesContables(Number(e.target.value))} />
            </div>

            <div className="flex justify-between items-center text-red-700 pl-4 border-t pt-2">
              <span>(-) Deducciones Fiscales No Contables (Deducción Inversiones)</span>
              <input type="number" className="border rounded p-1 text-right" value={deduccionesFiscales} onChange={e=>setDeduccionesFiscales(Number(e.target.value))} />
            </div>

            <div className="flex justify-between items-center text-red-700 pl-4">
              <span>(-) Ingresos Contables No Fiscales</span>
              <input type="number" className="border rounded p-1 text-right" value={ingresosContables} onChange={e=>setIngresosContables(Number(e.target.value))} />
            </div>

            <div className="flex justify-between items-center border-t-4 border-black pt-4 mt-4">
              <span className="text-xl font-black">Resultado Fiscal (Pérdida si es negativo)</span>
              <span className="text-2xl font-black text-green-700">${resFiscal.toLocaleString('es-MX', {minimumFractionDigits: 2})}</span>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
