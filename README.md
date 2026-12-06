# DSW1_T2_PortasMariluz


# Sistema de Gestión y Reserva de Vehículos

## Datos del proyecto

- Estudiante: Mariluz Portas Sulca
- Curso: Desarrollo de Servicios Web I
- Evaluación: T2
- Institución: Cibertec
- Proyecto: DSW1_T2_PortasMariluz

## Descripción del proyecto

El presente proyecto consiste en el desarrollo de una aplicación web que permite gestionar vehículos y realizar sus reservas.

Para su desarrollo utilicé ASP.NET Core MVC con el lenguaje C# y SQL Server para almacenar la información.

El proyecto está dividido en dos partes: el mantenimiento de vehículos y la gestión de reservas.

## Tecnologías utilizadas

- Visual Studio
- C#
- ASP.NET Core MVC
- .NET 10
- SQL Server
- ADO.NET
- Microsoft.Data.SqlClient
- Bootstrap
- Git y GitHub

## Pregunta 1: Mantenimiento de vehículos

En esta primera parte se desarrollaron las operaciones CRUD:

- Listar vehículos.
- Registrar nuevos vehículos.
- Editar la información de un vehículo.
- Eliminar vehículos.

También se incorporaron validaciones para los campos obligatorios, el año, el precio y los estados permitidos.

Después de cada operación, el sistema muestra un mensaje de confirmación y retorna al listado de vehículos.

## Pregunta 2: Gestión de reservas

En esta segunda parte se implementaron las siguientes funcionalidades:

- Buscar vehículos por marca y modelo.
- Consultar los detalles de un vehículo.
- Verificar si un vehículo está disponible.
- Reservar un vehículo.
- Finalizar una reserva.

El sistema solamente permite reservar vehículos que se encuentran disponibles. Cuando se finaliza una reserva, el estado del vehículo cambia nuevamente a Disponible.

## Organización del proyecto

Para mantener el código ordenado, se utilizaron las siguientes carpetas:

- Models: contiene la clase Vehiculo y sus validaciones.
- Interfaces: contiene los métodos que debe implementar el repositorio.
- Repositories: contiene la conexión y las operaciones con SQL Server.
- Controllers: permite gestionar las solicitudes del usuario.
- Views: contiene las pantallas de la aplicación.
- Database: contiene el archivo SQL.

## Base de datos

Se utilizó la base de datos BDVEHICULOS2026, que contiene la tabla Vehiculos.

Para realizar las operaciones se utilizaron los siguientes procedimientos almacenados:

- usp_ListarVehiculos
- usp_RegistrarVehiculo
- usp_ActualizarVehiculo
- usp_EliminarVehiculo
- usp_BuscarVehiculos
- usp_ReservarVehiculo
- usp_FinalizarReserva

## Pasos para ejecutar el proyecto

1. Descargar o clonar el repositorio.
2. Abrir el proyecto en Visual Studio.
3. Ejecutar el archivo BDVEHICULOS2026.sql ubicado en la carpeta Database.
4. Configurar la conexión cnVehiculos en appsettings.json con el nombre del servidor SQL Server correspondiente.
5. Restaurar los paquetes NuGet.
6. Compilar y ejecutar el proyecto.

## Pruebas realizadas

Se realizaron pruebas de registro, edición, eliminación, búsqueda y reserva de vehículos.

También se comprobó el funcionamiento de las validaciones y los mensajes de confirmación.

## Aprendizaje

Durante el desarrollo de este proyecto pude reforzar mis conocimientos sobre ASP.NET Core MVC, procedimientos almacenados, conexión a bases de datos y validaciones.

Además, aprendí a vincular un proyecto de Visual Studio con GitHub y a utilizar los commits y push para guardar los avances del desarrollo.
