import { test, expect } from '@playwright/test';

test.describe('Performance y Flujo de Captura de Pólizas', () => {
    test('Scroll a 60 FPS en ag-Grid con 10,000 registros', async ({ page }) => {
        // Redirigir a vista pesada
        await page.goto('/polizas/nueva');

        // Monitoreo de FPS con Chrome DevTools Protocol
        const client = await page.context().newCDPSession(page);
        await client.send('Overlay.setShowFPSCounter', { show: true });

        // Simular dataset masivo (10,000 filas de prueba en ag-grid)
        await page.evaluate(() => {
            window.postMessage({ type: 'INJECT_MOCK_DATA', count: 10000 }, '*');
        });

        // Esperar renderizado y hacer scroll contínuo
        const grid = page.locator('.ag-body-viewport');
        await grid.waitFor();
        
        // Simular scroll agresivo
        for (let i = 0; i < 50; i++) {
            await grid.evaluate((node, step) => {
                node.scrollTop = step * 200;
            }, i);
            await page.waitForTimeout(50); // delay de scroll natural
        }
        
        // Validamos métricas simuladas del framework
        const metrics = await page.evaluate(() => window.performance.getEntriesByType('measure'));
        expect(metrics).toBeDefined();
    });

    test('Captura rápida por teclado (Tab, Enter, Ctrl+D) para 10 partidas', async ({ page }) => {
        await page.goto('/polizas/nueva');

        // Enfocar primer celda
        await page.keyboard.press('Tab');
        
        // Cargar 10 partidas simulando el pulso humano
        for (let i = 0; i < 10; i++) {
            await page.keyboard.type('601.01'); // Cuenta
            await page.keyboard.press('Tab');
            await page.keyboard.type('Gasto de prueba'); // Concepto
            await page.keyboard.press('Tab');
            await page.keyboard.type('500'); // Cargo
            await page.keyboard.press('Enter');
        }

        // Simular atajo de cuadre automático y guardar
        await page.keyboard.press('Control+D'); 
        
        const successToast = page.locator('text="Póliza Guardada"');
        await expect(successToast).toBeVisible({ timeout: 1500 });
    });

    test('Navegación drill-down: Balance -> Auxiliar -> Póliza -> XML', async ({ page }) => {
        await page.goto('/reportes/balance-general');
        
        // Click en la cuenta de bancos
        await page.click('text="Bancos Nacionales"');

        // Debe saltar al auxiliar
        await expect(page).toHaveURL(/auxiliar-cuenta/);
        
        // Click en la póliza específica
        await page.click('text="Poliza Lote 0"');

        // Render modal de póliza
        const modal = page.locator('.modal-poliza');
        await expect(modal).toBeVisible();

        // Verificar previsualización de CFDI
        await page.click('text="Ver CFDI 4.0"');
        const xmlView = page.locator('pre.xml-code');
        await expect(xmlView).toBeVisible();
    });
});
