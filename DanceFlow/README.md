# DanceFlow System

## Requisitos
- Visual Studio 2022 o superior.
- .NET 10 SDK.
- SQL Server o SQL Server LocalDB.
- Herramientas de Entity Framework Core.

## Configuración de la Base de Datos

DanceFlow System utiliza **SQL Server** y **Entity Framework Core**, siguiendo el enfoque Code First.

La estructura de la base de datos se administra mediante migraciones de Entity Framework Core, incluidas en el proyecto `DanceFlow.Data`.

### Configuración de la conexión

Abre el archivo `appsettings.json`, ubicado en el proyecto `DanceFlow.Api`, y verifica la cadena de conexión identificada como `DanceFlowDb`.

Si utilizas SQL Server, configura el servidor según tu instancia. Si utilizas LocalDB, el valor del servidor debe ser:

Server=(localdb)\\MSSQLLocalDB

### Creación de la Base de Datos

1. Abre la solución `DanceFlow.sln` en Visual Studio.
2. Abre la **Consola del Administrador de paquetes**.
3. Ejecuta el siguiente comando para aplicar las migraciones y crear la base de datos:

Update-Database -Project DanceFlow.Data -StartupProject DanceFlow.Api

Este comando crea la base de datos con las tablas y relaciones necesarias para el funcionamiento del sistema.

## Ejecución del Sistema

1. Configura los proyectos `DanceFlow.Api` y `DanceFlow.WinForms` para que se ejecuten juntos.
2. Ejecuta la solución con `Ctrl + F5`.
3. Si aparece una solicitud para aceptar el certificado HTTPS de desarrollo, acepta para continuar.

**Nota:** La carpeta `Migrations` debe conservarse dentro del proyecto `DanceFlow.Data`, ya que contiene las migraciones necesarias para crear y actualizar la estructura de la base de datos.
