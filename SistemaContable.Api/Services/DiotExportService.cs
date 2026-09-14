using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SistemaContable.Api.Services;

public record ProveedorDiotDto(string Rfc, decimal ValorActos16, decimal ValorActos8, decimal IvaRetenido);

public class DiotExportService
{
    public string GenerarLayoutDiot(IEnumerable<ProveedorDiotDto> proveedores)
    {
        var sb = new StringBuilder();

        // Agrupar por RFC para totalizar erogaciones
        var agrupados = proveedores
            .GroupBy(p => p.Rfc)
            .Select(g => new ProveedorDiotDto(
                g.Key, 
                g.Sum(x => x.ValorActos16), 
                g.Sum(x => x.ValorActos8), 
                g.Sum(x => x.IvaRetenido)
            ));

        foreach (var prov in agrupados)
        {
            var rfc = prov.Rfc;
            var tipoTercero = rfc.Length == 13 || rfc.Length == 12 ? "04" : "05"; // 04 Proveedor Nacional
            var tipoOperacion = "85"; // 85 Otros
            
            // Layout DIOT A-29 pipe-delimited
            sb.AppendLine($"{tipoTercero}|{tipoOperacion}|{rfc}|||||||{(int)prov.ValorActos16}||{(int)prov.ValorActos8}|||||||||||{(int)prov.IvaRetenido}||");
        }

        return sb.ToString();
    }
}
