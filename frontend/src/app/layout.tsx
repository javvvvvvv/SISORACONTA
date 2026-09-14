import type { Metadata } from "next";
import localFont from "next/font/local";
import "./globals.css";
import CopilotoDrawer from "@/components/CopilotoDrawer";

// Sin fuentes para evitar error 500


export const metadata: Metadata = {
  title: "Sistema Contable",
  description: "ERP Financiero",
};

import { TenantProvider } from "@/components/TenantContext";
import { AppShellWrapper } from "@/components/AppShellWrapper";

export default function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode;
}>) {
  return (
    <html lang="es">
      <body className="antialiased m-0 p-0 h-screen w-screen overflow-hidden">
        <TenantProvider>
          <AppShellWrapper>
            {children}
          </AppShellWrapper>
        </TenantProvider>
      </body>
    </html>
  );
}
