-- ============================================================
-- Registro Vehicular - Script de base de datos (SQL Server)
-- ============================================================

IF DB_ID('RegistroVehicularDB') IS NULL
BEGIN
    CREATE DATABASE RegistroVehicularDB;
END
GO

USE RegistroVehicularDB;
GO

-- ---------- Tabla: Propietarios ----------
IF OBJECT_ID('dbo.Propietarios', 'U') IS NOT NULL DROP TABLE dbo.Propietarios;
GO
CREATE TABLE dbo.Propietarios (
    Id            INT IDENTITY(1,1) PRIMARY KEY,
    Nombres       NVARCHAR(100) NOT NULL,
    Apellidos     NVARCHAR(100) NOT NULL,
    DPI           NVARCHAR(20)  NOT NULL UNIQUE,
    Telefono      NVARCHAR(20)  NULL,
    Email         NVARCHAR(150) NULL,
    Direccion     NVARCHAR(250) NULL,
    FechaRegistro DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- ---------- Tabla: Usuarios (login del sistema) ----------
IF OBJECT_ID('dbo.Usuarios', 'U') IS NOT NULL DROP TABLE dbo.Usuarios;
GO
CREATE TABLE dbo.Usuarios (
    Id            INT IDENTITY(1,1) PRIMARY KEY,
    Nombres       NVARCHAR(100) NOT NULL,
    Apellidos     NVARCHAR(100) NOT NULL,
    DPI           NVARCHAR(20)  NOT NULL,
    Telefono      NVARCHAR(20)  NULL,
    Email         NVARCHAR(150) NULL,
    NombreUsuario NVARCHAR(50)  NOT NULL UNIQUE,
    PasswordHash  NVARCHAR(200) NOT NULL,   -- SHA-256 en hexadecimal
    Rol           INT NOT NULL DEFAULT 2,   -- 1 = Administrador, 2 = Operador
    Activo        BIT NOT NULL DEFAULT 1
);
GO

-- ---------- Tabla: Vehiculos ----------
IF OBJECT_ID('dbo.Vehiculos', 'U') IS NOT NULL DROP TABLE dbo.Vehiculos;
GO
CREATE TABLE dbo.Vehiculos (
    Id            INT IDENTITY(1,1) PRIMARY KEY,
    Placa         NVARCHAR(15)  NOT NULL UNIQUE,
    Marca         NVARCHAR(60)  NOT NULL,
    Modelo        NVARCHAR(60)  NOT NULL,
    Anio          INT NOT NULL,
    Color         NVARCHAR(40)  NOT NULL,
    NumeroChasis  NVARCHAR(60)  NOT NULL,
    NumeroMotor   NVARCHAR(60)  NOT NULL,
    Tipo          INT NOT NULL,             -- ver enum TipoVehiculo
    Estado        INT NOT NULL DEFAULT 1,   -- ver enum EstadoVehiculo
    FechaRegistro DATETIME NOT NULL DEFAULT GETDATE(),
    PropietarioId INT NOT NULL,
    CONSTRAINT FK_Vehiculos_Propietarios FOREIGN KEY (PropietarioId)
        REFERENCES dbo.Propietarios(Id)
);
GO

-- ---------- Usuario administrador de ejemplo ----------
-- Usuario:    admin
-- Contraseña: admin123   (cámbiala apenas inicies sesión)
INSERT INTO dbo.Usuarios (Nombres, Apellidos, DPI, Telefono, Email, NombreUsuario, PasswordHash, Rol, Activo)
VALUES (
    'Administrador', 'Sistema', '0000000000000',
    '00000000', 'admin@registrovehicular.gt',
    'admin',
    '240BE518FABD2724DDB6F04EEB1DA5967448D7E831C08C8FA822809F74C720A9',
    1, 1
);
GO

-- ---------- Datos de ejemplo (opcional) ----------
INSERT INTO dbo.Propietarios (Nombres, Apellidos, DPI, Telefono, Email, Direccion)
VALUES ('Josue', 'Oliva', '2500123450101', '55512345', 'josue@ejemplo.com', 'Zona 1, Guatemala');

INSERT INTO dbo.Vehiculos (Placa, Marca, Modelo, Anio, Color, NumeroChasis, NumeroMotor, Tipo, Estado, PropietarioId)
VALUES ('P123ABC', 'Toyota', 'Corolla', 2021, 'Gris', 'CH123456789', 'MT987654321', 1, 1, 1);
GO
