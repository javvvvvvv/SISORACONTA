"use client";

import React, { useState } from 'react';
import Link from 'next/link';
import { usePathname } from 'next/navigation';
import { 
  LayoutDashboard, 
  FileText, 
  BookOpen, 
  Landmark, 
  ShieldCheck, 
  Package, 
  BarChart4, 
  Users,
  ChevronLeft,
  ChevronRight
} from 'lucide-react';

export const Sidebar = () => {
  const [collapsed, setCollapsed] = useState(false);
  const pathname = usePathname();

  const menuItems = [
    { name: 'Dashboard', icon: LayoutDashboard, href: '/dashboard' },
    { name: 'Pólizas & Contabilizador', icon: FileText, href: '/contabilidad/contabilizador' },
    { name: 'Catálogo de Cuentas', icon: BookOpen, href: '/cuentas' },
    { name: 'Contabilidad Electrónica', icon: BookOpen, href: '/fiscal/contabilidad-electronica' },
    { name: 'Tesorería & Bancos', icon: Landmark, href: '/bancos' },
    { name: 'Revaluación Cambiaria', icon: Landmark, href: '/tesoreria/revaluacion-cambiaria' },
    { name: 'Cierre Anual', icon: ShieldCheck, href: '/fiscal/anual' },
    { name: 'Auditoría SAT (Discrepancias)', icon: ShieldCheck, href: '/fiscal/auditor-discrepancias' },
    { name: 'Activos Fijos & Costos', icon: Package, href: '/inventarios/kardex' },
    { name: 'Reportes Financieros', icon: BarChart4, href: '/reportes' },
    { name: 'Resguardos (DRP)', icon: ShieldCheck, href: '/configuracion/respaldos' },
    { name: 'Equipo/Despacho', icon: Users, href: '/despacho/colaboracion', badge: 'Admin' }
  ];

  return (
    <div className={`bg-gray-900 text-gray-300 transition-all duration-300 flex flex-col ${collapsed ? 'w-20' : 'w-64'}`}>
      <div className="h-14 flex items-center justify-between px-4 border-b border-gray-800 bg-gray-950">
        {!collapsed && <span className="font-bold text-white uppercase tracking-wider text-sm">ERP Contable</span>}
        <button onClick={() => setCollapsed(!collapsed)} className="p-1 hover:bg-gray-800 rounded">
          {collapsed ? <ChevronRight size={20} /> : <ChevronLeft size={20} />}
        </button>
      </div>

      <div className="flex-1 overflow-y-auto py-4 space-y-1">
        {menuItems.map((item) => {
          const isActive = pathname === item.href;
          return (
            <Link 
              key={item.name} 
              href={item.href}
              className={`flex items-center px-4 py-3 mx-2 rounded-lg transition-colors ${isActive ? 'bg-blue-600 text-white' : 'hover:bg-gray-800 hover:text-white'}`}
              title={collapsed ? item.name : ''}
            >
              <item.icon size={20} className="shrink-0" />
              {!collapsed && (
                <div className="ml-3 flex-1 flex justify-between items-center">
                  <span className="text-sm font-medium">{item.name}</span>
                  {item.badge && (
                    <span className="px-2 py-0.5 bg-blue-800 text-blue-100 text-[10px] rounded uppercase font-bold">
                      {item.badge}
                    </span>
                  )}
                </div>
              )}
            </Link>
          );
        })}
      </div>
    </div>
  );
};
