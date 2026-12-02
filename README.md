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

## Arquitectura en tres capas

- **Presentación (ASP.NET MVC):** `Controllers`, `Views` y formularios/modelos de pantalla. Los controladores reciben solicitudes web, aplican autorización y preparan las respuestas.
- **Lógica de negocio:** `Negocio`. `LibroServicio`, `UsuarioServicio`, `PrestamoServicio`, `SolicitudServicio` y `CuentaServicio` concentran las reglas y coordinan los casos de uso.
- **Acceso a datos:** `Data`. `BibliotecaContext` y los repositorios consultan o guardan información en SQL Server.

La dependencia va desde Presentación hacia Negocio y desde Negocio hacia Acceso a datos. Las capas están organizadas como carpetas dentro del proyecto MVC para conservar la configuración actual de Visual Studio.

## Inicio de sesión y permisos

- Abre `/Account/Login`. Si todavía no existe una cuenta administradora, usa el enlace para crear el primer administrador. Esa opción se bloquea después de crear la cuenta.
- El administrador puede registrar perfiles desde **Registrar Usuario**. También estudiantes y profesores pueden autorregistrarse desde **Crear cuenta de usuario**, sin perfil previo; ese formulario crea el perfil y la cuenta de acceso juntos.
- El autorregistro solo asigna el rol `Usuario`; el rol administrador se configura por separado y no puede elegirse desde el formulario público.
- El administrador puede administrar libros y usuarios y revisar las solicitudes. Un usuario puede consultar libros, registrar préstamos y enviar solicitudes de libros.
- Al registrar un préstamo se pueden agregar varios libros al carrito, indicar la cantidad por libro y escoger un plazo (1 día, 5 días, 1 semana o 1 mes). Se guardan fechas y horas en `PrestamosBiblioteca` y se descuenta la disponibilidad; el administrador consulta los préstamos activos y registra devoluciones desde **Préstamos actuales**.
- Cada usuario autenticado puede consultar su propio historial de préstamos, con fechas, cantidades y estado, desde **Mi historial de préstamos**.
- El catálogo también incluye ISBN y categoría, con búsqueda por título, autor, ISBN o categoría, filtros por autor/categoría y orden por disponibilidad o popularidad. Al iniciar la aplicación se agregan 20 títulos de demostración si su ISBN aún no está en la base.
- Las pantallas administrativas de préstamos actuales y usuarios permiten buscar por todos sus campos o seleccionar un campo concreto.
- Las contraseñas se guardan como derivaciones PBKDF2-SHA256 con sal aleatoria. Los permisos se validan también en las acciones del servidor.
- Las cuentas se guardan en `CuentasAcceso`. Las propuestas de libros se guardan en `Solicitudes`; al aceptarlas, el libro se crea en el inventario en la misma transacción.
