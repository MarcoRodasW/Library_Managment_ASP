# Library Management API

API REST para la gestión de una biblioteca, desarrollada con ASP.NET Core 10 y Entity Framework Core.

## Requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (local o Docker)

## Configuración de la Base de Datos

### Opción 1: SQL Server con Docker

```bash
docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=MyStrongPass123" \
  -p 1433:1433 --name sqlserver \
  -d mcr.microsoft.com/mssql/server:2022-latest
```

### Opción 2: SQL Server Local

Asegúrate de tener SQL Server instalado y ejecutándose en `localhost`.

### Configuración de la conexión

La cadena de conexión se encuentra en `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "SQLConnection": "Server=localhost;Database=LibraryManagment;User ID=SA;Password=MyStrongPass123;TrustServerCertificate=true;MultipleActiveResultSets=true"
  }
}
```

Modifica los valores según tu configuración de SQL Server.

## Migraciones

### Aplicar migraciones existentes

```bash
dotnet ef database update
```

### Crear una nueva migración

```bash
dotnet ef migrations add NombreDeLaMigracion
```

### Eliminar la última migración (si no se ha aplicado)

```bash
dotnet ef migrations remove
```

## Ejecutar el Proyecto

### Primera ejecución

En la primera ejecución, el proyecto aplicará las migraciones automáticamente y sembrará datos iniciales (clientes y libros de ejemplo). Solo asegúrate de que `SKIP_DB_INIT` esté en `false` o no esté definida:

```bash
# Restaurar dependencias
dotnet restore

# Ejecutar (aplicará migraciones y seed automáticamente)
dotnet run
```

### Ejecuciones posteriores

Si ya tienes la base de datos configurada y quieres omitir la inicialización:

```bash
SKIP_DB_INIT=true dotnet run
```

También puedes configurar esta variable en `Properties/launchSettings.json`:

```json
{
  "profiles": {
    "http": {
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development",
        "SKIP_DB_INIT": "false"
      }
    }
  }
}
```

La API estará disponible en:
- HTTP: `http://localhost:5124`
- HTTPS: `https://localhost:7092`

Swagger UI: `http://localhost:5124/swagger`

### Variables de Entorno

| Variable | Descripción | Valor por defecto |
|----------|-------------|-------------------|
| `ASPNETCORE_ENVIRONMENT` | Entorno de ejecución | `Development` |
| `SKIP_DB_INIT` | Omitir inicialización de DB (migraciones + seed) | `false` |

## Esquema de la Base de Datos

```
┌─────────────────┐       ┌─────────────────┐
│     Clients     │       │      Books      │
├─────────────────┤       ├─────────────────┤
│ Id (PK)         │       │ Id (PK)         │
│ Name            │       │ Title           │
│ Email           │       │ Author          │
│ CreatedAt       │       │ Description     │
└────────┬────────┘       └────────┬────────┘
         │                         │
         │ 1:N                     │ 1:N
         │                         │
         ▼                         ▼
┌─────────────────┐       ┌─────────────────┐
│      Loans      │       │   LoanDetails   │
├─────────────────┤       ├─────────────────┤
│ Id (PK)         │◄──────│ Id (PK)         │
│ ClientId (FK)   │  1:N  │ LoanId (FK)     │
│ Loan_date       │       │ BookId (FK)     │
│ Due_date        │       └─────────────────┘
│ LoanStatus      │
│ Created_at      │
└────────┬────────┘
         │
         │ 1:N
         ▼
┌─────────────────┐
│    Payments     │
├─────────────────┤
│ Id (PK)         │
│ Amount          │
│ PaymentDate     │
│ Created_at      │
│ LoanId (FK)     │
└─────────────────┘
```

### Entidades

#### Client
| Campo | Tipo | Restricciones |
|-------|------|---------------|
| Id | int | PK, Auto-increment |
| Name | string | Required, MaxLength(50) |
| Email | string | Required |
| CreatedAt | DateTime | Default: UTC Now |

#### Book
| Campo | Tipo | Restricciones |
|-------|------|---------------|
| Id | int | PK, Auto-increment |
| Title | string | Required, MaxLength(200) |
| Author | string | Required, MaxLength(100) |
| Description | string | Nullable |

#### Loan
| Campo | Tipo | Restricciones |
|-------|------|---------------|
| Id | int | PK, Auto-increment |
| ClientId | int | FK -> Clients |
| Loan_date | DateTime | Default: UTC Now |
| Due_date | DateTime | Default: Loan_date + 5 días |
| LoanStatus | enum | Pending, Completed, Late |
| Created_at | DateTime | Default: UTC Now |

#### LoanDetails
| Campo | Tipo | Restricciones |
|-------|------|---------------|
| Id | int | PK, Auto-increment |
| LoanId | int | FK -> Loans |
| BookId | int | FK -> Books |

#### Payment
| Campo | Tipo | Restricciones |
|-------|------|---------------|
| Id | int | PK, Auto-increment |
| Amount | decimal(18,2) | Required, >= 0 |
| PaymentDate | DateTime | Default: UTC Now |
| Created_at | DateTime | Default: UTC Now |
| LoanId | int | FK -> Loans |

## API Endpoints

### Clients

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/client` | Listar todos los clientes |
| GET | `/api/client/{id}` | Obtener cliente por ID |
| POST | `/api/client` | Crear nuevo cliente |

### Books

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/book` | Listar todos los libros |
| GET | `/api/book/{id}` | Obtener libro por ID |
| POST | `/api/book` | Crear nuevo libro |
| DELETE | `/api/book/{id}` | Eliminar libro |

### Loans

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/loan` | Listar todos los préstamos |
| GET | `/api/loan/{id}` | Obtener préstamo por ID |
| GET | `/api/loan/client/{clientId}` | Préstamos de un cliente |
| POST | `/api/loan` | Crear nuevo préstamo |
| PATCH | `/api/loan/{id}/status` | Actualizar estado del préstamo |
| DELETE | `/api/loan/{id}` | Eliminar préstamo |

### Payments

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/payment` | Listar todos los pagos |
| GET | `/api/payment/{id}` | Obtener pago por ID |
| GET | `/api/payment/loan/{loanId}` | Pago de un préstamo |
| GET | `/api/payment/calculate/{loanId}` | Calcular monto a pagar |
| POST | `/api/payment` | Registrar pago |

## Reglas de Negocio

- **Disponibilidad de libros**: Un libro no está disponible si está asociado a un préstamo con estado `Pending` o `Late`.
- **Fecha de devolución**: Se calcula automáticamente como 5 días después de la fecha del préstamo.
- **Cálculo de pago**:
  - Costo base: $20.00
  - Cargo por día de retraso: $2.00 por día
  - Total = Costo base + (Días de retraso × $2.00)
- **Un pago por préstamo**: Solo se permite registrar un pago por préstamo.

## Estructura del Proyecto

```
library_managment/
├── Controllers/          # Controladores de la API
├── Data/                 # DbContext e inicializador
├── Mapping/              # Perfiles de AutoMapper
├── Migrations/           # Migraciones de EF Core
├── Models/
│   └── Dtos/             # DTOs para requests/responses
├── Repository/
│   └── IRepository/      # Interfaces de repositorios
├── Constants/            # Enums y constantes
├── Program.cs            # Configuración de la aplicación
└── appsettings.json      # Configuración
```

## Dependencias

- AutoMapper 16.0.0
- Microsoft.EntityFrameworkCore.SqlServer 10.0.2
- Microsoft.EntityFrameworkCore.Tools 10.0.2
- Swashbuckle.AspNetCore 10.1.0
