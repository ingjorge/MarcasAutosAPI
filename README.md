# 🚗 Marcas Autos API

API REST desarrollada en .NET 8 para gestionar marcas de automóviles con PostgreSQL.

---

## 📋 Tabla de Contenidos

1. [Tecnologías Utilizadas](#-tecnologías-utilizadas)
2. [Requisitos Previos](#-requisitos-previos)
3. [Instalación desde Visual Studio 2022](#-instalación-desde-visual-studio-2022)
4. [Configuración de PostgreSQL](#-configuración-de-postgresql)
5. [Instalación de Dependencias](#-instalación-de-dependencias)
6. [Crear Migraciones](#-crear-migraciones)
7. [Ejecutar la Aplicación](#-ejecutar-la-aplicación)
8. [Ejecutar con Docker](#-ejecutar-con-docker)
9. [Pruebas Unitarias](#-pruebas-unitarias)
10. [Endpoints de la API](#-endpoints-de-la-api)
11. [Solución de Problemas](#-solución-de-problemas)

---

## 🛠️ Tecnologías Utilizadas

### Backend
- **.NET 8.0** - Framework principal
- **ASP.NET Core Web API** - Para crear la API REST
- **Entity Framework Core 8.0** - ORM para acceso a datos
- **Npgsql.EntityFrameworkCore.PostgreSQL 8.0** - Provider de PostgreSQL para EF Core

### Base de Datos
- **PostgreSQL 16** - Sistema de gestión de base de datos relacional

### Testing
- **XUnit 2.6.2** - Framework de pruebas unitarias
- **Moq 4.20.70** - Librería para crear mocks
- **Microsoft.EntityFrameworkCore.InMemory 8.0** - Base de datos en memoria para pruebas
- **Coverlet 6.0.0** - Herramienta para medir cobertura de código

### Documentación
- **Swagger/OpenAPI** - Documentación interactiva de la API

### Contenedores
- **Docker** - Contenedorización de la aplicación
- **Docker Compose** - Orquestación de contenedores

---

## 📋 Requisitos Previos

Antes de comenzar, asegúrate de tener instalado:

### Obligatorios
- ✅ **[.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)** - Versión 8.0 o superior
- ✅ **[Visual Studio 2022](https://visualstudio.microsoft.com/)** - Community, Professional o Enterprise
  - Durante la instalación, selecciona la carga de trabajo: **"ASP.NET and web development"**
- ✅ **[PostgreSQL 16](https://www.postgresql.org/download/)** - Para ejecución local
  - Durante la instalación, anota la contraseña del usuario `postgres`

### Opcionales (para Docker)
- ⚙️ **[Docker Desktop](https://www.docker.com/products/docker-desktop/)** - Para ejecutar con contenedores
- ⚙️ **[Git](https://git-scm.com/downloads)** - Para control de versiones

---

## 🚀 Instalación desde Visual Studio 2022

### Paso 1: Crear la Solución y Proyecto API

1. **Abrir Visual Studio 2022**
   - Haz clic en **"Create a new project"**

2. **Seleccionar plantilla**
   - En el buscador escribe: `ASP.NET Core Web API`
   - Selecciona **"ASP.NET Core Web API"** (C#)
   - Clic en **"Next"**

3. **Configurar el proyecto**
   - **Project name:** `MarcasAutosAPI`
   - **Location:** Selecciona la carpeta donde guardarás el proyecto
   - **Solution name:** `MarcasAutosAPI`
   - ❌ **Desmarca** "Place solution and project in the same directory"
   - Clic en **"Next"**

4. **Información adicional**
   - **Framework:** `.NET 8.0 (Long Term Support)`
   - **Authentication type:** `None`
   - ✅ **Marca** "Configure for HTTPS"
   - ✅ **Marca** "Enable OpenAPI support"
   - ✅ **Marca** "Use controllers"
   - ❌ **Desmarca** "Enable Docker"
   - Clic en **"Create"**

---

### Paso 2: Crear Estructura de Carpetas

En el **Solution Explorer**:

1. Clic derecho en el proyecto **MarcasAutosAPI**
2. **Add** → **New Folder**
3. Crea las siguientes carpetas:
   - `Models`
   - `Data`
   - `Controllers` (si no existe)

---

### Paso 3: Crear el Proyecto de Pruebas

1. **Agregar nuevo proyecto**
   - Clic derecho en la **Solution** (no en el proyecto)
   - **Add** → **New Project...**

2. **Seleccionar plantilla de pruebas**
   - Busca: `xUnit Test Project`
   - Selecciona **"xUnit Test Project"** (C#)
   - Clic en **"Next"**

3. **Configurar proyecto de pruebas**
   - **Project name:** `MarcasAutosAPI.Tests`
   - **Location:** (Debe estar en la misma carpeta que la solución)
   - Clic en **"Next"**
   - **Framework:** `.NET 8.0`
   - Clic en **"Create"**

4. **Agregar referencia al proyecto API**
   - Clic derecho en **MarcasAutosAPI.Tests**
   - **Add** → **Project Reference...**
   - ✅ Marca **MarcasAutosAPI**
   - Clic en **"OK"**

5. **Crear carpeta Controllers en el proyecto de pruebas**
   - Clic derecho en **MarcasAutosAPI.Tests**
   - **Add** → **New Folder**
   - Nombre: `Controllers`

---

## 📦 Instalación de Dependencias

### Opción 1: Usando Package Manager Console (Recomendado)

1. **Abrir Package Manager Console**
   - **Tools** → **NuGet Package Manager** → **Package Manager Console**

2. **Instalar paquetes para el proyecto API**

   Asegúrate de que en el dropdown **"Default project"** esté seleccionado **MarcasAutosAPI**

   ```powershell
   Install-Package Microsoft.EntityFrameworkCore -Version 8.0.0
   ```

   ```powershell
   Install-Package Microsoft.EntityFrameworkCore.Design -Version 8.0.0
   ```

   ```powershell
   Install-Package Microsoft.EntityFrameworkCore.Tools -Version 8.0.0
   ```

   ```powershell
   Install-Package Npgsql.EntityFrameworkCore.PostgreSQL -Version 8.0.0
   ```

3. **Instalar paquetes para el proyecto de pruebas**

   Cambia el dropdown **"Default project"** a **MarcasAutosAPI.Tests**

   ```powershell
   Install-Package Microsoft.EntityFrameworkCore.InMemory -Version 8.0.0
   ```

   ```powershell
   Install-Package Microsoft.AspNetCore.Mvc.Testing -Version 8.0.0
   ```

   ```powershell
   Install-Package Moq -Version 4.20.70
   ```

   ```powershell
   Install-Package coverlet.collector -Version 6.0.0
   ```

   ```powershell
   Install-Package coverlet.msbuild -Version 6.0.0
   ```

---

### Opción 2: Usando NuGet Package Manager (GUI)

#### Para el proyecto API (MarcasAutosAPI):

1. Clic derecho en el proyecto **MarcasAutosAPI**
2. **Manage NuGet Packages...**
3. Ve a la pestaña **"Browse"**
4. Busca e instala cada uno de estos paquetes (versión 8.0.0):
   - `Microsoft.EntityFrameworkCore`
   - `Microsoft.EntityFrameworkCore.Design`
   - `Microsoft.EntityFrameworkCore.Tools`
   - `Npgsql.EntityFrameworkCore.PostgreSQL`

#### Para el proyecto de pruebas (MarcasAutosAPI.Tests):

1. Clic derecho en el proyecto **MarcasAutosAPI.Tests**
2. **Manage NuGet Packages...**
3. Ve a la pestaña **"Browse"**
4. Busca e instala:
   - `Microsoft.EntityFrameworkCore.InMemory` (8.0.0)
   - `Microsoft.AspNetCore.Mvc.Testing` (8.0.0)
   - `Moq` (4.20.70)
   - `coverlet.collector` (6.0.0)
   - `coverlet.msbuild` (6.0.0)

---

## 🗄️ Configuración de PostgreSQL

### Instalación de PostgreSQL

1. **Descargar PostgreSQL 16**
   - Ve a: https://www.postgresql.org/download/
   - Descarga el instalador para tu sistema operativo

2. **Instalar PostgreSQL**
   - Ejecuta el instalador
   - Durante la instalación:
     - **Puerto:** `5432` (por defecto)
     - **Usuario:** `postgres` (por defecto)
     - **Contraseña:** `postgres123` (o la que prefieras)
     - ⚠️ **Importante:** Anota la contraseña, la necesitarás

3. **Verificar instalación**
   - Abre **pgAdmin 4** (se instala con PostgreSQL)
   - Conéctate al servidor con la contraseña que configuraste

### Configurar Cadena de Conexión

1. **Abrir appsettings.json** en el proyecto MarcasAutosAPI

2. **Agregar/Modificar la sección ConnectionStrings:**

   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Host=localhost;Port=5432;Database=MarcasAutosDB;Username=postgres;Password=TU_CONTRASEÑA_AQUI"
   }
   ```

   ⚠️ **Importante:** Reemplaza `TU_CONTRASEÑA_AQUI` con la contraseña que configuraste en PostgreSQL

3. **Hacer lo mismo en appsettings.Development.json**

---

## 🔄 Crear Migraciones

### Paso 1: Crear la Migración Inicial

1. **Abrir Package Manager Console**
   - **Tools** → **NuGet Package Manager** → **Package Manager Console**

2. **Asegúrate de que el proyecto por defecto sea MarcasAutosAPI**
   - En el dropdown **"Default project"** selecciona **MarcasAutosAPI**

3. **Crear la migración:**

   ```powershell
   Add-Migration InitialCreate
   ```

   Esto creará una carpeta **Migrations** con los archivos de migración.

### Paso 2: Aplicar la Migración a la Base de Datos

⚠️ **Importante:** Asegúrate de que PostgreSQL esté corriendo antes de ejecutar este comando.

```powershell
Update-Database
```

Este comando:
- Creará la base de datos `MarcasAutosDB` si no existe
- Creará la tabla `MarcasAutos` con todas sus columnas
- Aplicará todas las configuraciones definidas en el DbContext

### Comandos Útiles de Migraciones

**Ver el SQL que se ejecutará:**
```powershell
Script-Migration
```

**Revertir la última migración:**
```powershell
Update-Database -Migration:0
Remove-Migration
```

**Crear una nueva migración:**
```powershell
Add-Migration NombreDeLaMigracion
```

**Ver todas las migraciones aplicadas:**
```powershell
Get-Migration
```

---

## ▶️ Ejecutar la Aplicación

### Desde Visual Studio

1. **Establecer proyecto de inicio**
   - Clic derecho en **MarcasAutosAPI** (el proyecto, no la solución)
   - **Set as Startup Project**

2. **Ejecutar la aplicación**
   - Presiona **F5** (con depuración)
   - O presiona **Ctrl + F5** (sin depuración)
   - O haz clic en el botón **"Play"** verde en la barra de herramientas

3. **Acceder a Swagger**
   - El navegador se abrirá automáticamente
   - URL: `https://localhost:XXXX` o `http://localhost:XXXX`
   - Verás la interfaz de Swagger UI con todos los endpoints

### Desde la Terminal

1. **Abrir terminal en la carpeta del proyecto**
   - Clic derecho en el proyecto **MarcasAutosAPI**
   - **Open in Terminal**

2. **Ejecutar:**

   ```bash
   dotnet run
   ```

3. **Acceder a la aplicación:**
   - Abre el navegador en: `http://localhost:5000`

---

## 🐳 Ejecutar con Docker

### Requisitos
- Docker Desktop instalado y corriendo

### Paso 1: Construir y Ejecutar

1. **Abrir terminal en la carpeta de la solución** (donde está el archivo `docker-compose.yml`)

2. **Ejecutar Docker Compose:**

   ```bash
   docker-compose up --build
   ```

   Este comando:
   - Descargará la imagen de PostgreSQL
   - Construirá la imagen de la API
   - Creará y ejecutará ambos contenedores
   - Configurará la red entre ellos

3. **Acceder a la aplicación:**
   - API: `http://localhost:5000`
   - Swagger: `http://localhost:5000`

### Comandos Útiles de Docker

**Detener los contenedores:**
```bash
docker-compose down
```

**Detener y eliminar volúmenes (limpia la base de datos):**
```bash
docker-compose down -v
```

**Ver logs de los contenedores:**
```bash
docker-compose logs -f
```

**Ver logs solo de la API:**
```bash
docker-compose logs -f api
```

**Ver logs solo de PostgreSQL:**
```bash
docker-compose logs -f postgres
```

**Reconstruir solo la API:**
```bash
docker-compose up --build api
```

**Ejecutar en segundo plano (detached mode):**
```bash
docker-compose up -d
```

---

## 🧪 Pruebas Unitarias

### Ejecutar Pruebas desde Visual Studio

#### Opción 1: Test Explorer (Recomendado)

1. **Abrir Test Explorer**
   - **Test** → **Test Explorer**
   - O presiona **Ctrl + E, T**

2. **Ejecutar todas las pruebas**
   - Haz clic en el botón **"Run All Tests"** (ícono de play verde con dos flechas)
   - Verás el resultado de cada prueba: ✅ Passed o ❌ Failed

3. **Ejecutar una prueba específica**
   - Haz clic derecho en la prueba
   - **Run**

4. **Ver detalles de una prueba**
   - Haz clic en la prueba
   - En el panel inferior verás los detalles y el output

#### Opción 2: Desde el Código

1. Abre el archivo `MarcasAutosControllerTests.cs`
2. Verás iconos verdes al lado de cada método `[Fact]`
3. Haz clic en el icono para ejecutar esa prueba específica

---

### Ejecutar Pruebas desde la Terminal

1. **Abrir terminal en la carpeta de la solución**

2. **Ejecutar todas las pruebas:**

   ```bash
   dotnet test
   ```

3. **Ejecutar pruebas con detalles:**

   ```bash
   dotnet test --verbosity detailed
   ```

4. **Ejecutar solo las pruebas del proyecto de pruebas:**

   ```bash
   dotnet test MarcasAutosAPI.Tests/MarcasAutosAPI.Tests.csproj
   ```

---

### Medir Cobertura de Código

#### Opción 1: Desde Package Manager Console

```powershell
dotnet test /p:CollectCoverage=true /p:CoverageThreshold=70 /p:ThresholdType=line
```

Este comando:
- Ejecuta todas las pruebas
- Calcula la cobertura de código
- Falla si la cobertura es menor al 70%

#### Opción 2: Generar Reporte Detallado

```powershell
dotnet test --collect:"XPlat Code Coverage"
```

Los reportes se generarán en la carpeta `TestResults/`

#### Opción 3: Generar Reporte en Múltiples Formatos

```powershell
dotnet test /p:CollectCoverage=true /p:CoverageOutputFormat=cobertura /p:CoverageOutputFormat=opencover /p:CoverageOutputFormat=lcov
```

---

### Descripción de las Pruebas Implementadas

El proyecto incluye **10 pruebas unitarias** que cubren:

1. ✅ **GetMarcasAutos_ReturnsOkResult_WithListOfMarcas**
   - Verifica que el endpoint retorna un resultado OK con una lista de marcas

2. ✅ **GetMarcasAutos_ReturnsMarcasInAlphabeticalOrder**
   - Verifica que las marcas se retornan ordenadas alfabéticamente

3. ✅ **GetMarcasAutos_ReturnsCorrectData**
   - Verifica que los datos retornados tienen las propiedades correctas

4. ✅ **GetMarcaAuto_WithValidId_ReturnsOkResult**
   - Verifica que se puede obtener una marca específica por ID

5. ✅ **GetMarcaAuto_WithInvalidId_ReturnsNotFound**
   - Verifica que retorna 404 cuando el ID no existe

6. ✅ **GetMarcasAutosCount_ReturnsCorrectCount**
   - Verifica que el conteo de marcas es correcto

7. ✅ **GetMarcasAutos_WithEmptyDatabase_ReturnsEmptyList**
   - Verifica el comportamiento con base de datos vacía

8. ✅ **Constructor_WithNullContext_ThrowsArgumentNullException**
   - Verifica validación de parámetros del constructor

9. ✅ **Constructor_WithNullLogger_ThrowsArgumentNullException**
   - Verifica validación del logger en el constructor

10. ✅ **GetMarcasAutos_AllMarcasHaveUniqueIds**
    - Verifica que todas las marcas tienen IDs únicos

**Cobertura esperada:** > 70%

---

## 📊 Endpoints de la API

### Base URL
- **Local:** `http://localhost:7217/api`


---

### 1. Obtener Todas las Marcas de Autos

**Endpoint:** `GET /api/MarcasAutos`

**Descripción:** Obtiene todas las marcas de autos ordenadas alfabéticamente.

**Respuesta exitosa (200 OK):**
```json
[
  {
    "id": 1,
    "nombre": "Chevrolet",
    "paisOrigen": "Estados Unidos",
    "anioFundacion": 1911,
    "activa": true,
    "fechaCreacion": "2024-01-15T10:30:00Z"
  },
  {
    "id": 2,
    "nombre": "Ford",
    "paisOrigen": "Estados Unidos",
    "anioFundacion": 1903,
    "activa": true,
    "fechaCreacion": "2024-01-15T10:30:00Z"
  },
  {
    "id": 3,
    "nombre": "Honda",
    "paisOrigen": "Japón",
    "anioFundacion": 1948,
    "activa": true,
    "fechaCreacion": "2024-01-15T10:30:00Z"
  },
  {
    "id": 4,
    "nombre": "Toyota",
    "paisOrigen": "Japón",
    "anioFundacion": 1937,
    "activa": true,
    "fechaCreacion": "2024-01-15T10:30:00Z"
  },
  {
    "id": 5,
    "nombre": "Volkswagen",
    "paisOrigen": "Alemania",
    "anioFundacion": 1937,
    "activa": true,
    "fechaCreacion": "2024-01-15T10:30:00Z"
  }
]
```

**Probar en Swagger:**
1. Expande **GET /api/MarcasAutos**
2. Clic en **"Try it out"**
3. Clic en **"Execute"**
4. Verás la respuesta abajo

**Probar con cURL:**
```bash
curl -X GET "http://localhost:5000/api/MarcasAutos" -H "accept: application/json"
```

**Probar con PowerShell:**
```powershell
Invoke-RestMethod -Uri "http://localhost:5000/api/MarcasAutos" -Method Get
```

---

### 2. Obtener una Marca por ID

**Endpoint:** `GET /api/MarcasAutos/{id}`

**Descripción:** Obtiene una marca de auto específica por su ID.

**Parámetros:**
- `id` (path, requerido): ID de la marca de auto

**Respuesta exitosa (200 OK):**
```json
{
  "id": 1,
  "nombre": "Toyota",
  "paisOrigen": "Japón",
  "anioFundacion": 1937,
  "activa": true,
  "fechaCreacion": "2024-01-15T10:30:00Z"
}
```

**Respuesta error (404 Not Found):**
```json
"Marca de auto con ID 999 no encontrada"
```

**Probar en Swagger:**
1. Expande **GET /api/MarcasAutos/{id}**
2. Clic en **"Try it out"**
3. Ingresa un ID (ejemplo: `1`)
4. Clic en **"Execute"**

**Probar con cURL:**
```bash
curl -X GET "http://localhost:5000/api/MarcasAutos/1" -H "accept: application/json"
```

**Probar con PowerShell:**
```powershell
Invoke-RestMethod -Uri "http://localhost:5000/api/MarcasAutos/1" -Method Get
```

---

### 3. Obtener Conteo de Marcas

**Endpoint:** `GET /api/MarcasAutos/count`

**Descripción:** Obtiene el número total de marcas de autos en la base de datos.

**Respuesta exitosa (200 OK):**
```json
5
```

**Probar en Swagger:**
1. Expande **GET /api/MarcasAutos/count**
2. Clic en **"Try it out"**
3. Clic en **"Execute"**

**Probar con cURL:**
```bash
curl -X GET "http://localhost:5000/api/MarcasAutos/count" -H "accept: application/json"
```

**Probar con PowerShell:**
```powershell
Invoke-RestMethod -Uri "http://localhost:5000/api/MarcasAutos/count" -Method Get
```

---

### Códigos de Estado HTTP

| Código | Descripción |
|--------|-------------|
| 200 OK | Solicitud exitosa |
| 404 Not Found | Recurso no encontrado |
| 500 Internal Server Error | Error del servidor |

---

## 🗄️ Estructura de la Base de Datos

### Tabla: MarcasAutos

| Columna | Tipo | Restricciones | Descripción |
|---------|------|---------------|-------------|
| Id | INTEGER | PRIMARY KEY, IDENTITY | Identificador único |
| Nombre | VARCHAR(100) | NOT NULL, UNIQUE | Nombre de la marca |
| PaisOrigen | VARCHAR(100) | NOT NULL | País de origen |
| AnioFundacion | INTEGER | NOT NULL | Año de fundación |
| Activa | BOOLEAN | NOT NULL, DEFAULT TRUE | Estado de la marca |
| FechaCreacion | TIMESTAMP | NOT NULL | Fecha de creación del registro |

### Script SQL para Crear la Tabla Manualmente

Si necesitas crear la tabla manualmente en PostgreSQL:

```sql
CREATE TABLE "MarcasAutos" (
    "Id" SERIAL PRIMARY KEY,
    "Nombre" VARCHAR(100) NOT NULL UNIQUE,
    "PaisOrigen" VARCHAR(100) NOT NULL,
    "AnioFundacion" INTEGER NOT NULL,
    "Activa" BOOLEAN NOT NULL DEFAULT TRUE,
    "FechaCreacion" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);
```

### Datos de Prueba (Seed Data)

La aplicación inserta automáticamente estos datos al iniciar:

```sql
INSERT INTO "MarcasAutos" ("Nombre", "PaisOrigen", "AnioFundacion", "Activa", "FechaCreacion")
VALUES 
    ('Toyota', 'Japón', 1937, TRUE, CURRENT_TIMESTAMP),
    ('Ford', 'Estados Unidos', 1903, TRUE, CURRENT_TIMESTAMP),
    ('Volkswagen', 'Alemania', 1937, TRUE, CURRENT_TIMESTAMP),
    ('Honda', 'Japón', 1948, TRUE, CURRENT_TIMESTAMP),
    ('Chevrolet', 'Estados Unidos', 1911, TRUE, CURRENT_TIMESTAMP);
```

### Consultas Útiles

**Ver todas las marcas:**
```sql
SELECT * FROM "MarcasAutos" ORDER BY "Nombre";
```

**Contar marcas:**
```sql
SELECT COUNT(*) FROM "MarcasAutos";
```

**Buscar por país:**
```sql
SELECT * FROM "MarcasAutos" WHERE "PaisOrigen" = 'Japón';
```

**Marcas fundadas antes de 1950:**
```sql
SELECT * FROM "MarcasAutos" WHERE "AnioFundacion" < 1950;
```

---

## 🐛 Solución de Problemas

### Error: "No se puede conectar a PostgreSQL"

**Síntomas:**
- La aplicación no inicia
- Error: `Npgsql.NpgsqlException: Connection refused`

**Soluciones:**

1. **Verificar que PostgreSQL esté corriendo:**
   - Windows: Abre **Services** (services.msc) y busca "postgresql"
   - Debe estar en estado "Running"

2. **Verificar la cadena de conexión:**
   - Abre `appsettings.json`
   - Verifica que la contraseña sea correcta
   - Verifica que el puerto sea `5432`

3. **Probar conexión con pgAdmin:**
   - Abre pgAdmin 4
   - Intenta conectarte al servidor
   - Si no puedes, reinicia el servicio de PostgreSQL

---

### Error: "La tabla MarcasAutos no existe"

**Síntomas:**
- Error: `Npgsql.PostgresException: relation "MarcasAutos" does not exist`

**Soluciones:**

1. **Aplicar las migraciones:**
   ```powershell
   Update-Database
   ```

2. **Si no funciona, eliminar y recrear:**
   ```powershell
   Drop-Database
   Update-Database
   ```

3. **Verificar en pgAdmin:**
   - Abre pgAdmin 4
   - Navega a: Servers → PostgreSQL → Databases → MarcasAutosDB → Schemas → public → Tables
   - Deberías ver la tabla "MarcasAutos"

---

### Error: "Puerto 5432 ya está en uso"

**Síntomas:**
- Docker no puede iniciar PostgreSQL
- Error: `port is already allocated`

**Soluciones:**

1. **Detener PostgreSQL local:**
   - Windows: Services → postgresql → Stop

2. **Cambiar el puerto en docker-compose.yml:**
   ```yaml
   ports:
     - "5433:5432"  # Cambiar 5432 a 5433
   ```

3. **Actualizar appsettings.json:**
   ```json
   "DefaultConnection": "Host=localhost;Port=5433;..."
   ```

---

### Error: "Las pruebas unitarias fallan"

**Síntomas:**
- Pruebas fallan en Test Explorer
- Error: `System.IO.FileNotFoundException`

**Soluciones:**

1. **Limpiar y reconstruir la solución:**
   - **Build** → **Clean Solution**
   - **Build** → **Rebuild Solution**

2. **Restaurar paquetes NuGet:**
   ```powershell
   dotnet restore
   ```

3. **Verificar referencias del proyecto:**
   - Clic derecho en **MarcasAutosAPI.Tests**
   - **Edit Project File**
   - Verifica que exista:
     ```xml
     <ProjectReference Include="..\MarcasAutosAPI\MarcasAutosAPI.csproj" />
     ```

---

### Error: "Docker Compose no funciona"

**Síntomas:**
- `docker-compose up` falla
- Contenedores no inician

**Soluciones:**

1. **Verificar que Docker Desktop esté corriendo:**
   - Abre Docker Desktop
   - Debe mostrar "Docker Desktop is running"

2. **Limpiar contenedores y volúmenes:**
   ```bash
   docker-compose down -v
   docker system prune -a
   ```

3. **Reconstruir desde cero:**
   ```bash
   docker-compose up --build --force-recreate
   ```

---

### Error: "Swagger no se muestra"

**Síntomas:**
- Al ejecutar la app, no se abre Swagger
- Página en blanco o 404

**Soluciones:**

1. **Verificar que estés en modo Development:**
   - En Visual Studio: Verifica que el perfil sea "Development"
   - O establece la variable de entorno:
     ```powershell
     $env:ASPNETCORE_ENVIRONMENT="Development"
     ```

2. **Acceder manualmente a Swagger:**
   - Abre el navegador en: `http://localhost:5000`
   - O: `http://localhost:5000/swagger`

3. **Verificar Program.cs:**
   - Debe tener:
     ```csharp
     if (app.Environment.IsDevelopment())
     {
         app.UseSwagger();
         app.UseSwaggerUI();
     }
     ```

---

### Error: "Cobertura de código menor al 70%"

**Síntomas:**
- El comando de cobertura falla
- Mensaje: `The coverage result does not satisfy the specified threshold`

**Soluciones:**

1. **Ejecutar sin umbral para ver el porcentaje actual:**
   ```powershell
   dotnet test /p:CollectCoverage=true
   ```

2. **Agregar más pruebas si es necesario**

3. **Verificar que todas las pruebas pasen:**
   ```powershell
   dotnet test
   ```

---

## 📚 Recursos Adicionales

### Documentación Oficial

- **[.NET 8 Documentation](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-8)**
- **[ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/)**
- **[Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)**
- **[PostgreSQL Documentation](https://www.postgresql.org/docs/)**
- **[XUnit Documentation](https://xunit.net/)**
- **[Docker Documentation](https://docs.docker.com/)**

### Tutoriales

- **[Entity Framework Core con PostgreSQL](https://www.npgsql.org/efcore/)**
- **[Pruebas Unitarias en .NET](https://learn.microsoft.com/en-us/dotnet/core/testing/)**
- **[Docker Compose para .NET](https://learn.microsoft.com/en-us/dotnet/core/docker/build-container)**

---

## ✅ Checklist de Requisitos Cumplidos

- ✅ **Conexión a PostgreSQL** con Entity Framework Core
- ✅ **DbContext configurado** correctamente
- ✅ **Migración** que crea la tabla MarcasAutos
- ✅ **Data Seed** con 5 marcas de autos
- ✅ **Controlador MarcasAutosController** con 3 endpoints
- ✅ **Pruebas unitarias** con XUnit (10 pruebas)
- ✅ **Base de datos en memoria** para pruebas
- ✅ **Cobertura de código** superior al 70%
- ✅ **Docker Compose** con PostgreSQL y API
- ✅ **Documentación completa** con README
- ✅ **Buenas prácticas** de codificación
- ✅ **Comentarios explicativos** en el código
- ✅ **Swagger/OpenAPI** para documentación de la API

---

## 📝 Notas Finales

### Credenciales por Defecto

**PostgreSQL Local:**
- Host: `localhost`
- Puerto: `5432`
- Base de datos: `MarcasAutosDB`
- Usuario: `postgres`
- Contraseña: `postgres123` (cambiar según tu instalación)

**PostgreSQL Docker:**
- Host: `postgres` (dentro de Docker) o `localhost` (desde el host)
- Puerto: `5432`
- Base de datos: `MarcasAutosDB`
- Usuario: `postgres`
- Contraseña: `postgres123`

### Estructura del Proyecto

```
MarcasAutosAPI/
├── MarcasAutosAPI/                    # Proyecto principal API
│   ├── Controllers/
│   │   └── MarcasAutosController.cs
│   ├── Data/
│   │   ├── ApplicationDbContext.cs
│   │   └── DbSeeder.cs
│   ├── Models/
│   │   └── MarcaAuto.cs
│   ├── Migrations/
│   ├── Properties/
│   ├── appsettings.json
│   ├── appsettings.Development.json
│   ├── Program.cs
│   ├── Dockerfile
│   └── MarcasAutosAPI.csproj
├── MarcasAutosAPI.Tests/              # Proyecto de pruebas
│   ├── Controllers/
│   │   └── MarcasAutosControllerTests.cs
│   └── MarcasAutosAPI.Tests.csproj
├── docker-compose.yml
├── .dockerignore
└── README.md
```

---

## 👨‍💻 Autor

Desarrollado como Jorge Soes Centeno Borge

**Tecnologías:** .NET 8, ASP.NET Core, Entity Framework Core, PostgreSQL, XUnit, Docker


## 🆘 Soporte

Si encuentras algún problema o tienes preguntas:

1. Revisa la sección **[Solución de Problemas](#-solución-de-problemas)**
2. Verifica que todos los requisitos previos estén instalados
3. Asegúrate de que PostgreSQL esté corriendo
4. Verifica que todas las dependencias estén instaladas correctamente

---

**¡Gracias por revisar este proyecto! 🚀**
