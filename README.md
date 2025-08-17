# EventEase

EventEase es una aplicación web para la gestión de eventos corporativos y sociales, desarrollada con ASP.NET Core Blazor Server y Entity Framework Core.

## Características principales
- Navegación entre páginas: lista de eventos, detalles y registro.
- Tarjetas de evento con nombre, fecha, ubicación y estado.
- Registro de usuarios con validación de datos.
- Seguimiento de sesión y asistencia de usuarios.
- Paginación y optimización para grandes volúmenes de eventos.
- Manejo de errores y rutas inválidas (página 404).
- Suite de tests automatizados con xUnit y Moq.

## Estructura del proyecto
- **Data/Models**: Modelos de datos (`Event`, `Registration`).
- **Services**: Lógica de negocio y acceso a datos.
- **Pages**: Componentes de interfaz y navegación.
- **Tests**: Pruebas unitarias y de integración.

## Instalación y ejecución
1. Clona el repositorio.
2. Restaura los paquetes con `dotnet restore`.
3. Ejecuta la aplicación con `dotnet run`.
4. Accede a la web en `http://localhost:5000`.

## Ejecutar tests
```powershell
dotnet test --verbosity normal
```

## Requisitos
- .NET 8.0 SDK
- SQLite (opcional, para persistencia local)
