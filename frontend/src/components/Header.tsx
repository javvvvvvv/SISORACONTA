"use client";

import React, { useState } from 'react';
import { useTenant } from './TenantContext';
import { Search, Bell, User, Lock, Unlock, ChevronDown, Check } from 'lucide-react';

export const Header = () => {
  const { 
    empresas, empresaActiva, setEmpresaActiva, 
    ejercicio, setEjercicio, periodo, setPeriodo, periodoBloqueado 
  } = useTenant();

  const [companyDropdownOpen, setCompanyDropdownOpen] = useState(false);

  return (
    <header className="h-14 bg-white border-b flex items-center justify-between px-6 shadow-sm z-10">
      
      {/* Izquierda: Selector de Empresa */}
      <div className="flex items-center gap-4">
        <div className="relative">
          <button 
            onClick={() => setCompanyDropdownOpen(!companyDropdownOpen)}
            className="flex items-center gap-2 hover:bg-gray-100 p-1.5 px-3 rounded-lg border border-transparent hover:border-gray-200 transition"
          >
            <div className="w-8 h-8 bg-blue-900 text-white rounded font-bold flex items-center justify-center">
              {empresaActiva?.razonSocial.charAt(0)}
            </div>
            <div className="text-left hidden md:block">
              <p className="text-sm font-bold text-gray-800 leading-tight">{empresaActiva?.razonSocial}</p>
              <p className="text-xs text-gray-500 font-mono">{empresaActiva?.rfc}</p>
            </div>
            <ChevronDown size={16} className="text-gray-400" />
          </button>

          {companyDropdownOpen && (
            <div className="absolute top-full left-0 mt-2 w-72 bg-white border rounded-lg shadow-xl py-2 z-50">
              <div className="px-3 pb-2 border-b mb-2">
                <input 
                  type="text" 
                  placeholder="Buscar RFC o Empresa..." 
                  className="w-full bg-gray-100 border-none rounded text-sm p-2 focus:ring-2 focus:ring-blue-500"
                />
              </div>
              {empresas.map(e => (
                <button 
                  key={e.rfc}
                  onClick={() => { setEmpresaActiva(e); setCompanyDropdownOpen(false); }}
                  className="w-full text-left px-4 py-2 hover:bg-blue-50 flex items-center justify-between"
                >
                  <div>
                    <p className="font-semibold text-sm text-gray-800">{e.razonSocial}</p>
                    <p className="text-xs text-gray-500">{e.rfc} • {e.regimen}</p>
                  </div>
                  {e.rfc === empresaActiva?.rfc && <Check size={16} className="text-blue-600" />}
                </button>
              ))}
            </div>
          )}
        </div>

        <div className="h-6 w-px bg-gray-200 hidden md:block"></div>

        {/* Periodo y Ejercicio */}
        <div className="hidden md:flex items-center gap-2">
          <select 
            value={ejercicio} 
            onChange={(e) => setEjercicio(Number(e.target.value))}
            className="text-sm bg-gray-50 border-gray-300 rounded focus:ring-blue-500 py-1"
          >
            <option value={2026}>2026</option>
            <option value={2025}>2025</option>
          </select>
          <select 
            value={periodo} 
            onChange={(e) => setPeriodo(Number(e.target.value))}
            className="text-sm bg-gray-50 border-gray-300 rounded focus:ring-blue-500 py-1"
          >
            {Array.from({length: 13}, (_, i) => i + 1).map(p => (
              <option key={p} value={p}>Mes {p}</option>
            ))}
          </select>
          
          <div className={`flex items-center gap-1 px-2 py-1 rounded text-xs font-bold ${periodoBloqueado ? 'bg-red-100 text-red-800' : 'bg-green-100 text-green-800'}`}>
            {periodoBloqueado ? <Lock size={12}/> : <Unlock size={12}/>}
            {periodoBloqueado ? 'BLOQUEADO' : 'ABIERTO'}
          </div>
        </div>
      </div>

      {/* Derecha: Buscador, Notificaciones, Avatar */}
      <div className="flex items-center gap-4">
        <button className="hidden md:flex items-center gap-2 bg-gray-100 hover:bg-gray-200 px-3 py-1.5 rounded-lg text-gray-500 text-sm transition">
          <Search size={16} />
          <span>Buscar...</span>
          <kbd className="hidden lg:inline-block border bg-white rounded px-1.5 py-0.5 text-xs font-mono">⌘K</kbd>
        </button>

        <button className="relative p-2 text-gray-500 hover:bg-gray-100 rounded-full transition">
          <Bell size={20} />
          <span className="absolute top-1.5 right-1.5 w-2 h-2 bg-red-500 rounded-full border border-white"></span>
        </button>

        <div className="w-8 h-8 rounded-full bg-blue-100 border border-blue-200 flex items-center justify-center text-blue-700 font-bold overflow-hidden cursor-pointer">
          <User size={18} />
        </div>
      </div>

    </header>
  );
};
