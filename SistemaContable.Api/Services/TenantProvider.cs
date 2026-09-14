namespace SistemaContable.Api.Services;

public interface ITenantProvider
{
    string TenantId { get; }
    void SetTenantId(string tenantId);
}

public class TenantProvider : ITenantProvider
{
    private string _tenantId = string.Empty;

    public string TenantId => _tenantId;

    public void SetTenantId(string tenantId)
    {
        _tenantId = tenantId;
    }
}
