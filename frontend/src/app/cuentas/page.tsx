"use client";
import React from 'react';
import { BookOpen } from 'lucide-react';

export default function CuentasPage() {
  return (
    <div className="flex flex-col items-center justify-center h-full text-center p-8 bg-white rounded-xl shadow-sm border">
      <BookOpen size={48} className="text-gray-300 mb-4" />
      <h1 className="text-2xl font-bold text-gray-800">Catálogo de Cuentas</h1>
      <p className="text-gray-500 mt-2 max-w-md">Consulta y administra la taxonomía contable jerárquica compatible con los códigos agrupadores del SAT.</p>
    </div>
  );
}
