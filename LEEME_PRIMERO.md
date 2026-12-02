# POS Multi-Bodega

## Qué se entrega

Solución Visual Studio con dos proyectos: POSMultiBodega (aplicación web) y POSMultiBodega.Tests (validaciones). Las entidades, los repositorios y la lógica de negocio están en Models, Models/Datos y Models/Negocio.

## Requisitos

- Windows + Visual Studio 2022/2026, cargas de trabajo **Desarrollo de ASP.NET y web** y **Desarrollo de escritorio de .NET**, targeting pack **.NET Framework 4.7.2**.
- SQL Server Express LocalDB 2019 o posterior instalado en la PC. Se usa la instancia local de Visual Studio (MSSQLLocalDB).
- Restauración NuGet de **EntityFramework 6.5.1**, **Microsoft.AspNet.Mvc 5.2.9**, **Microsoft.AspNet.Razor 3.2.9**, **Microsoft.AspNet.WebPages 3.2.9**, **Microsoft.Web.Infrastructure 2.0.0**.
- IIS Express instalado (habitualmente Visual Studio).

## Instrucciones paso a paso

1. Descomprimir el ZIP completo en una carpeta donde Windows permita escribir.
2. En Visual Studio abrir `POSMultiBodega.sln`.
3. Restaurar paquetes NuGet de la solución (clic derecho en Solución > **Restaurar paquetes NuGet**). Si aparece una versión incompatible, instalar la versión compatible a través de NuGet.
4. La base viene en App_Data/POSMultiBodega_BD.mdf, junto con su archivo de registro. El proyecto abre esa copia local automáticamente al ejecutar.
5. Para ver sus tablas en Visual Studio, abre el Explorador de servidores, agrega una conexión de datos de tipo Archivo de base de datos de Microsoft SQL Server y selecciona POSMultiBodega_BD.mdf en App_Data.
6. Para llevar tus datos a otra PC, detén IIS Express, cierra la conexión al MDF en Visual Studio y copia la solución completa, incluidos el MDF y el LDF. Si abres el MDF con LocalDB más reciente, se puede actualizar el formato; usa esa versión o una posterior para las siguientes copias.
7. Elegir `POSMultiBodega` > **Establecer como proyecto de inicio**. En propiedades web usar IIS Express; activar SSL en IIS Express y configurar `forms requireSSL=true` antes de un despliegue real, con HTTPS obligatorio.
8. Compilar solución (`Ctrl+Shift+B`); resolver errores antes de avanzar.
9. Ejecutar (`F5`). En el primer acceso, la web redirige a `/Cuenta/Instalar`: crear una cuenta administradora propia con contraseña fuerte, mínimo 10 caracteres. No se proporcionan credenciales fijas.
10. Iniciar sesión, registrar productos y entradas de stock en Inventarios, luego probar punto de venta y transferencias. El script trae `Bodega Central` y categoría `Abarrotes` para iniciar.
11. En Visual Studio, abrir **Prueba > Explorador de pruebas** y ejecutar las pruebas de POSMultiBodega.Tests.

## Arquitectura

`Views` HTML/Razor + CSS `Content/site.css` + JavaScript AJAX `Scripts/pos.js` -> `Controllers` MVC -> `BLL` -> `DAL` (ADO.NET SQL transaccional y EF6 de consulta) -> SQL Server.

`_Layout.cshtml` equivale conceptualmente a Master Pages del PDF de CIBERTEC. Se utilizan conceptos ASP.NET MVC, ADO.NET, seguridad, arquitectura por capas, JavaScript y AJAX. **WebForms `.aspx` y WCF clásico no se mezclan** con MVC5.

## Notas importantes y limitaciones

- Verificado en Windows con Visual Studio, MSBuild, IIS Express y SQL Server LocalDB.  Las pruebas de integración usaron una base independiente y verificaron instalación, login, catálogo, inventario, venta POS, ticket PDF, transferencia y reportes.
- El comprobante PDF es un ticket interno en Helvetica ASCII, **no un comprobante electrónico fiscal SUNAT**.
- WhatsApp REST automático **no está activado**: exige proveedor, plantillas aprobadas, consentimiento del destinatario, credenciales y pruebas externas. No se incluyen credenciales ficticias ni simulaciones engañosas.
- Borradores offline: el carrito se conserva en `localStorage`; **la venta final requiere conexión** y confirmación del servidor (no se garantiza sincronización automática offline).
- Hay validación de permisos por roles y tokens antifalsificación. Antes de producción: exigir HTTPS, configurar cabeceras de seguridad, gestión de secretos, auditoría avanzada, protección de claves, limitación de intentos, copias de seguridad, pruebas de integración, validación fiscal y análisis NuGet.
- Las sucursales utilizan una base SQL compartida; LocalDB es **solo para desarrollo**. Para varias ubicaciones usar SQL Server compartido.
- Se recomienda revisar paquetes con `dotnet list package --vulnerable` u opciones equivalentes de NuGet antes de distribuir.
- CrearBaseLocal.sql es el respaldo del esquema y se ejecuta sobre la conexión al archivo MDF del proyecto.
