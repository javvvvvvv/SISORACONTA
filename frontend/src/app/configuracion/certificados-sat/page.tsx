"use client";

import React, { useState } from 'react';
import { UploadCloud, ShieldCheck, Key, AlertTriangle, FileText, CheckCircle2 } from 'lucide-react';
import { useTenant } from '@/components/TenantContext';

function Card({ children }: { children: React.ReactNode }) {
  return <div className="bg-white border rounded-xl shadow-sm overflow-hidden">{children}</div>;
}

function CardHeader({ children }: { children: React.ReactNode }) {
  return <div className="px-6 py-4 border-b bg-slate-50/50">{children}</div>;
}

function CardTitle({ children, className = "" }: { children: React.ReactNode, className?: string }) {
  return <h3 className={`font-semibold text-slate-800 ${className}`}>{children}</h3>;
}

function CardContent({ children, className = "" }: { children: React.ReactNode, className?: string }) {
  return <div className={`p-6 ${className}`}>{children}</div>;
}

function Button({ children, onClick, disabled, className = "" }: { children: React.ReactNode, onClick?: () => void, disabled?: boolean, className?: string }) {
  return (
    <button 
      onClick={onClick} 
      disabled={disabled}
      className={`px-4 py-2 bg-indigo-600 text-white rounded-md font-medium hover:bg-indigo-700 disabled:opacity-50 disabled:cursor-not-allowed transition-colors ${className}`}
    >
      {children}
    </button>
  );
}

export default function CertificadosSatPage() {
  const { tenantRfc } = useTenant();
  
  const [cerFile, setCerFile] = useState<File | null>(null);
  const [keyFile, setKeyFile] = useState<File | null>(null);
  const [password, setPassword] = useState('');
  
  const [loading, setLoading] = useState(false);
  const [status, setStatus] = useState<'idle' | 'success' | 'error'>('idle');
  const [errorMessage, setErrorMessage] = useState('');
  
  const [csdData, setCsdData] = useState<{
    rfc: string;
    numeroSerie: string;
    vigencia: string;
  } | null>(null);

  const handleCargar = async () => {
    if (!cerFile || !keyFile || !password) return;
    
    setLoading(true);
    setStatus('idle');
    setErrorMessage('');
    
    const formData = new FormData();
    formData.append('cerFile', cerFile);
    formData.append('keyFile', keyFile);
    formData.append('password', password);
    
    try {
      const res = await fetch('/api/seguridad/csd/cargar', {
        method: 'POST',
        headers: {
          'X-Tenant-RFC': tenantRfc || '',
          'Authorization': `Bearer ${localStorage.getItem('token')}`
        },
        body: formData
      });
      
      if (!res.ok) {
        const err = await res.json();
        throw new Error(err.Error || 'Error al procesar los archivos');
      }
      
      const data = await res.json();
      setCsdData({
        rfc: data.rfc,
        numeroSerie: data.numeroSerie,
        vigencia: data.vigencia
      });
      setStatus('success');
    } catch (error: any) {
      setErrorMessage(error.message);
      setStatus('error');
    } finally {
      setLoading(false);
    }
  };

  const getDaysRemaining = (vigencia: string) => {
    const diff = new Date(vigencia).getTime() - new Date().getTime();
    return Math.ceil(diff / (1000 * 3600 * 24));
  };

  return (
    <div className="p-6 space-y-6 max-w-5xl mx-auto">
      <div className="flex items-center space-x-3">
        <ShieldCheck className="w-8 h-8 text-indigo-600" />
        <h1 className="text-2xl font-bold text-slate-800">Certificados de Sello Digital (CSD)</h1>
      </div>
      
      <p className="text-slate-600">
        Administre las llaves criptográficas del SAT utilizadas para firmar electrónicamente 
        la Balanza de Comprobación y el Catálogo de Cuentas (Anexo 24).
      </p>

      <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
        {/* Zona de Carga */}
        <Card>
          <CardHeader>
            <CardTitle className="text-lg flex items-center space-x-2">
              <UploadCloud className="w-5 h-5 text-slate-500" />
              <span>Carga Segura de CSD</span>
            </CardTitle>
          </CardHeader>
          <CardContent className="space-y-4">
            
            <div className="border-2 border-dashed border-slate-200 rounded-lg p-6 hover:bg-slate-50 transition-colors text-center relative cursor-pointer">
              <input 
                type="file" 
                accept=".cer" 
                className="absolute inset-0 w-full h-full opacity-0 cursor-pointer"
                onChange={(e) => setCerFile(e.target.files?.[0] || null)}
              />
              <FileText className="w-8 h-8 text-slate-400 mx-auto mb-2" />
              <p className="text-sm font-medium text-slate-700">
                {cerFile ? cerFile.name : "Certificado Público (.cer)"}
              </p>
              {!cerFile && <p className="text-xs text-slate-500 mt-1">Arrastre o haga clic para seleccionar</p>}
            </div>

            <div className="border-2 border-dashed border-slate-200 rounded-lg p-6 hover:bg-slate-50 transition-colors text-center relative cursor-pointer">
              <input 
                type="file" 
                accept=".key" 
                className="absolute inset-0 w-full h-full opacity-0 cursor-pointer"
                onChange={(e) => setKeyFile(e.target.files?.[0] || null)}
              />
              <Key className="w-8 h-8 text-slate-400 mx-auto mb-2" />
              <p className="text-sm font-medium text-slate-700">
                {keyFile ? keyFile.name : "Llave Privada (.key)"}
              </p>
              {!keyFile && <p className="text-xs text-slate-500 mt-1">Arrastre o haga clic para seleccionar</p>}
            </div>

            <div className="space-y-2">
              <label className="text-sm font-medium text-slate-700">Contraseña de la Llave Privada</label>
              <input 
                type="password" 
                value={password}
                onChange={(e) => setPassword(e.target.value)}
                className="w-full px-3 py-2 border rounded-md"
                placeholder="••••••••••••"
              />
            </div>

            {status === 'error' && (
              <div className="bg-red-50 p-3 rounded-md flex items-center space-x-2 text-red-700 text-sm">
                <AlertTriangle className="w-4 h-4" />
                <span>{errorMessage}</span>
              </div>
            )}

            <Button 
              className="w-full" 
              onClick={handleCargar} 
              disabled={!cerFile || !keyFile || !password || loading}
            >
              {loading ? "Validando Criptografía..." : "Validar y Resguardar CSD"}
            </Button>
          </CardContent>
        </Card>

        {/* Estatus del Certificado */}
        <Card>
          <CardHeader>
            <CardTitle className="text-lg">Estatus del Certificado Activo</CardTitle>
          </CardHeader>
          <CardContent>
            {csdData ? (
              <div className="space-y-6">
                <div className="flex items-center space-x-3 text-emerald-600 bg-emerald-50 p-4 rounded-lg border border-emerald-200">
                  <CheckCircle2 className="w-6 h-6" />
                  <div>
                    <p className="font-semibold">Sello Digital Configurado</p>
                    <p className="text-sm opacity-90">Llave privada matemáticamente verificada</p>
                  </div>
                </div>

                <div className="space-y-4">
                  <div>
                    <p className="text-sm text-slate-500">RFC Emisor</p>
                    <p className="font-medium text-slate-900">{csdData.rfc}</p>
                  </div>
                  <div>
                    <p className="text-sm text-slate-500">Número de Serie</p>
                    <p className="font-mono text-sm text-slate-900 break-all">{csdData.numeroSerie}</p>
                  </div>
                  <div>
                    <p className="text-sm text-slate-500">Fecha de Vencimiento</p>
                    <p className="font-medium text-slate-900">{new Date(csdData.vigencia).toLocaleDateString()}</p>
                  </div>
                  
                  {(() => {
                    const days = getDaysRemaining(csdData.vigencia);
                    if (days < 30) {
                      return (
                        <div className="bg-yellow-50 border border-yellow-200 text-yellow-800 p-3 rounded-md flex items-start space-x-2 text-sm">
                          <AlertTriangle className="w-5 h-5 flex-shrink-0 mt-0.5" />
                          <div>
                            <p className="font-medium">El certificado expirará pronto</p>
                            <p className="opacity-90">Faltan {days} días para su vencimiento. Trámite su renovación ante el SAT.</p>
                          </div>
                        </div>
                      );
                    }
                    return (
                      <div className="bg-blue-50 border border-blue-200 text-blue-800 p-3 rounded-md flex items-start space-x-2 text-sm">
                        <CheckCircle2 className="w-5 h-5 flex-shrink-0 mt-0.5" />
                        <div>
                          <p className="font-medium">Certificado Vigente</p>
                          <p className="opacity-90">Faltan {days} días para su vencimiento.</p>
                        </div>
                      </div>
                    );
                  })()}
                </div>
              </div>
            ) : (
              <div className="h-full min-h-[250px] flex flex-col items-center justify-center text-slate-400 space-y-3">
                <ShieldCheck className="w-12 h-12 opacity-50" />
                <p className="text-sm text-center">No hay ningún certificado configurado.<br/>Cargue sus archivos para comenzar.</p>
              </div>
            )}
          </CardContent>
        </Card>
      </div>
    </div>
  );
}
