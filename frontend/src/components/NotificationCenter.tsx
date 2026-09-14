"use client";

import React from 'react';
import { useSignalRNotification, AppNotification } from '@/hooks/useSignalRNotification';

export function NotificationCenter() {
  const { notifications, removeNotification } = useSignalRNotification();

  if (notifications.length === 0) return null;

  return (
    <div className="fixed top-16 right-4 z-50 flex flex-col gap-3 w-96 max-w-full">
      {notifications.map(notif => (
        <NotificationToast 
          key={notif.id} 
          notif={notif} 
          onClose={() => removeNotification(notif.id)} 
        />
      ))}
    </div>
  );
}

function NotificationToast({ notif, onClose }: { notif: AppNotification, onClose: () => void }) {
  const isError = notif.severity === 'error';
  const isWarning = notif.severity === 'warning';
  const isSuccess = notif.severity === 'success';

  const bgClass = isError ? 'bg-red-50 border-red-200' : 
                  isWarning ? 'bg-amber-50 border-amber-200' : 
                  isSuccess ? 'bg-emerald-50 border-emerald-200' : 'bg-white border-gray-200';
                  
  const textClass = isError ? 'text-red-800' : 
                    isWarning ? 'text-amber-800' : 
                    isSuccess ? 'text-emerald-800' : 'text-gray-800';

  const titleClass = isError ? 'text-red-900' : 
                     isWarning ? 'text-amber-900' : 
                     isSuccess ? 'text-emerald-900' : 'text-gray-900';

  const icon = isError ? '🚨' : isWarning ? '⚠️' : isSuccess ? '✅' : 'ℹ️';

  const showActionBtn = notif.type === 'EfoAlertaCritica' || notif.type === 'CfdiCanceladoAlerta';

  return (
    <div className={`p-4 rounded-lg border shadow-lg flex gap-3 ${bgClass} transition-all duration-300 transform translate-x-0`}>
      <div className="text-xl">{icon}</div>
      <div className="flex-1">
        <div className="flex justify-between items-start">
          <h4 className={`font-bold text-sm ${titleClass}`}>
            {notif.type === 'EfoAlertaCritica' ? 'Alerta Crítica SAT (Art. 69-B)' :
             notif.type === 'CfdiCanceladoAlerta' ? 'CFDI Cancelado' : 
             'Notificación del Sistema'}
          </h4>
          <button onClick={onClose} className="text-gray-400 hover:text-gray-600 font-bold">×</button>
        </div>
        
        <p className={`text-xs mt-1 ${textClass}`}>{notif.message}</p>
        
        {notif.details && notif.details.proveedor && (
          <p className={`text-xs mt-1 font-mono font-bold ${textClass}`}>{notif.details.proveedor} ({notif.details.rfc})</p>
        )}
        
        {showActionBtn && notif.details?.polizaId && (
          <div className="mt-3">
            <button 
              className={`text-xs px-3 py-1.5 rounded font-bold ${isError ? 'bg-red-600 text-white hover:bg-red-700' : 'bg-amber-600 text-white hover:bg-amber-700'}`}
              onClick={() => {
                alert(`Navegando a la póliza afectada: ${notif.details.polizaId}`);
                onClose();
              }}
            >
              Ver Póliza Afectada
            </button>
          </div>
        )}
      </div>
    </div>
  );
}
