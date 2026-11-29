# Franchise App

Aplicación sencilla para manejar franquicias, sus sucursales y los productos de cada sucursal con su stock.

Con ella se puede:

- Crear y ver franquicias.
- Crear y ver las sucursales de una franquicia.
- Crear y ver los productos de una sucursal.
- Actualizar el stock de un producto.

## Qué usé

- **Backend:** C# con .NET 8 (ASP.NET Core) y Entity Framework Core
- **Frontend:** React con Vite
- **Base de datos:** SQL Server

## Antes de empezar

Se necesita tener instalado:

- SDK de .NET 8
- Node.js 24 (también sirve desde la versión 22.13)
- SQL Server (lo probé en SQL Server 2025)
- Git

## Descargar el proyecto

```bash
git clone https://github.com/Rostin-M/franchise-app.git
cd franchise-app
```

## Correr el backend

1. Revisar la conexión a la base de datos en `backend/FranchiseApp.Api/appsettings.json`:

```json
"Default": "Server=localhost;Database=FranchiseDb;Trusted_Connection=True;TrustServerCertificate=True"
```

Esta cadena usa el usuario de Windows y la instancia por defecto. Si se usa SQL Server Express, cambiar `Server=localhost` por `Server=localhost\\SQLEXPRESS`.

1. Instalar la herramienta de Entity Framework (solo la primera vez):

```bash
dotnet tool install --global dotnet-ef --version "8.*"
```

1. Crear la base de datos y encender la API:

```bash
cd backend/FranchiseApp.Api
dotnet ef database update
dotnet run
```

La API queda en `http://localhost:5213` y se puede probar desde `http://localhost:5213/swagger`.

## Correr el frontend

En otra terminal, desde la carpeta principal del proyecto y con el backend encendido:

```bash
cd frontend
npm install
npm run dev
```

Luego abrir `http://localhost:5173`.

## Migraciones

El proyecto ya incluye la migración inicial, así que con `dotnet ef database update` es suficiente.

Si se cambia algún modelo, se crea una nueva migración y se aplica (desde `backend/FranchiseApp.Api`):

```bash
dotnet ef migrations add NombreDelCambio
dotnet ef database update
```

## Pruebas

Hay pruebas unitarias para algunas reglas de la API: nombre repetido, sucursal que no existe y actualización de stock. Usan una base de datos en memoria, así que no tocan SQL Server.

Con el backend apagado, desde la carpeta principal:

```bash
cd backend/FranchiseApp.Tests
dotnet test
```

## Cómo está organizado

```text
franchise-app/
├── backend/FranchiseApp.Api/
│   ├── Controllers/   Reciben las peticiones y responden
│   ├── Models/        Franchise, Branch y Product
│   ├── Dtos/          Datos que se pueden enviar y sus validaciones
│   ├── Data/          Conexión con la base de datos
│   └── Migrations/    Historial de cambios de la base de datos
├── backend/FranchiseApp.Tests/   Pruebas unitarias
└── frontend/src/
    ├── pages/         Una pantalla para franquicias, sucursales y productos
    ├── api.js         Función para llamar a la API y manejar errores
    └── App.jsx        Decide qué pantalla mostrar
```

El frontend le pide los datos a la API, la API valida la información y la guarda o la consulta en SQL Server usando Entity Framework.

Durante el desarrollo, Vite redirige las peticiones que empiezan por `/api` al backend (se configura en `frontend/vite.config.js`).

## Endpoints

| Método | Ruta | Para qué sirve |
| --- | --- | --- |
| GET | `/api/franchises` | Ver franquicias |
| POST | `/api/franchises` | Crear franquicia |
| GET | `/api/franchises/{franchiseId}/branches` | Ver sucursales |
| POST | `/api/franchises/{franchiseId}/branches` | Crear sucursal |
| GET | `/api/branches/{branchId}/products` | Ver productos |
| POST | `/api/branches/{branchId}/products` | Crear producto |
| PATCH | `/api/products/{productId}/stock` | Actualizar stock |

## Validaciones

- El nombre es obligatorio y admite máximo 100 caracteres.
- No se repiten nombres de franquicias, ni de sucursales dentro de una franquicia, ni de productos dentro de una sucursal.
- El stock es obligatorio y no puede ser negativo.
- Si se busca algo que no existe, la API responde 404.
