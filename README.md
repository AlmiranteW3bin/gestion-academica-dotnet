# Gestión académica — ASP.NET Core MVC

Proyecto académico de Computación e Informática (Programación Orientada a Objetos II). Aplicación web de gestión de cursos, docentes y alumnos.

## Tecnologías y estructura

- C# y ASP.NET Core MVC (.NET 10).
- Entity Framework Core 10 y SQL Server.
- Vistas Razor, Bootstrap y validación de formularios.
- Arquitectura por capas: BE (entidades), DAL (acceso a datos), BL (lógica de negocio) y aplicación MVC (controladores y vistas).

## Funcionalidades

- Listar, crear, editar y eliminar cursos, docentes y alumnos.
- Relacionar cada alumno con un curso mediante una clave foránea.
- Formularios web con validación y persistencia relacional.

## Ejecutar en desarrollo

Requisitos: SDK .NET 10 y SQL Server (o LocalDB en Windows). El archivo de configuración usa una conexión de ejemplo a LocalDB sin credenciales personales. Para otra instancia, define `ConnectionStrings__CadenaSQL` como variable de entorno; no publiques tus contraseñas.

Desde la raíz del repositorio:

```powershell
dotnet restore
dotnet build
```

No se incluyen las migraciones ni el script SQL original. En una base local vacía, puedes generar una migración inicial con una versión compatible de dotnet-ef:

```powershell
dotnet ef migrations add InitialCreate --project POOII_T2_Chapilliquen.DAL --startup-project POOII_T2_Chapilliquen
dotnet ef database update --project POOII_T2_Chapilliquen.DAL --startup-project POOII_T2_Chapilliquen
dotnet run --project POOII_T2_Chapilliquen
```

Abre la URL que indique la consola. Usa datos ficticios para practicar. No se ha verificado una nueva ejecución del proyecto en este entorno; el repositorio es una copia de portafolio del trabajo académico.

## Créditos

Se conservan las licencias de las dependencias de validación y jQuery incluidas. Bootstrap se carga desde su CDN. No se incluyen bases de datos personales, archivos compilados ni configuraciones particulares del IDE.
