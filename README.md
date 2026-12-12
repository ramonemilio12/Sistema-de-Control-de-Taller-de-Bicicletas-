# Sistema de Control de Taller de Bicicletas

Aplicación web **distribuida** para gestionar un taller de bicicletas: clientes, sus
bicicletas, los técnicos y las órdenes de reparación con diagnósticos, costos y el
ciclo de vida completo de cada orden.

El proyecto está construido con **arquitectura en capas** y aplica de forma explícita
los principios de la Programación Orientada a Objetos (encapsulamiento, herencia,
polimorfismo, abstracción y sobrecarga).

> **Proyecto final universitario** — Autor: Ramon Emilio jimenez.

---

## 1. Funcionalidades

- **Clientes**: alta, edición, consulta y eliminación. Un cliente puede tener varias bicicletas (1 → N).
- **Bicicletas**: CRUD y **doble búsqueda** (por número de serie / por cliente + marca).
- **Técnicos**: CRUD y control de disponibilidad (activo / inactivo).
- **Reparaciones**: creación con diagnóstico, registro de costos en **RD$**, asignación de técnico,
  cálculo de costo total y **transiciones de estado validadas**.
- **Historial**: todas las reparaciones de una bicicleta.
- **Búsqueda y filtros** de reparaciones por cliente, estado, técnico y rango de fechas.
- **Dashboard**: reparaciones activas, órdenes listas para entregar e ingresos del mes.
- **Frontend en español**, limpio y responsive.

### Estados de una reparación

```
Recibida ──> EnDiagnostico ──> EnReparacion ──> Lista ──> Entregada
    │              │                │
    └──────────────┴────────────────┴──────> Cancelada
```

- `Recibida`: la bicicleta ingresó, todavía sin diagnóstico.
- `EnDiagnostico`: se está evaluando la falla.
- `EnReparacion`: se está ejecutando el trabajo.
- `Lista`: terminó y se puede entregar.
- `Entregada`: entregada al cliente (**estado final**).
- `Cancelada`: orden anulada (**estado final**).

---

## 2. Stack tecnológico

| Capa | Tecnología |
|------|-----------|
| Backend | ASP.NET Core Web API (.NET 8), C# |
| Base de datos | SQL Server 2022 + Entity Framework Core 8 (Code First + migraciones, TPT) |
| Frontend | React 19 + TypeScript + Vite |
| Despliegue | Docker + docker-compose (3 servicios) |
| Pruebas | xUnit (60 pruebas unitarias del dominio) |
| Control de versiones | Git |

---

## 3. Arquitectura

El sistema son **tres servicios independientes** que se comunican por HTTP/REST:

```
┌────────────────────┐         ┌─────────────────────┐         ┌────────────────────┐
│     Frontend       │  HTTP   │        API          │  SQL    │    SQL Server      │
│  React + TS (SPA)  │ ──────> │ ASP.NET Core 8      │ ──────> │  (EF Core)         │
│  servido por Nginx │  /api   │ (Repositorios+Servi)│ 1433    │                    │
└────────────────────┘         └─────────────────────┘         └────────────────────┘
```

El backend respeta la **separación en capas** (de dentro hacia fuera):

```
TallerBicicletas.Domain          -> Entidades, reglas de negocio, interfaces. NO depende de nadie.
        ▲
TallerBicicletas.Application     -> Servicios, DTOs, ServiceResult. Depende de Domain.
        ▲
TallerBicicletas.Infrastructure  -> EF Core, DbContext, repositorios, migraciones. Depende de Application.
        ▲
TallerBicicletas.Api             -> Controladores REST, Swagger, middleware de errores. Depende de Infrastructure.
```

> El **frontend nunca toca la base de datos ni el dominio**: solo consume la API por HTTP.

Diagramas detallados (clases, entidad-relación y estados) en [`docs/02-diagramas.md`](docs/02-diagramas.md).

---

## 4. Estructura del repositorio

```
Sistema-de-Control-de-Taller-de-Bicicletas/
├── backend/
│   ├── Dockerfile                     # Imagen de la API (multi-etapa)
│   ├── TallerBicicletas.sln
│   ├── src/
│   │   ├── TallerBicicletas.Domain/          # Entidades y reglas de negocio
│   │   ├── TallerBicicletas.Application/     # Servicios, DTOs, mapeo
│   │   ├── TallerBicicletas.Infrastructure/  # EF Core, repositorios, migraciones, seed
│   │   └── TallerBicicletas.Api/             # Controladores REST + Swagger
│   └── tests/
│       └── TallerBicicletas.Tests/           # Pruebas unitarias (xUnit)
├── frontend/
│   ├── Dockerfile                     # Imagen del frontend (Node -> Nginx)
│   ├── nginx.conf                     # Sirve la SPA y hace proxy de /api a la API
│   └── src/                           # Componentes, páginas, API y utilidades
├── docs/
│   ├── 01-requerimientos.md           # Requerimientos y reglas de negocio
│   ├── 02-diagramas.md                # Diagramas Mermaid
│   └── 03-presentacion-poo.md         # Guía de sustentación (conceptos POO)
├── docker-compose.yml
├── .env.example
└── README.md
```

---

## 5. Requisitos previos

**Opción recomendada (Docker):**

- Docker Desktop (con Docker Compose v2).

**Opción local (sin Docker):**

- .NET SDK 8.0
- Node.js 20+ y npm
- SQL Server (o LocalDB) en ejecución

---

## 6. Ejecución con Docker (recomendado)

Levanta los tres servicios (base de datos, API y frontend) con un solo comando.

```bash
# 1. Cree el archivo de variables de entorno a partir de la plantilla
copy .env.example .env        # Windows (PowerShell: Copy-Item .env.example .env)

# 2. Construya y levante los servicios
docker compose up --build
```

Cuando termine el arranque:

| Servicio | URL |
|----------|-----|
| **Aplicación web** | http://localhost:8080 |
| **Swagger (API)** | http://localhost:5080/swagger |
| **SQL Server** | `localhost:1433` (usuario `sa`) |

Notas:

- La **API espera** a que SQL Server esté sano (`healthcheck`) antes de arrancar.
- Las **migraciones y los datos de prueba** se aplican automáticamente al iniciar la API.
- Los datos persisten en el volumen `datos-sqlserver` aunque se detengan los contenedores.
- Para detener: `docker compose down` (añada `-v` para borrar también los datos).

---

## 7. Ejecución local (sin Docker)

### 7.1 Base de datos

Asegúrese de tener SQL Server disponible. La cadena de conexión se lee de
`ConnectionStrings:DefaultConnection` en
[`appsettings.json`](backend/src/TallerBicicletas.Api/appsettings.json) (por defecto usa
`Trusted_Connection` contra `localhost`).

La API aplica las migraciones y siembra datos de prueba automáticamente al arrancar.

### 7.2 API

```bash
cd backend/src/TallerBicicletas.Api
dotnet run
```

Swagger queda en **http://localhost:5080/swagger**.

> Para usar otra cadena de conexión sin tocar el repositorio, defina la variable de
> entorno `ConnectionStrings__DefaultConnection`.

### 7.3 Frontend

```bash
cd frontend
npm install
npm run dev
```

La aplicación queda en **http://localhost:5173** (apunta a `http://localhost:5080/api`
por defecto). Para cambiarla:

```bash
# frontend/.env
VITE_API_URL=http://localhost:5080/api
```

---

## 8. Pruebas

Las pruebas unitarias cubren el **dominio**: herencia, polimorfismo, sobrecarga,
transiciones de estado y validaciones.

```bash
cd backend
dotnet test
```

Resultado esperado: **60 pruebas aprobadas, 0 errores**.

---

## 9. Datos de prueba

Al iniciar, la API siembra datos de ejemplo (clientes, bicicletas, técnicos y órdenes en
distintos estados) para que el dashboard y los listados tengan información desde el primer
arranque. Ver [`TallerDbInitializer.cs`](backend/src/TallerBicicletas.Infrastructure/Persistence/TallerDbInitializer.cs).

---

## 10. Endpoints principales de la API

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/api/dashboard` | Indicadores del tablero |
| GET/POST | `/api/clientes` | Listar / crear clientes |
| GET/PUT/DELETE | `/api/clientes/{id}` | Obtener / actualizar / eliminar cliente |
| GET/POST | `/api/bicicletas` | Listar / crear bicicletas |
| GET | `/api/bicicletas/cliente/{clienteId}` | Bicicletas de un cliente |
| GET | `/api/bicicletas/buscar?numeroSerie=...` | Búsqueda 1: por serie |
| GET | `/api/bicicletas/buscar?clienteId=...&marca=...` | Búsqueda 2: por cliente + marca |
| GET/POST | `/api/tecnicos` | Listar / crear técnicos |
| PATCH | `/api/tecnicos/{id}/estado` | Activar / desactivar técnico |
| GET/POST | `/api/reparaciones` | Listar (con filtros) / crear órdenes |
| GET | `/api/reparaciones/{id}` | Detalle de la orden |
| GET | `/api/reparaciones/bicicleta/{bicicletaId}` | Historial por bicicleta |
| POST | `/api/reparaciones/{id}/diagnostico` | Registrar diagnóstico |
| PUT | `/api/reparaciones/{id}/estado` | Cambiar estado |
| PUT | `/api/reparaciones/{id}/costos` | Actualizar costos |
| PUT | `/api/reparaciones/{id}/tecnico` | Asignar técnico |
| GET | `/api/reparaciones/{id}/costo?descuento=0.1` | Costo con descuento (sobrecarga) |

La documentación interactiva completa está disponible en Swagger.

---

## 11. Seguridad y variables de entorno

- **No se suben credenciales al repositorio.** La contraseña de SQL Server se toma de la
  variable `MSSQL_SA_PASSWORD` definida en el archivo `.env` (ignorado por Git).
- Use [`.env.example`](.env.example) como plantilla.
- En local puede usar la cadena de conexión de `appsettings.json` o variables de entorno
  (`ConnectionStrings__DefaultConnection`).
