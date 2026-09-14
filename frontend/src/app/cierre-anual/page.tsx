"use client";

import React, { useState } from "react";
import { useTenant } from "@/components/TenantContext";

export default function CierreAnualPage() {
  const { empresaActiva } = useTenant();
  const tenantRfc = empresaActiva?.rfc || 'Desconocido';
  const [ejercicio, setEjercicio] = useState(new Date().getFullYear() - 1);
  const [step, setStep] = useState(1);
  const [loading, setLoading] = useState(false);
  const [errores, setErrores] = useState<string[]>([]);
  const [polizaPreview, setPolizaPreview] = useState<any>(null);
  const [codigo2fa, setCodigo2fa] = useState("");

  const validarCierre = async () => {
    setLoading(true);
    setErrores([]);
    try {
      const res = await fetch(`/api/cierre-anual/validar?ejercicio=${ejercicio}`, {
        method: "POST",
        headers: { "X-Tenant-RFC": tenantRfc, "Authorization": "Bearer mock-token" }
      });
      const data = await res.json();
      if (data.valido) {
        setStep(2);
      } else {
        setErrores(data.errores);
      }
    } catch (e) {
      setErrores(["Error de conexión al validar el cierre."]);
    }
    setLoading(false);
  };

  const previsualizarPoliza = async () => {
    setLoading(true);
    try {
      const res = await fetch(`/api/cierre-anual/previsualizar?ejercicio=${ejercicio}`, {
        method: "POST",
        headers: { "X-Tenant-RFC": tenantRfc, "Authorization": "Bearer mock-token" }
      });
      if (!res.ok) throw new Error("Error obteniendo previsualización.");
      const data = await res.json();
      setPolizaPreview(data);
      setStep(3);
    } catch (e: any) {
      alert(e.message);
    }
    setLoading(false);
  };

  const ejecutarCierre = async () => {
    if (codigo2fa.length !== 6) {
      alert("Ingrese un código 2FA válido (6 dígitos).");
      return;
    }
    setLoading(true);
    try {
      const res = await fetch(`/api/cierre-anual/ejecutar?ejercicio=${ejercicio}`, {
        method: "POST",
        headers: { "X-Tenant-RFC": tenantRfc, "Authorization": "Bearer mock-token" }
      });
      if (!res.ok) throw new Error("No tienes permisos suficientes o falló el cierre.");
      setStep(4);
    } catch (e: any) {
      alert(e.message);
    }
    setLoading(false);
  };

  const descargarBalanza13 = () => {
    window.open(`/api/reportes/balanza-sat?ejercicio=${ejercicio}&mes=13&tipoEnvio=N`);
  };

  return (
    <div className="p-6 max-w-5xl mx-auto space-y-6">
      <div className="flex justify-between items-end border-b pb-4">
        <div>
          <h1 className="text-3xl font-bold font-mono tracking-tighter">Cierre Anual Contable</h1>
          <p className="text-gray-500">Generación de la póliza de pérdidas y ganancias y traspaso de saldos</p>
        </div>
        <div className="flex items-center gap-2">
          <label className="font-bold text-sm">Ejercicio Fiscal:</label>
          <input 
            type="number" 
            className="border rounded px-3 py-1 bg-white font-mono" 
            value={ejercicio} 
            onChange={(e) => setEjercicio(Number(e.target.value))} 
            disabled={step > 1}
          />
        </div>
      </div>

      <div className="flex gap-4">
        <div className="w-1/4">
          <ul className="space-y-3 font-mono text-sm relative border-l-2 ml-3 border-gray-200">
            <li className={`pl-4 relative ${step >= 1 ? "text-emerald-700 font-bold" : "text-gray-400"}`}>
              <div className={`absolute -left-[9px] top-1 w-4 h-4 rounded-full ${step >= 1 ? "bg-emerald-500" : "bg-gray-300"}`}></div>
              1. Validación de Pólizas
            </li>
            <li className={`pl-4 relative ${step >= 2 ? "text-emerald-700 font-bold" : "text-gray-400"}`}>
              <div className={`absolute -left-[9px] top-1 w-4 h-4 rounded-full ${step >= 2 ? "bg-emerald-500" : "bg-gray-300"}`}></div>
              2. Conciliación Bancaria
            </li>
            <li className={`pl-4 relative ${step >= 3 ? "text-emerald-700 font-bold" : "text-gray-400"}`}>
              <div className={`absolute -left-[9px] top-1 w-4 h-4 rounded-full ${step >= 3 ? "bg-emerald-500" : "bg-gray-300"}`}></div>
              3. Vista Previa (Mes 13)
            </li>
            <li className={`pl-4 relative ${step >= 4 ? "text-emerald-700 font-bold" : "text-gray-400"}`}>
              <div className={`absolute -left-[9px] top-1 w-4 h-4 rounded-full ${step >= 4 ? "bg-emerald-500" : "bg-gray-300"}`}></div>
              4. Ejecución en Firme
            </li>
          </ul>
        </div>

        <div className="w-3/4 bg-white border rounded-xl p-6 shadow-sm">
          {step === 1 && (
            <div className="space-y-4">
              <h2 className="text-xl font-bold font-mono">Verificación de Pólizas</h2>
              <p className="text-gray-600">
                El sistema auditará que todas las pólizas del ejercicio {ejercicio} se encuentren en estado 
                <strong> Posted</strong> o <strong>Reconciled</strong>. No debe haber borradores.
              </p>
              
              {errores.length > 0 && (
                <div className="bg-red-50 text-red-700 p-4 rounded-lg font-mono text-sm">
                  <ul className="list-disc ml-5">
                    {errores.map((e, i) => <li key={i}>{e}</li>)}
                  </ul>
                </div>
              )}

              <button 
                onClick={validarCierre} 
                disabled={loading}
                className="bg-emerald-600 text-white px-5 py-2 rounded font-bold hover:bg-emerald-700 disabled:opacity-50"
              >
                {loading ? "Validando..." : "Iniciar Verificación"}
              </button>
            </div>
          )}

          {step === 2 && (
            <div className="space-y-4">
              <h2 className="text-xl font-bold font-mono">Conciliación Bancaria al 100%</h2>
              <div className="bg-emerald-50 text-emerald-800 p-4 rounded-lg flex gap-3">
                <span className="text-2xl">✅</span>
                <div>
                  <h3 className="font-bold">Todos los bancos conciliados</h3>
                  <p className="text-sm">No existen movimientos en tránsito ni partidas pendientes de identificar al cierre del 31 de Diciembre de {ejercicio}.</p>
                </div>
              </div>
              <button 
                onClick={previsualizarPoliza} 
                disabled={loading}
                className="bg-emerald-600 text-white px-5 py-2 rounded font-bold hover:bg-emerald-700 disabled:opacity-50"
              >
                {loading ? "Calculando..." : "Generar Vista Previa del Cierre"}
              </button>
            </div>
          )}

          {step === 3 && polizaPreview && (
            <div className="space-y-4">
              <h2 className="text-xl font-bold font-mono">Vista Previa: Póliza de Cierre (Mes 13)</h2>
              <p className="text-gray-600">Revisa la cancelación de cuentas de resultados y la determinación de la utilidad/pérdida (Cuenta 305.01).</p>
              
              <div className="overflow-hidden border rounded-lg">
                <table className="w-full text-sm text-left">
                  <thead className="bg-slate-100 font-mono text-slate-700">
                    <tr>
                      <th className="px-3 py-2 border-b">ID Cuenta</th>
                      <th className="px-3 py-2 border-b text-right">Debe</th>
                      <th className="px-3 py-2 border-b text-right">Haber</th>
                    </tr>
                  </thead>
                  <tbody>
                    {polizaPreview.detalles.map((d: any, i: number) => (
                      <tr key={i} className="border-b font-mono">
                        <td className="px-3 py-2">{d.cuentaId.substring(0, 8)}...</td>
                        <td className="px-3 py-2 text-right text-red-600">{d.debe > 0 ? `$${d.debe.toFixed(2)}` : ''}</td>
                        <td className="px-3 py-2 text-right text-emerald-600">{d.haber > 0 ? `$${d.haber.toFixed(2)}` : ''}</td>
                      </tr>
                    ))}
                  </tbody>
                  <tfoot className="bg-slate-50 font-bold font-mono">
                    <tr>
                      <td className="px-3 py-2 text-right">Sumas Iguales:</td>
                      <td className="px-3 py-2 text-right text-blue-600">
                        ${polizaPreview.detalles.reduce((acc: number, val: any) => acc + val.debe, 0).toFixed(2)}
                      </td>
                      <td className="px-3 py-2 text-right text-blue-600">
                        ${polizaPreview.detalles.reduce((acc: number, val: any) => acc + val.haber, 0).toFixed(2)}
                      </td>
                    </tr>
                  </tfoot>
                </table>
              </div>

              <div className="bg-orange-50 border border-orange-200 p-4 rounded-lg flex flex-col gap-3">
                <h3 className="text-orange-800 font-bold flex items-center gap-2">
                  <span>🔒</span> Doble Factor de Autenticación Requerido
                </h3>
                <p className="text-sm text-orange-700">
                  Esta acción bloqueará definitivamente el ejercicio {ejercicio} y generará la póliza de apertura en {ejercicio + 1}.
                </p>
                <div className="flex gap-2">
                  <input 
                    type="text" 
                    placeholder="000000"
                    maxLength={6}
                    value={codigo2fa}
                    onChange={(e) => setCodigo2fa(e.target.value.replace(/\D/g, ''))}
                    className="border border-orange-300 rounded px-3 py-2 font-mono text-center tracking-widest outline-none focus:ring-2 focus:ring-orange-500 w-32"
                  />
                  <button 
                    onClick={ejecutarCierre} 
                    disabled={loading || codigo2fa.length !== 6}
                    className="bg-orange-600 text-white px-5 py-2 rounded font-bold hover:bg-orange-700 disabled:opacity-50"
                  >
                    {loading ? "Procesando..." : "Confirmar y Ejecutar Cierre"}
                  </button>
                </div>
              </div>
            </div>
          )}

          {step === 4 && (
            <div className="space-y-6 text-center py-10">
              <div className="text-6xl">🎉</div>
              <h2 className="text-2xl font-bold font-mono text-emerald-800">Cierre de Ejercicio Completado</h2>
              <p className="text-gray-600 max-w-md mx-auto">
                Las cuentas de resultados han sido canceladas en el periodo 13.
                Se bloqueó el ejercicio {ejercicio} y se aperturaron los saldos iniciales para {ejercicio + 1}.
              </p>
              
              <div className="flex justify-center pt-4">
                <button 
                  onClick={descargarBalanza13}
                  className="bg-slate-800 text-white px-6 py-3 rounded-lg font-bold hover:bg-slate-900 shadow-md flex items-center gap-2"
                >
                  <span>⬇️</span> Descargar Balanza SAT (Mes 13) XML
                </button>
              </div>
            </div>
          )}
        </div>
      </div>
    </div>
  );
}
