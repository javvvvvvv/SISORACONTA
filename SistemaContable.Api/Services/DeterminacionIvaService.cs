using System.Collections.Generic;
using System.Linq;

namespace SistemaContable.Api.Services;

public record CfdiFacturaDto(string Rfc, decimal Subtotal, decimal Iva16, decimal Iva8, bool EsCobrado, bool EsPagado, bool Cancelado, string TipoComprobante);

public class DeterminacionIvaService
{
    public (decimal Base16, decimal Base8, decimal IvaTrasladadoCobrado, decimal IvaAcreditablePagado, decimal IvaNeto) CalcularImpuestosMensuales(IEnumerable<CfdiFacturaDto> cfdis)
    {
        var activos = cfdis.Where(c => !c.Cancelado && c.TipoComprobante != "E"); // Excluir notas de crédito (Egreso) y cancelados para sumas

        // Notas de crédito / devoluciones
        var egresos = cfdis.Where(c => !c.Cancelado && c.TipoComprobante == "E").ToList();
        
        decimal base16 = 0, base8 = 0, ivaTrasladado = 0, ivaAcreditable = 0;

        foreach (var cfdi in activos)
        {
            if (cfdi.EsCobrado)
            {
                base16 += cfdi.Iva16 > 0 ? cfdi.Subtotal : 0;
                base8 += cfdi.Iva8 > 0 ? cfdi.Subtotal : 0;
                ivaTrasladado += cfdi.Iva16 + cfdi.Iva8;
            }
            if (cfdi.EsPagado)
            {
                ivaAcreditable += cfdi.Iva16 + cfdi.Iva8;
            }
        }

        // Restar notas de crédito a las bases y al IVA
        foreach (var egreso in egresos)
        {
            if (egreso.EsCobrado) 
            {
                base16 -= egreso.Iva16 > 0 ? egreso.Subtotal : 0;
                base8 -= egreso.Iva8 > 0 ? egreso.Subtotal : 0;
                ivaTrasladado -= (egreso.Iva16 + egreso.Iva8);
            }
            if (egreso.EsPagado)
            {
                ivaAcreditable -= (egreso.Iva16 + egreso.Iva8);
            }
        }

        return (base16, base8, ivaTrasladado, ivaAcreditable, ivaTrasladado - ivaAcreditable);
    }
}
