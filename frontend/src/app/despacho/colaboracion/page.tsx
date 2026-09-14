"use client";

import React, { useState } from 'react';
import { MessageSquare, CheckSquare, Hash, User, Send, Calendar } from 'lucide-react';

export default function CentroColaboracion() {
  const [tab, setTab] = useState<'chat' | 'tareas'>('chat');
  const [chatInput, setChatInput] = useState('');
  
  const [mensajes, setMensajes] = useState([
    { id: 1, autor: 'Gerente Auditoría', hora: '10:30 AM', texto: '¿Ya revisaron las provisiones del mes 9 de la filial B?' },
    { id: 2, autor: 'Auxiliar Contable', hora: '10:32 AM', texto: 'Estoy cerrando la cuenta puente ahorita. Queda en 15 mins.' }
  ]);

  const handleSend = (e: React.FormEvent) => {
    e.preventDefault();
    if (!chatInput.trim()) return;
    setMensajes([...mensajes, { id: Date.now(), autor: 'Yo', hora: new Date().toLocaleTimeString([], {hour: '2-digit', minute:'2-digit'}), texto: chatInput }]);
    setChatInput('');
  };

  return (
    <div className="h-full flex flex-col bg-white rounded-lg shadow border overflow-hidden">
      
      {/* Header Tabs */}
      <div className="flex border-b bg-gray-50">
        <button 
          onClick={() => setTab('chat')}
          className={`flex items-center gap-2 px-6 py-4 font-bold ${tab === 'chat' ? 'text-blue-600 border-b-2 border-blue-600 bg-white' : 'text-gray-500 hover:text-gray-700'}`}
        >
          <MessageSquare size={18} />
          Chat Interno (SignalR)
        </button>
        <button 
          onClick={() => setTab('tareas')}
          className={`flex items-center gap-2 px-6 py-4 font-bold ${tab === 'tareas' ? 'text-blue-600 border-b-2 border-blue-600 bg-white' : 'text-gray-500 hover:text-gray-700'}`}
        >
          <CheckSquare size={18} />
          Kanban de Cierre
        </button>
      </div>

      <div className="flex-1 flex overflow-hidden">
        {tab === 'chat' && (
          <>
            {/* Sidebar Canales */}
            <div className="w-64 border-r bg-gray-50 p-4 flex flex-col">
              <h3 className="font-bold text-gray-700 mb-3 text-xs uppercase">Canales</h3>
              <ul className="space-y-1 flex-1">
                <li className="flex items-center gap-2 bg-blue-100 text-blue-700 px-3 py-2 rounded font-semibold cursor-pointer">
                  <Hash size={16} /> # general
                </li>
                <li className="flex items-center gap-2 text-gray-600 hover:bg-gray-200 px-3 py-2 rounded font-semibold cursor-pointer">
                  <Hash size={16} /> # cierre-fiscal
                </li>
              </ul>
            </div>

            {/* Area de Chat */}
            <div className="flex-1 flex flex-col">
              <div className="flex-1 overflow-y-auto p-6 space-y-4">
                {mensajes.map((m) => (
                  <div key={m.id} className="flex gap-3">
                    <div className="w-10 h-10 rounded bg-blue-900 text-white flex items-center justify-center font-bold shrink-0">
                      {m.autor.charAt(0)}
                    </div>
                    <div>
                      <div className="flex items-baseline gap-2">
                        <span className="font-bold text-gray-800">{m.autor}</span>
                        <span className="text-xs text-gray-500">{m.hora}</span>
                      </div>
                      <p className="text-gray-700 mt-1">{m.texto}</p>
                    </div>
                  </div>
                ))}
              </div>
              <div className="p-4 border-t bg-gray-50">
                <form onSubmit={handleSend} className="relative">
                  <input 
                    type="text" 
                    placeholder="Escribe un mensaje al equipo..." 
                    value={chatInput}
                    onChange={e => setChatInput(e.target.value)}
                    className="w-full border rounded-lg pl-4 pr-12 py-3 focus:ring-2 focus:ring-blue-500 shadow-sm"
                  />
                  <button type="submit" className="absolute right-2 top-2 p-2 bg-blue-600 text-white rounded hover:bg-blue-700">
                    <Send size={16} />
                  </button>
                </form>
              </div>
            </div>
          </>
        )}

        {tab === 'tareas' && (
          <div className="flex-1 p-6 bg-gray-100 overflow-x-auto">
            <div className="flex gap-6 h-full items-start">
              
              <div className="w-80 bg-white rounded-lg shadow-sm border p-4 shrink-0">
                <h3 className="font-bold text-gray-700 border-b pb-2 mb-3">Pendiente (2)</h3>
                <div className="space-y-3">
                  <div className="p-3 border rounded shadow-sm hover:shadow-md cursor-grab active:cursor-grabbing">
                    <span className="text-xs bg-purple-100 text-purple-800 px-2 py-0.5 rounded font-bold mb-2 inline-block">Cierre Fiscal</span>
                    <p className="font-bold text-gray-800 text-sm">Validar balanza de comprobación</p>
                    <div className="mt-3 flex items-center justify-between text-xs text-gray-500">
                      <span className="flex items-center gap-1"><Calendar size={12}/> 17 Oct</span>
                      <User size={14}/>
                    </div>
                  </div>
                  <div className="p-3 border rounded shadow-sm hover:shadow-md cursor-grab">
                    <span className="text-xs bg-blue-100 text-blue-800 px-2 py-0.5 rounded font-bold mb-2 inline-block">Nómina</span>
                    <p className="font-bold text-gray-800 text-sm">Conciliar retenciones IMSS</p>
                  </div>
                </div>
              </div>

              <div className="w-80 bg-white rounded-lg shadow-sm border p-4 shrink-0">
                <h3 className="font-bold text-gray-700 border-b pb-2 mb-3 flex justify-between">
                  En Proceso <span className="bg-blue-100 text-blue-800 px-2 rounded-full text-xs">1</span>
                </h3>
                <div className="p-3 border border-blue-200 bg-blue-50 rounded shadow-sm cursor-grab">
                  <span className="text-xs bg-yellow-100 text-yellow-800 px-2 py-0.5 rounded font-bold mb-2 inline-block">Inventarios</span>
                  <p className="font-bold text-gray-800 text-sm">Generar póliza de costo NIF C-4</p>
                </div>
              </div>

            </div>
          </div>
        )}
      </div>
    </div>
  );
}
