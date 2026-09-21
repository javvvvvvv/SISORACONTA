'use client';

import { useState, useEffect, useRef, useCallback } from 'react';
import { X, Minus, Send, Loader2 } from 'lucide-react';
import { useSignalR, type MensajeChat } from '@/hooks/useSignalR';

interface ChatWindowProps {
  contactId: string;
  contactName: string;
  currentUserId: string;
  onClose: () => void;
}

export function ChatWindow({ contactId, contactName, currentUserId, onClose }: ChatWindowProps) {
  const [minimized, setMinimized] = useState(false);
  const [messages, setMessages] = useState<MensajeChat[]>([]);
  const [input, setInput] = useState('');
  const [sending, setSending] = useState(false);
  const bottomRef = useRef<HTMLDivElement>(null);
  const { on, invoke } = useSignalR();

  // Load history
  useEffect(() => {
    fetch(`http://localhost:5123/api/chat/${contactId}`)
      .then(r => r.ok ? r.json() : [])
      .then((data: MensajeChat[]) => setMessages(data))
      .catch(() => {});
  }, [contactId]);

  // Real-time subscription
  useEffect(() => {
    const unsub = on('RecibirMensajeChat', (data: unknown) => {
      const msg = data as MensajeChat;
      // only show messages relevant to this conversation
      if (
        (msg.autorId === contactId && msg.receptorId === currentUserId) ||
        (msg.autorId === currentUserId && msg.receptorId === contactId)
      ) {
        setMessages(prev => {
          // dedupe by id
          if (prev.find(m => m.id === msg.id)) return prev;
          return [...prev, msg];
        });
      }
    });
    return unsub;
  }, [on, contactId, currentUserId]);

  // Auto scroll to bottom
  useEffect(() => {
    if (!minimized) {
      bottomRef.current?.scrollIntoView({ behavior: 'smooth' });
    }
  }, [messages, minimized]);

  const send = useCallback(async () => {
    if (!input.trim() || sending) return;
    const text = input.trim();
    setInput('');
    setSending(true);
    try {
      await invoke('EnviarMensajeChat', contactId, text);
    } catch {
      setInput(text); // restore on error
    } finally {
      setSending(false);
    }
  }, [input, sending, invoke, contactId]);

  const handleKeyDown = (e: React.KeyboardEvent) => {
    if (e.key === 'Enter' && !e.shiftKey) {
      e.preventDefault();
      send();
    }
  };

  return (
    <div className="flex flex-col shadow-2xl rounded-t-lg overflow-hidden border border-gray-200" style={{ width: 300, maxHeight: minimized ? 'auto' : 350 }}>
      {/* Header */}
      <div
        className="flex items-center justify-between bg-blue-700 text-white px-3 py-2 cursor-pointer select-none"
        onClick={() => setMinimized(!minimized)}
      >
        <div className="flex items-center gap-2 min-w-0">
          <div className="w-7 h-7 bg-white/20 rounded-full flex items-center justify-center text-xs font-bold flex-shrink-0">
            {contactName.charAt(0).toUpperCase()}
          </div>
          <span className="text-sm font-semibold truncate">{contactName}</span>
        </div>
        <div className="flex items-center gap-1 flex-shrink-0 ml-2">
          <button
            onClick={(e) => { e.stopPropagation(); setMinimized(!minimized); }}
            className="hover:bg-white/20 p-1 rounded transition"
            title="Minimizar"
          >
            <Minus size={14} />
          </button>
          <button
            onClick={(e) => { e.stopPropagation(); onClose(); }}
            className="hover:bg-white/20 p-1 rounded transition"
            title="Cerrar"
          >
            <X size={14} />
          </button>
        </div>
      </div>

      {!minimized && (
        <>
          {/* Messages */}
          <div className="flex-1 overflow-y-auto bg-gray-50 p-3 space-y-2" style={{ height: 256 }}>
            {messages.length === 0 && (
              <p className="text-center text-xs text-gray-400 mt-8">
                Inicia la conversación con {contactName}
              </p>
            )}
            {messages.map((m) => {
              const isMe = m.autorId === currentUserId;
              return (
                <div key={m.id} className={`flex ${isMe ? 'justify-end' : 'justify-start'}`}>
                  <div
                    className={`max-w-[75%] px-3 py-1.5 rounded-2xl text-sm break-words ${
                      isMe
                        ? 'bg-blue-600 text-white rounded-br-sm'
                        : 'bg-white text-gray-800 border border-gray-200 rounded-bl-sm'
                    }`}
                  >
                    {m.contenido}
                    <div className={`text-[10px] mt-0.5 ${isMe ? 'text-blue-200' : 'text-gray-400'}`}>
                      {new Date(m.fechaEnvio).toLocaleTimeString('es-MX', { hour: '2-digit', minute: '2-digit' })}
                    </div>
                  </div>
                </div>
              );
            })}
            <div ref={bottomRef} />
          </div>

          {/* Input */}
          <div className="flex items-center gap-1 bg-white border-t border-gray-200 px-2 py-1.5">
            <input
              type="text"
              value={input}
              onChange={(e) => setInput(e.target.value)}
              onKeyDown={handleKeyDown}
              placeholder="Escribe un mensaje..."
              className="flex-1 text-sm bg-gray-100 rounded-full px-3 py-1.5 focus:outline-none focus:ring-2 focus:ring-blue-400 border-none"
            />
            <button
              onClick={send}
              disabled={!input.trim() || sending}
              className="p-1.5 text-blue-600 hover:bg-blue-50 rounded-full transition disabled:opacity-40 flex-shrink-0"
            >
              {sending ? <Loader2 size={16} className="animate-spin" /> : <Send size={16} />}
            </button>
          </div>
        </>
      )}
    </div>
  );
}
