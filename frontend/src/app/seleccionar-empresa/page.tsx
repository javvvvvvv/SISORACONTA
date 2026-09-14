"use client";

import React, { useState } from 'react';
import { useRouter } from 'next/navigation';
import { useTenant } from '@/components/TenantContext';
import { Building2, ArrowRight } from 'lucide-react';

export default function SeleccionarEmpresaPage() {
  const router = useRouter();
  const { empresas, setEmpresaActiva } = useTenant();
  const [selected, setSelected] = useState('');

  const handleContinuar = () => {
    if (selected) {
      const empresa = empresas.find(e => e.rfc === selected);
      if (empresa) {
        setEmpresaActiva(empresa);
        router.push('/dashboard');
      }
    }
  };

  return (
    <div className="min-h-screen bg-gray-50 flex flex-col items-center justify-center p-4">
      <div className="w-full max-w-xl bg-white rounded-2xl shadow-xl overflow-hidden border">
        <div className="bg-blue-900 p-8 text-center">
          <Building2 size={48} className="mx-auto text-blue-200 mb-4" />
          <h1 className="text-2xl font-bold text-white">Selecciona tu Empresa</h1>
          <p className="text-blue-200 mt-2">¿Con qué base de datos fiscal deseas trabajar hoy?</p>
        </div>
        <div className="p-6">
          <div className="space-y-3">
            {empresas.map((e) => (
              <div 
                key={e.rfc}
                onClick={() => setSelected(e.rfc)}
                className={`p-4 rounded-xl border-2 cursor-pointer transition-colors ${selected === e.rfc ? 'border-blue-500 bg-blue-50' : 'border-gray-200 hover:border-blue-300'}`}
              >
                <div className="flex justify-between items-center">
                  <div>
                    <h3 className="font-bold text-gray-800">{e.razonSocial}</h3>
                    <div className="flex gap-2 text-xs mt-1">
                      <span className="bg-gray-200 text-gray-700 px-2 py-0.5 rounded font-mono">{e.rfc}</span>
                      <span className="text-gray-500">{e.regimen}</span>
                    </div>
                  </div>
                  <div className={`w-6 h-6 rounded-full border-2 flex items-center justify-center ${selected === e.rfc ? 'border-blue-500 bg-blue-500' : 'border-gray-300'}`}>
                    {selected === e.rfc && <div className="w-2 h-2 bg-white rounded-full" />}
                  </div>
                </div>
              </div>
            ))}
          </div>
          <div className="mt-8">
            <button 
              disabled={!selected}
              onClick={handleContinuar}
              className="w-full bg-blue-600 text-white font-bold py-3 rounded-lg flex items-center justify-center gap-2 hover:bg-blue-700 disabled:opacity-50 transition-opacity"
            >
              Entrar al ERP <ArrowRight size={20} />
            </button>
          </div>
        </div>
      </div>
    </div>
  );
}
