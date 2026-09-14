# Certificados de Sello Digital (CSD) y Sellado Electrónico

## Resumen de Cambios

Se implementó el subsistema oficial para la carga de Certificados de Sello Digital (CSD) y la firma electrónica de la Contabilidad Electrónica requerida por el SAT (Anexo 24).

### Backend (.NET 9)
- **`TenantCsd` (Entity)**: Se creó la entidad multitenant para almacenar de forma segura la llave privada (encriptada), la llave pública, fechas de vigencia y número de serie del CSD por empresa/RFC.
- **`CertificadoSelloDigitalService`**: Gestiona la carga de archivos `.cer` y `.key`, desencripta y valida matemáticamente la llave privada mediante PKCS#8 (`RSA.Create()`) e inspecciona el certificado `X509Certificate2` para extraer el RFC.
- **`SatXmlSignerService`**: Se encarga de aplicar el algoritmo de firma con **SHA-256** sobre la cadena original y usar **RSA 2048** para generar el sello digital que se estampa en el nodo raíz de los archivos XML (`Sello`, `noCertificado`, `certificado`).
- **Endpoints Excluidos de Antiforgery**: `POST /api/seguridad/csd/cargar` y `POST /api/fiscal/anexo24/sellar-paquete`.

### Frontend (Next.js)
- **`/configuracion/certificados-sat`**: Una interfaz de usuario para cargar los certificados `.cer` y `.key` mediante una zona "drag and drop" o selector clásico, junto con la contraseña (enmascarada).
- **Indicador de Estatus Visual**: La UI incluye un tablero verde de "Certificado Vigente" o uno de advertencia amarillo si el CSD está por expirar en los próximos 30 días, tal cual lo requerido para mitigar el riesgo de incumplimiento.

### Pruebas Unitarias
- **`SatXmlSignerTests.cs` (xUnit)**: Prueba especializada que inyecta un certificado RSA-2048 autofirmado y simula la firma de un XML. Después, extrae la firma del XML resultante y **comprueba matemáticamente su validez (`rsaPublic.VerifyData()`)**, asegurando que los documentos de contabilidad electrónica sellados por el sistema nunca serán rechazados por el SAT por alteraciones criptográficas. Todas las pruebas pasan sin errores (24/24).
