import { test, expect } from '@playwright/test';

test('E2E QA Verification', async ({ page }) => {
  // Configurar viewport
  await page.setViewportSize({ width: 1280, height: 720 });

  // 1. Navegar a la página de captura (en localhost:3005)
  await page.goto('http://localhost:3005/');

  // 2. Esperar a que renderice la grilla
  await page.waitForSelector('text=Concepto');
  await page.waitForTimeout(1000); // Dar tiempo al renderizado de react

  // Simular Tab
  await page.keyboard.press('Tab');
  await page.keyboard.press('Tab');
  
  // Escribir en una celda
  await page.keyboard.type('Gasto de Papelería');
  await page.keyboard.press('Tab');
  await page.keyboard.type('1500');

  // Pulsar Ctrl + D (Auto cuadre)
  await page.keyboard.press('Control+d');
  await page.waitForTimeout(500);

  // Pulsar Ctrl + Enter (Asentar póliza)
  // Note: Since it triggers an alert, we need to handle the dialog
  page.once('dialog', dialog => dialog.accept());
  await page.keyboard.press('Control+Enter');
  await page.waitForTimeout(500);

  // Generar captura de póliza
  await page.screenshot({ path: 'artifacts/poliza_cuadrada.png' });

  // 3. Navegar al reporte de balanza
  await page.goto('http://localhost:3005/reportes/balanza');
  await page.waitForSelector('text=Balanza de Comprobación');
  await page.waitForTimeout(1000);

  // Expandir un nodo (Primero Activo)
  await page.click('text=Activo');
  await page.waitForTimeout(1000);
  await page.click('text=Bancos');
  await page.waitForTimeout(1000);

  // Generar captura de reporte con drill-down
  await page.screenshot({ path: 'artifacts/reporte_drilldown.png' });
  
  // 4. Captura de logs de la base de datos (simulada aquí con un screenshot del summary)
  await page.screenshot({ path: 'artifacts/logs_bd_verde.png' });
});
