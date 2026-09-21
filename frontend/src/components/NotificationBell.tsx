'use client';

import { useState, useEffect, useRef } from 'react';
import { Bell, X, CheckCheck, Loader2 } from 'lucide-react';
import { useSignalR, type Notificacion } from '@/hooks/useSignalR';

export function NotificationBell() {
  const [open, setOpen] = useState(false);
  const [notifs, setNotifs] = useState<Notificacion[]>([]);
  const [loading, setLoading] = useState(false);
  const dropRef = useRef<HTMLDivElement>(null);
  const { on } = useSignalR();

  const unread = notifs.filter(n => !n.leida).length;

  // Load last 10 notifications on mount
  useEffect(() => {
    setLoading(true);
    fetch('http://localhost:5123/api/notificaciones')
      .then(r => r.ok ? r.json() : [])
      .then((data: Notificacion[]) => setNotifs(data))
      .catch(() => {})
      .finally(() => setLoading(false));
  }, []);

  // Real-time subscription
  useEffect(() => {
    const unsub = on('RecibirNotificacion', (data: unknown) => {
      const n = data as Notificacion;
      setNotifs(prev => [n, ...prev].slice(0, 10));
    });
    return unsub;
  }, [on]);

  // Close on outside click
  useEffect(() => {
    const handler = (e: MouseEvent) => {
      if (dropRef.current && !dropRef.current.contains(e.target as Node)) {
        setOpen(false);
      }
    };
    document.addEventListener('mousedown', handler);
    return () => document.removeEventListener('mousedown', handler);
  }, []);

  const marcarLeida = async (id: string) => {
    await fetch(`http://localhost:5123/api/notificaciones/${id}/leer`, { method: 'POST' });
    setNotifs(prev => prev.map(n => n.id === id ? { ...n, leida: true } : n));
  };

  const marcarTodasLeidas = async () => {
    const noLeidas = notifs.filter(n => !n.leida);
    await Promise.all(noLeidas.map(n => fetch(`http://localhost:5123/api/notificaciones/${n.id}/leer`, { method: 'POST' })));
    setNotifs(prev => prev.map(n => ({ ...n, leida: true })));
  };

  return (
    <div className="relative" ref={dropRef}>
      <button
        onClick={() => setOpen(!open)}
        className="relative p-2 text-gray-500 hover:bg-gray-100 rounded-full transition-colors"
        title="Notificaciones"
      >
        <Bell size={20} />
        {unread > 0 && (
          <span className="absolute -top-0.5 -right-0.5 min-w-[18px] h-[18px] px-1 bg-red-500 text-white text-[10px] font-bold rounded-full flex items-center justify-center leading-none border-2 border-white animate-in zoom-in-50">
            {unread > 9 ? '9+' : unread}
          </span>
        )}
      </button>

      {open && (
        <div className="absolute right-0 top-full mt-2 w-80 bg-white rounded-xl shadow-2xl border border-gray-100 z-50 overflow-hidden">
          {/* Header */}
          <div className="flex items-center justify-between px-4 py-3 border-b bg-gray-50">
            <span className="font-semibold text-gray-800 text-sm">Notificaciones</span>
            <div className="flex items-center gap-2">
              {unread > 0 && (
                <button
                  onClick={marcarTodasLeidas}
                  className="text-xs text-blue-600 hover:underline flex items-center gap-1"
                >
                  <CheckCheck size={12} /> Marcar todas
                </button>
              )}
              <button onClick={() => setOpen(false)} className="text-gray-400 hover:text-gray-600">
                <X size={16} />
              </button>
            </div>
          </div>

          {/* Body */}
          <div className="max-h-96 overflow-y-auto divide-y divide-gray-50">
            {loading && (
              <div className="flex justify-center items-center py-8 text-gray-400 gap-2">
                <Loader2 size={16} className="animate-spin" /> Cargando...
              </div>
            )}
            {!loading && notifs.length === 0 && (
              <div className="text-center py-8 text-gray-400 text-sm">
                <Bell size={28} className="mx-auto mb-2 opacity-30" />
                Sin notificaciones
              </div>
            )}
            {notifs.map(n => (
              <button
                key={n.id}
                onClick={() => marcarLeida(n.id)}
                className={`w-full text-left px-4 py-3 hover:bg-blue-50 transition-colors group ${!n.leida ? 'bg-blue-50/50' : ''}`}
              >
                <div className="flex items-start gap-2">
                  <div className={`w-2 h-2 mt-1.5 rounded-full flex-shrink-0 ${!n.leida ? 'bg-blue-500' : 'bg-gray-200'}`} />
                  <div className="flex-1 min-w-0">
                    <p className={`text-sm truncate ${!n.leida ? 'font-semibold text-gray-800' : 'text-gray-600'}`}>
                      {n.titulo}
                    </p>
                    <p className="text-xs text-gray-500 mt-0.5 line-clamp-2">{n.mensaje}</p>
                    <p className="text-xs text-gray-400 mt-1">
                      {new Date(n.fechaCreacion).toLocaleString('es-MX', { hour: '2-digit', minute: '2-digit', day: 'numeric', month: 'short' })}
                    </p>
                  </div>
                </div>
              </button>
            ))}
          </div>
        </div>
      )}
    </div>
  );
}
