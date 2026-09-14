import { useEffect, useState, useRef } from 'react';
import * as signalR from '@microsoft/signalr';

export type Severity = 'success' | 'warning' | 'error' | 'info';

export interface AppNotification {
  id: string;
  type: string;
  message: string;
  severity: Severity;
  details?: any;
  timestamp: Date;
}

export function useSignalRNotification() {
  const [notifications, setNotifications] = useState<AppNotification[]>([]);
  const connectionRef = useRef<signalR.HubConnection | null>(null);

  useEffect(() => {
    // Only connect if not already connected
    if (connectionRef.current) return;

    const newConnection = new signalR.HubConnectionBuilder()
      .withUrl('/hubs/contable')
      .withAutomaticReconnect()
      .build();

    connectionRef.current = newConnection;

    newConnection.on('EfoAlertaCritica', (data: any) => {
      addNotification({
        type: 'EfoAlertaCritica',
        message: data.mensaje || '¡Alerta! Un proveedor está en la lista negra (Art 69-B).',
        severity: 'error',
        details: data
      });
    });

    newConnection.on('CfdiCanceladoAlerta', (data: any) => {
      addNotification({
        type: 'CfdiCanceladoAlerta',
        message: data.mensaje || 'Un CFDI ha sido cancelado por el emisor.',
        severity: 'warning',
        details: data
      });
    });

    newConnection.on('ConciliacionCompletada', (data: any) => {
      addNotification({
        type: 'ConciliacionCompletada',
        message: data.mensaje || 'Conciliación bancaria completada con éxito.',
        severity: 'success',
        details: data
      });
    });

    newConnection.start()
      .then(() => console.log('SignalR Connected.'))
      .catch((e) => console.log('SignalR Connection Error: ', e));

    return () => {
      newConnection.stop();
      connectionRef.current = null;
    };
  }, []);

  const addNotification = (notif: Omit<AppNotification, 'id' | 'timestamp'>) => {
    setNotifications(prev => [
      {
        ...notif,
        id: Math.random().toString(36).substring(2, 9),
        timestamp: new Date()
      },
      ...prev
    ]);
  };

  const removeNotification = (id: string) => {
    setNotifications(prev => prev.filter(n => n.id !== id));
  };

  return {
    notifications,
    removeNotification
  };
}
