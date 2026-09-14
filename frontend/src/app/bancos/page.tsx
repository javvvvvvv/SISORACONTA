"use client";
import React from 'react';
import { Landmark } from 'lucide-react';

export default function BancosPage() {
  return (
    <div className="flex flex-col items-center justify-center h-full text-center p-8 bg-white rounded-xl shadow-sm border">
      <Landmark size={48} className="text-gray-300 mb-4" />
      <h1 className="text-2xl font-bold text-gray-800">Tesorería y Bancos</h1>
      <p className="text-gray-500 mt-2 max-w-md">Módulo de conciliación bancaria y administración de tesorería.</p>
    </div>
  );
}
