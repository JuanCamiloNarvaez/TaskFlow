# TaskFlow — (.NET Web API + Angular + SQL Server)

Sistema interno de gestión de tareas para registrar usuarios, crear, asignar tareas y hacer seguimiento del estado.

## Stack
- **Backend:** .NET 9 Web API
- **Frontend:** Angular
- **DB:** SQL Server

---

## Requisitos
- **.NET SDK 9**
- **Node.js + npm**
- **SQL Server** (local)
- Cliente SQL recomendado: **Azure Data Studio** o **SSMS** (opcional)

---

## Estructura del repositorio
```
/backend/TaskFlow.Api
/frontend/taskflow-ui
/db/01_create_schema.sql
/db/02_queries.sql
README.md
```

---

## 1) Base de datos (SQL Server)

### Crear esquema
1. Conéctate a tu instancia de SQL Server.
2. Ejecuta el script:
   - `db/01_create_schema.sql`

Este script crea:
- Base de datos `TaskFlow`
- Tablas `Users` y `Tasks`
- Constraints (PK/FK/Unique/Check)
- Índice para consultas por usuario y orden por fecha
- Columna `AdditionalDataJson` con validación JSON (`ISJSON`)

> Nota: si tu cliente no soporta `GO`, ejecuta el script por bloques (o usa ADS/SSMS).

### Consultas de ejemplo
- Ejecuta `db/02_queries.sql` para ver ejemplos que cubren:
  - Tareas por usuario + filtro por estado + orden por fecha
  - `ISJSON`, `JSON_VALUE`, `JSON_QUERY`, `OPENJSON`
  - Filtrado por valor dentro del JSON
  - (Opcional) actualización con `JSON_MODIFY`

---

## 2) Backend (.NET Web API)

### Configuración
1. Ve al proyecto:
```bash
cd backend/TaskFlow.Api
```

2. Ajusta la conexión en `appsettings.Development.json`:
```json
{
  "ConnectionStrings": {
    "Default": "Server=localhost;Database=TaskFlow;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False"
  }
}
```
- Si usas instancia nombrada (ej. SQLEXPRESS):
  - `Server=localhost\\SQLEXPRESS;...`
- Si usas SQL Auth:
  - `User Id=...;Password=...;`

3. Ejecuta:
```bash
dotnet restore
dotnet run
```

La API debería levantar en una URL similar a:
- `http://localhost:<PUERTO>`
y exponer Swagger en:
- `http://localhost:<PUERTO>/swagger`

### Endpoints mínimos
- `POST /api/users`
- `GET /api/users`
- `POST /api/tasks`
- `GET /api/tasks`
- `PUT /api/tasks/{id}/status`

### Reglas de negocio implementadas
- El **título** de la tarea es obligatorio.
- Una tarea debe tener un **usuario asignado**.
- No se permite cambiar directamente de **Pending → Done** (debe pasar por InProgress).

### Decisiones técnicas
- Separación por capas: **Controller → Service → Repository**
- Uso de **DTOs** para requests/responses
- Validaciones y manejo consistente de errores (HTTP 400/409/404, etc.)
- Persistencia con SQL Server (EF / repositorios)
- Soporte JSON en SQL Server mediante columna `AdditionalDataJson` + `CHECK (ISJSON(...))`

---

## 3) Frontend (Angular)

### Configuración
1. Ve al proyecto:
```bash
cd frontend/taskflow-ui
```

2. Instala dependencias:
```bash
npm install
```

3. Configura la URL del backend en:
- `src/environments/environment.ts`

Ejemplo:
```ts
export const environment = {
  apiUrl: 'http://localhost:5191'
};
```

4. Ejecuta:
```bash
npm start
```
Frontend por defecto:
- `http://localhost:4200`

### Funcionalidad UI
- **Tareas**
  - Listado con filtro por estado
  - Crear tarea con **Reactive Form**
  - Selección de usuario desde listado
  - Cambio de estado (con restricción Pending→Done)
  - Manejo básico de errores
- **Usuarios**
  - Listar usuarios
  - Crear usuario (y refrescar listado)

---
