using System;
using System.Threading.Tasks;

namespace SistemaContable.Api.Services;

public class ConciliacionResult
{
    public decimal UtilidadNetaContable { get; set; }
    
    // Ingresos Fiscales No Contables
    public decimal AjusteAnualInflacionAcumulable { get; set; }
    public decimal AnticiposClientes { get; set; }
    
    // Deducciones Contables No Fiscales
    public decimal DepreciacionContable { get; set; }
    public decimal GastosNoDeducibles { get; set; }
    public decimal ProvisionesContables { get; set; }

    // Deducciones Fiscales No Contables
    public decimal AjusteAnualInflacionDeducible { get; set; }
    public decimal DeduccionInversionesFiscal { get; set; }
    public decimal CostoVentaFiscal { get; set; } // Si difiere del contable

    // Ingresos Contables No Fiscales
    public decimal AnticiposAplicados { get; set; }
    public decimal UtilidadVentaActivoContable { get; set; }

    public decimal ResultadoFiscal { get; set; }
}

public class ConciliacionContableFiscalService
{
    public ConciliacionResult GenerarConciliacion(
        decimal utilidadContable,
        decimal ajusteAcumulable,
        decimal ajusteDeducible,
        decimal depreciacionContable,
        decimal deduccionFiscalActivos,
        decimal noDeducibles)
    {
        var result = new ConciliacionResult
        {
            UtilidadNetaContable = utilidadContable,
            AjusteAnualInflacionAcumulable = ajusteAcumulable,
            DepreciacionContable = depreciacionContable,
            GastosNoDeducibles = noDeducibles,
            AjusteAnualInflacionDeducible = ajusteDeducible,
            DeduccionInversionesFiscal = deduccionFiscalActivos
        };

        // Fórmula de Conciliación:
        // Utilidad Contable
        // (+) Ingresos Fiscales No Contables
        // (+) Deducciones Contables No Fiscales
        // (-) Deducciones Fiscales No Contables
        // (-) Ingresos Contables No Fiscales
        // (=) Resultado Fiscal

        decimal sumas = utilidadContable 
                      + result.AjusteAnualInflacionAcumulable 
                      + result.AnticiposClientes 
                      + result.DepreciacionContable 
                      + result.GastosNoDeducibles 
                      + result.ProvisionesContables;

        decimal restas = result.AjusteAnualInflacionDeducible 
                       + result.DeduccionInversionesFiscal 
                       + result.CostoVentaFiscal 
                       + result.AnticiposAplicados 
                       + result.UtilidadVentaActivoContable;

        result.ResultadoFiscal = Math.Round(sumas - restas, 2);

        return result;
    }
}
