'use client';

import { useState } from 'react';
import { MessageSquare, ChevronRight, ChevronLeft, Circle } from 'lucide-react';
import { ChatWindow } from './ChatWindow';
import { useSignalR } from '@/hooks/useSignalR';

interface Contact {
  id: string;
  name: string;
  online?: boolean;
}

// Demo contacts — in prod these would come from an API/HR module
const CONTACTS: Contact[] = [
  { id: 'ana.garcia', name: 'Ana García', online: true },
  { id: 'luis.reyes', name: 'Luis Reyes', online: true },
  { id: 'maria.lopez', name: 'María López', online: false },
  { id: 'carlos.mendez', name: 'Carlos Méndez', online: false },
  { id: 'sofia.ruiz', name: 'Sofía Ruiz', online: true },
];

const CURRENT_USER_ID = 'TestUser';

interface OpenChat {
  contactId: string;
  contactName: string;
}

export function ChatSidebar() {
  const [sidebarOpen, setSidebarOpen] = useState(true);
  const [openChats, setOpenChats] = useState<OpenChat[]>([]);
  const { connected } = useSignalR();

  const openChat = (contact: Contact) => {
    setOpenChats(prev => {
      if (prev.find(c => c.contactId === contact.id)) return prev; // already open
      return [...prev, { contactId: contact.id, contactName: contact.name }];
    });
  };

  const closeChat = (contactId: string) => {
    setOpenChats(prev => prev.filter(c => c.contactId !== contactId));
  };

  return (
    <>
      {/* Floating chat windows anchored to bottom-right, stacked horizontally */}
      <div className="fixed bottom-0 right-0 flex flex-row-reverse items-end gap-2 pr-2 z-40"
           style={{ paddingRight: sidebarOpen ? '220px' : '52px' }}>
        {openChats.map((chat) => (
          <ChatWindow
            key={chat.contactId}
            contactId={chat.contactId}
            contactName={chat.contactName}
            currentUserId={CURRENT_USER_ID}
            onClose={() => closeChat(chat.contactId)}
          />
        ))}
      </div>

      {/* Sidebar */}
      <div
        className="fixed right-0 top-14 bottom-0 flex transition-all duration-300 z-30"
        style={{ width: sidebarOpen ? 210 : 44 }}
      >
        {/* Toggle button */}
        <button
          onClick={() => setSidebarOpen(!sidebarOpen)}
          className="absolute -left-3 top-6 z-10 w-6 h-6 bg-blue-700 text-white rounded-full flex items-center justify-center shadow-md hover:bg-blue-800 transition"
        >
          {sidebarOpen ? <ChevronRight size={12} /> : <ChevronLeft size={12} />}
        </button>

        <div className="flex-1 bg-white border-l border-gray-100 shadow-lg flex flex-col overflow-hidden">
          {/* Header */}
          <div className="flex items-center gap-2 px-3 py-3 border-b bg-gray-50">
            <MessageSquare size={16} className="text-blue-700 flex-shrink-0" />
            {sidebarOpen && (
              <div className="flex items-center gap-1 min-w-0">
                <span className="text-sm font-semibold text-gray-700 truncate">Chat Equipo</span>
                <div className={`w-1.5 h-1.5 rounded-full flex-shrink-0 ${connected ? 'bg-green-500' : 'bg-gray-400'}`} title={connected ? 'Conectado' : 'Desconectado'} />
              </div>
            )}
          </div>

          {/* Contact list */}
          <div className="flex-1 overflow-y-auto py-1">
            {CONTACTS.map(contact => (
              <button
                key={contact.id}
                onClick={() => openChat(contact)}
                className="w-full flex items-center gap-2 px-3 py-2 hover:bg-blue-50 transition-colors group"
                title={contact.name}
              >
                {/* Avatar */}
                <div className="relative flex-shrink-0">
                  <div className="w-8 h-8 rounded-full bg-gradient-to-br from-blue-400 to-blue-700 flex items-center justify-center text-white text-xs font-bold">
                    {contact.name.charAt(0)}
                  </div>
                  <Circle
                    size={10}
                    className={`absolute -bottom-0.5 -right-0.5 ${contact.online ? 'text-green-500 fill-green-500' : 'text-gray-300 fill-gray-300'}`}
                  />
                </div>
                {sidebarOpen && (
                  <span className="text-sm text-gray-700 truncate group-hover:text-blue-700">
                    {contact.name}
                  </span>
                )}
              </button>
            ))}
          </div>
        </div>
      </div>
    </>
  );
}
