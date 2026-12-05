CREATE DATABASE BDVEHICULOS2026;
GO

USE BDVEHICULOS2026;
GO

CREATE TABLE Vehiculos
(
Id INT IDENTITY (1,1)PRIMARY KEY,
Placa VARCHAR (10) NOT NULL,
Marca VARCHAR (60) NOT NULL,
Modelo VARCHAR (60) NOT NULL,
Anio INT NOT NULL,
Precio DECIMAL (10,2) NOT NULL,
Estado VARCHAR (20) NOT NULL
);
GO

CREATE PROCEDURE usp_ListarVehiculos
AS
BEGIN
SELECT * FROM Vehiculos;
END;
GO

EXEC usp_ListarVehiculos;
GO

CREATE PROCEDURE usp_RegistrarVehiculo
@Placa VARCHAR (10),
@Marca VARCHAR (60),
@Modelo VARCHAR (60), 
@Anio INT,
@Precio DECIMAL (10,2),
@Estado VARCHAR (20)
AS
BEGIN
INSERT INTO Vehiculos
(Placa, Marca, Modelo, Anio, Precio, Estado)
VALUES
(@Placa, @Marca, @Modelo, @Anio, @Precio, @Estado);
END;
GO

CREATE PROCEDURE usp_ActualizarVehiculo
@Id INT,
@Placa VARCHAR (10),
@Marca VARCHAR  (60),
@Modelo VARCHAR (60),
@Anio INT,
@Precio DECIMAL (10,2),
@Estado VARCHAR (20)
AS
BEGIN
 UPDATE Vehiculos
 SET Placa = @Placa,
     Marca = @Marca,
     Modelo = @Modelo,
     Anio = @Anio,
     Precio = @Precio,
     Estado = @Estado
  WHERE Id =@Id;
 END;
 GO

 CREATE PROCEDURE usp_EliminarVehiculo
 @Id INT
 AS
 BEGIN
     DELETE FROM Vehiculos
     WHERE iD = @iD;
 END;
  GO

  SELECT name
  FROM sys.procedures;
  GO


  CREATE PROCEDURE usp_BuscarVehiculos
    @Marca VARCHAR(60),
    @Modelo VARCHAR(60)
AS
BEGIN
    SELECT *
    FROM Vehiculos
    WHERE Marca LIKE '%' + @Marca + '%'
    AND Modelo LIKE '%' + @Modelo + '%';
END;
GO

CREATE PROCEDURE usp_ReservarVehiculo
    @Id INT
AS
BEGIN
    UPDATE Vehiculos
    SET Estado = 'Reservado'
    WHERE Id = @Id
    AND Estado = 'Disponible';
END;
GO

CREATE PROCEDURE usp_FinalizarReserva
    @Id INT
AS
BEGIN
    UPDATE Vehiculos
    SET Estado = 'Disponible'
    WHERE Id = @Id
    AND Estado = 'Reservado';
END;
GO