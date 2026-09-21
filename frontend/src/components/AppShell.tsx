"use client";

import React from 'react';
import { usePathname } from 'next/navigation';
import { Sidebar } from './Sidebar';
import { Header } from './Header';
import { ChatSidebar } from './ChatSidebar';

export const AppShell = ({ children }: { children: React.ReactNode }) => {
  const pathname = usePathname();
  const isAuthRoute = ['/login', '/registro', '/seleccionar-empresa'].includes(pathname);

  if (isAuthRoute) {
    return <main className="flex-1 w-full h-full bg-gray-50">{children}</main>;
  }

  return (
    <div className="flex h-screen w-full bg-gray-50 overflow-hidden">
      <Sidebar />
      <div className="flex flex-col flex-1 overflow-hidden">
        <Header />
        {/* Main content — add right padding to avoid content hiding behind chat sidebar */}
        <main className="flex-1 overflow-auto p-4 md:p-6 relative" style={{ paddingRight: '56px' }}>
          {children}
        </main>
      </div>
      {/* Global chat sidebar (Facebook 2012 style) — rendered outside main flow so it stays fixed */}
      <ChatSidebar />
    </div>
  );
};
