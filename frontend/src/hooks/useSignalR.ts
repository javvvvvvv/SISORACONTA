'use client';

import { useEffect, useRef, useState, useCallback } from 'react';
import * as signalR from '@microsoft/signalr';

export interface Notificacion {
  id: string;
  titulo: string;
  mensaje: string;
  linkUrl?: string;
  fechaCreacion: string;
  leida: boolean;
}

export interface MensajeChat {
  id: string;
  autorId: string;
  receptorId: string;
  contenido: string;
  fechaEnvio: string;
}

let hubConnection: signalR.HubConnection | null = null;

export function useSignalR() {
  const [connected, setConnected] = useState(false);
  const listenersRef = useRef<Map<string, ((...args: unknown[]) => void)[]>>(new Map());

  useEffect(() => {
    if (!hubConnection) {
      hubConnection = new signalR.HubConnectionBuilder()
        .withUrl('http://localhost:5123/hubs/contable', {
          skipNegotiation: true,
          transport: signalR.HttpTransportType.WebSockets,
        })
        .withAutomaticReconnect([0, 2000, 5000, 10000])
        .configureLogging(signalR.LogLevel.Warning)
        .build();

      hubConnection.start()
        .then(() => setConnected(true))
        .catch(() => setConnected(false));

      hubConnection.onreconnected(() => setConnected(true));
      hubConnection.onclose(() => setConnected(false));
    } else if (hubConnection.state === signalR.HubConnectionState.Connected) {
      setConnected(true);
    }
  }, []);

  const on = useCallback((event: string, handler: (...args: unknown[]) => void) => {
    if (!hubConnection) return;
    hubConnection.on(event, handler);
    const list = listenersRef.current.get(event) ?? [];
    list.push(handler);
    listenersRef.current.set(event, list);
    return () => {
      hubConnection?.off(event, handler);
    };
  }, []);

  const invoke = useCallback(async (method: string, ...args: unknown[]) => {
    if (!hubConnection || hubConnection.state !== signalR.HubConnectionState.Connected) return;
    await hubConnection.invoke(method, ...args);
  }, []);

  return { connected, on, invoke };
}
