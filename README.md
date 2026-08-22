# HelpDeskApp — Sistema de Mesa de Ayuda (Help Desk)

Aplicación de escritorio en **C# / Windows Forms** para la gestión de tickets de soporte técnico interno, desarrollada como proyecto académico (UPN, 2025).

## Funcionalidades

- **Login con roles**: cada rol ve un menú distinto según sus permisos
  - `admin` — acceso total al sistema
  - `tecnico` — gestión y seguimiento de tickets asignados
  - `empleado` — creación y consulta de sus tickets
- **Gestión de tickets**: crear, asignar técnico y cambiar de estado
- **Seguimiento**: historial de movimientos por ticket (`SeguimientoTickets`)
- **Reportes y consultas**:
  - Backlog de tickets pendientes
  - Ranking de técnicos por desempeño
  - Costo mensual de soporte por departamento

## Usuarios de prueba

> ⚠️ Las credenciales están precargadas en el código con fines demostrativos (`LoginForm.cs`). En un entorno real deberían validarse contra la base de datos y almacenarse con hash.

| Usuario | Contraseña | Rol |
|---------|-----------|-----|
| `admin` | `12345` | Administrador |
| `tecnico` | `12345` | Técnico |
| `empleado` | `12345` | Empleado |

## Tecnologías

- C# (.NET / Windows Forms)
- ADO.NET (`SqlConnection`) sobre **SQL Server**
- Arquitectura en capas: `Forms` → `Services` → `DataAccess`, con modelos en `Models`

## Estructura

```
HelpDeskApp/
├── Forms/        # Ventanas de la aplicación (login, menú, tickets, consultas)
├── Services/     # Lógica de negocio (tickets, asignación, ranking, backlog...)
├── DataAccess/   # Conexión a SQL Server (ADO.NET)
└── Models/       # Clases de dominio
```

## Puesta en marcha

1. Requisitos: Visual Studio 2019/2022 y SQL Server (Local o Express).
2. Crear la base de datos `HelpDeskDB` con las tablas: `Empleados`, `Departamentos`,
   `Tickets`, `EstadosTicket`, `Prioridades`, `SeguimientoTickets`, `CostosDepartamento`.
   La cadena de conexión está en `App.config` (usa autenticación de Windows:
   `Data Source=localhost;Initial Catalog=HelpDeskDB;Integrated Security=True`).
3. Abrir `HelpDeskApp.sln` en Visual Studio y ejecutar (F5).

## Autor

Proyecto académico — Joao Jairo Jiménez Contreras · [GitHub](https://github.com/ruson82)
