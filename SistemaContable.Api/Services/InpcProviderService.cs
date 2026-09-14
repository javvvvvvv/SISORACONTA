using System;
using System.Collections.Generic;

namespace SistemaContable.Api.Services;

public class InpcProviderService
{
    // Mock de tabla de INPC publicados por INEGI
    private readonly Dictionary<(int Año, int Mes), decimal> _inpcHistorico = new()
    {
        { (2025, 6), 130.50m },
        { (2025, 12), 132.80m },
        { (2026, 3), 134.15m },
        { (2026, 6), 135.20m }
    };

    public decimal ObtenerInpc(int año, int mes)
    {
        if (_inpcHistorico.TryGetValue((año, mes), out var inpc))
            return inpc;
        
        // Retornar un valor base para fines de prueba si no existe
        return 135.00m;
    }
}
