# Registro Vehicular — Sistema de Registro de Vehículos (Tránsito)

Proyecto ASP.NET Core MVC en 3 capas, con login, CRUD de vehículos/propietarios,
y generación de reportes en PDF y Excel. Diseñado como proyecto universitario
de Programación Orientada a Objetos con conexión a **SQL Server** vía ADO.NET puro.

## Arquitectura (POO en capas)

```
Models/       -> Entidades (Persona abstracta -> Propietario, Usuario; Vehiculo)
Data/         -> Capa de acceso a datos (ADO.NET puro: SqlConnection/SqlCommand)
Services/     -> Lógica de negocio (autenticación, generación de reportes)
Controllers/  -> Controladores MVC
Views/        -> Vistas Razor (Bootstrap 5)
Database/     -> Script schema.sql para SQL Server
```

Conceptos de POO aplicados:
- **Herencia**: `Persona` (abstracta) → `Propietario`, `Usuario`
- **Polimorfismo**: `NombreCompleto()` sobreescrito en cada clase hija
- **Abstracción**: interfaz genérica `IRepositorio<T>`
- **Encapsulamiento**: propiedades con getters/setters, lógica interna oculta en los repositorios

## Requisitos

- .NET SDK 8.0+
- SQL Server (Express, Developer o LocalDB) + SQL Server Management Studio
- Visual Studio 2022 o VS Code

## Instalación

1. **Base de datos**: abre `Database/schema.sql` en SQL Server Management Studio
   y ejecútalo completo. Esto crea la base `RegistroVehicularDB`, las tablas,
   y un usuario admin de prueba.

2. **Cadena de conexión**: edita `appsettings.json` con el nombre real de tu
   instancia de SQL Server:
   ```json
   "RegistroVehicularDB": "Server=TU_SERVIDOR;Database=RegistroVehicularDB;Trusted_Connection=True;TrustServerCertificate=True;"
   ```

3. **Restaurar paquetes NuGet** (requiere conexión a internet):
   ```
   dotnet restore
   ```
   Paquetes usados: `Microsoft.Data.SqlClient`, `QuestPDF` (reportes PDF),
   `ClosedXML` (reportes Excel).

4. **Ejecutar**:
   ```
   dotnet run
   ```
   Abre el navegador en la URL que indique la consola (ej. `https://localhost:5001`).

## Acceso de prueba

- **Usuario:** `admin`
- **Contraseña:** `admin123`

Cambia esta contraseña o crea nuevos usuarios directamente en la tabla
`Usuarios` (el hash se genera con SHA-256; puedes ampliar `AutenticacionService`
para tener una pantalla de "crear usuario" desde la interfaz).

## Funcionalidades

- Login con cookies de autenticación (`Account/Login`)
- CRUD completo de Vehículos y Propietarios
- Búsqueda por placa, marca o propietario
- Exportar el listado de vehículos a **PDF** y **Excel** desde el listado o el panel
- Panel con estadísticas generales (total de vehículos, propietarios, activos, robados)

## Próximos pasos sugeridos

- Agregar pantalla de gestión de usuarios (alta/baja/cambio de rol) restringida a Administrador
- Agregar paginación en el listado de vehículos si crece mucho
- Agregar bitácora/auditoría de cambios (quién modificó qué vehículo y cuándo)
