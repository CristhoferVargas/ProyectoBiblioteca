# Biblioteca del Cielo

Aplicación web ASP.NET MVC 5 para administrar el inventario de libros y los usuarios de una biblioteca escolar.

## Requisitos

- Visual Studio 2019 o 2022 con desarrollo ASP.NET y .NET Framework 4.7.2.
- SQL Server LocalDB con la instancia `MSSQLLocalDB`.
- Restaurar los paquetes NuGet de la solución antes de compilar.

## Base de datos

La aplicación usa Entity Framework 6 y la cadena configurada en `ProyectoBiblioteca/Web.config`:

- Servidor: `(localdb)\MSSQLLocalDB`
- Base de datos: `BibliotecaEscolar`
- Autenticación: Windows

Al iniciar la aplicación, Entity Framework crea la base y las tablas si todavía no existen. La primera creación agrega dos libros y dos usuarios de ejemplo. Las operaciones posteriores se guardan en SQL Server y permanecen al cerrar y volver a iniciar la aplicación.

Si LocalDB no inicia automáticamente, abre una consola de desarrollador y ejecuta `sqllocaldb start MSSQLLocalDB`. No elimines la base `BibliotecaEscolar` si quieres conservar los datos.

## Ejecutar

1. Abre `ProyectoBiblioteca.slnx` en Visual Studio.
2. Restaura los paquetes NuGet.
3. Inicia el proyecto con IIS Express.
4. Usa el menú para administrar libros y usuarios.

## Persistencia

El acceso a datos se realiza desde `Data/BibliotecaRepositorio.cs` mediante `Data/BibliotecaContext.cs`. Las entidades actuales son `LibroModel` y `UsuarioModel`.
