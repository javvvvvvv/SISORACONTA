import { redirect } from 'next/navigation';

export default function RootPage() {
  // En producción, validar la sesión en las cookies (Server Side). 
  // Para el demo, lo redirigimos al login para respetar el flujo exigido:
  // Login -> Seleccionar Empresa -> Dashboard (AppShell)
  redirect('/login');
}
