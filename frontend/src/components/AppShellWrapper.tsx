"use client";
import React from 'react';
import { usePathname, useRouter } from 'next/navigation';
import { AppShell } from './AppShell';
import CopilotoDrawer from './CopilotoDrawer';
import { useTenant } from './TenantContext';

export function AppShellWrapper({ children }: { children: React.ReactNode }) {
  const pathname = usePathname();
  const { empresaActiva } = useTenant();
  const router = useRouter();

  const isAuthRoute = pathname === '/login' || pathname === '/seleccionar-empresa' || pathname === '/';

  React.useEffect(() => {
    if (!isAuthRoute && !empresaActiva) {
      router.push('/seleccionar-empresa');
    }
  }, [isAuthRoute, empresaActiva, router]);

  if (isAuthRoute) {
    return <>{children}</>;
  }

  if (!empresaActiva) {
    return null; // prevent flash of content
  }

  return (
    <>
      <AppShell>
        {children}
      </AppShell>
      <CopilotoDrawer />
    </>
  );
}
