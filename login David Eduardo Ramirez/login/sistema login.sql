create database sistemalogin
go
use sistemalogin
go

 CREATE TABLE Roles (
 	IdRoles INT PRIMARY KEY IDENTITY,
 	Nombre NVARCHAR(50) UNIQUE NOT NULL
 );
 GO

 
 
 
-- Tabla de Usuarios con relación a Roles
 CREATE TABLE Usuarios (
 	IdUsuario INT PRIMARY KEY IDENTITY,
 	Nombre NVARCHAR(100),
 	Email NVARCHAR(100) UNIQUE,
 	clave NVARCHAR(255),
 	RolId INT,
 	FOREIGN KEY (RolId) REFERENCES Roles(IdRoles)
 );
 GO



 -- Insertar roles en la tabla Roles
 INSERT INTO Roles (Nombre)
 VALUES ('Administrador'), ('Empleado');
 
select IdRoles,Nombre from Roles;
 select * from Usuarios;