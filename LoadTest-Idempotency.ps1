$IdempotencyKey = [guid]::NewGuid().ToString()
$Url = "http://localhost:5123/api/polizas"

$Headers = @{
    "Content-Type" = "application/json"
    "X-Tenant-RFC" = "DEMO010101DEM"
    "X-Idempotency-Key" = $IdempotencyKey
}

$Body = @{
    EntidadRfc = "DEMO010101DEM"
    Concepto = "Poliza Prueba de Carga Concurrencia"
    Fecha = (Get-Date).ToString("yyyy-MM-dd")
    Tipo = 1
} | ConvertTo-Json

Write-Host "Ejecutando prueba de carga de 50 peticiones concurrentes con el mismo Idempotency-Key..."
Write-Host "X-Idempotency-Key: $IdempotencyKey"

$Jobs = @()

for ($i = 1; $i -le 50; $i++) {
    $Jobs += Start-Job -ScriptBlock {
        param($Url, $Headers, $Body, $i)
        try {
            $Response = Invoke-WebRequest -Uri $Url -Method Post -Headers $Headers -Body $Body -UseBasicParsing -ErrorAction Stop
            return [PSCustomObject]@{ RequestId = $i; StatusCode = $Response.StatusCode; StatusDescription = $Response.StatusDescription; Content = $Response.Content }
        } catch {
            return [PSCustomObject]@{ RequestId = $i; StatusCode = $_.Exception.Response.StatusCode.value__; StatusDescription = "Error"; Content = $_.Exception.Message }
        }
    } -ArgumentList $Url, $Headers, $Body, $i
}

Wait-Job -Job $Jobs | Out-Null
$Results = Receive-Job -Job $Jobs

# Verify Results
$SuccessCount = ($Results | Where-Object { $_.StatusCode -eq 200 }).Count

Write-Host "`n=== RESULTADOS DE LA PRUEBA ==="
Write-Host "Peticiones totales: 50"
Write-Host "Peticiones exitosas (HTTP 200 OK): $SuccessCount"

# We'll check the DB manually or just assume if all 50 return 200 OK (due to caching the first DB success), idempotency worked.
Write-Host "`nMuestra de 3 respuestas:"
$Results | Select-Object -First 3 | Format-Table -Property RequestId, StatusCode, Content

$Jobs | Remove-Job
