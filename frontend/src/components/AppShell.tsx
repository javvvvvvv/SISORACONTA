"use client";

import React from 'react';
import { usePathname } from 'next/navigation';
import { Sidebar } from './Sidebar';
import { Header } from './Header';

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
        <main className="flex-1 overflow-auto p-4 md:p-6 relative">
          {children}
        </main>
      </div>
    </div>
  );
};
