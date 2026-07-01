# CircuitoMX App Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Build the CircuitoMX app for the 2nd-parcial Desarrollo Web Integral exam — an ASP.NET Core 10 Web API (SQL Server via Docker) plus an Angular 22 frontend that lists and filters tech-accessory products.

**Architecture:** Two independent projects in one repo — `backend/CircuitoMX.Api` (ASP.NET Core Web API with Controllers, EF Core Code-First against SQL Server) and `frontend/circuitomx-web` (Angular standalone app with Bootstrap 5). The Angular app consumes the API over HTTP/CORS; there is no shared code between them.

**Tech Stack:** .NET 10 SDK, ASP.NET Core Web API (Controllers), EF Core 10 (SqlServer provider), SQL Server 2022 in Docker, Swashbuckle (Swagger UI), Angular 22 (standalone components, 2025 file-naming style, **zoneless** — see amendment below), Bootstrap 5, RxJS/HttpClient.

> **Amendment (found during Task 12 execution):** `ng new` on this Angular 22 CLI does not add a `zone.js` polyfill by default — the workspace is zoneless out of the box. Adding `zone.js` + `provideZoneChangeDetection()` back was tried and did **not** reliably trigger change detection after async `HttpClient` subscribe callbacks in this esbuild/Vite dev-server setup. The working, verified fix is to keep the workspace zoneless (`provideZonelessChangeDetection()` in `app.config.ts`) and hold any state populated from an async subscribe in an Angular `signal()` instead of a plain field — signals reliably schedule change detection independent of zone.js. Every remaining task below that assigns component state inside `.subscribe(...)` uses a signal for that state; read/write it as `mySignal()` / `mySignal.set(...)` in code and `mySignal()` in templates.

## Global Constraints

- Backend uses Controllers, not Minimal APIs (`dotnet new webapi --use-controllers`), target `net10.0`.
- Frontend uses Angular CLI defaults: standalone components, 2025 file-naming style (`foo.ts`/`foo.html`/`foo.css`, class `Foo` — no `Component` suffix). No `--zoneless` flag was passed to `ng new`, but the resulting workspace is zoneless anyway (no `zone.js` polyfill) — see the amendment above. Async-loaded component state must use `signal()`.
- No automated testing (unit or e2e) — explicitly out of scope per project decision. Every task is verified manually (curl, Swagger UI, or the browser) instead of with a test suite.
- Images are online URLs only — no file upload handling.
- No authentication/authorization and no frontend admin UI — the API's write endpoints (POST/PUT/DELETE) are verified manually via Swagger only.
- Company/product names must stay unique to this project: **CircuitoMX**, tech accessories (Audio, Cómputo, Gaming, Wearables categories).
- SQL Server runs in Docker via `docker-compose.yml` at the repo root; connection string lives in `backend/CircuitoMX.Api/appsettings.Development.json`.
- Spec reference: `docs/superpowers/specs/2026-06-30-circuitomx-design.md`.

---

## Part 1 — Backend (`backend/CircuitoMX.Api`)

### Task 1: Scaffold the ASP.NET Core Web API project

**Files:**
- Create: `backend/CircuitoMX.Api/CircuitoMX.Api.csproj`
- Create: `backend/CircuitoMX.Api/Program.cs`
- Create: `backend/CircuitoMX.Api/appsettings.json`
- Create: `backend/CircuitoMX.Api/appsettings.Development.json`
- Create (repo root): `.gitignore`

**Interfaces:**
- Produces: a running ASP.NET Core Web API project with Controllers enabled, listening on the default Kestrel dev URLs, that later tasks add packages/files to.

- [ ] **Step 1: Scaffold the project**

```bash
mkdir -p backend
cd backend
dotnet new webapi -n CircuitoMX.Api --use-controllers -o CircuitoMX.Api
```

- [ ] **Step 2: Add a root `.gitignore` for .NET + Angular + Docker artifacts**

Create `/home/devojeda/dev/projects/examen-2do-parcial/.gitignore`:

```gitignore
# .NET
backend/**/bin/
backend/**/obj/

# Angular / Node
frontend/**/node_modules/
frontend/**/dist/
frontend/**/.angular/

# Editors / OS
.vs/
.vscode/
*.user
.DS_Store
```

- [ ] **Step 3: Add Swagger UI support (Swashbuckle)**

```bash
cd backend/CircuitoMX.Api
dotnet add package Swashbuckle.AspNetCore
```

- [ ] **Step 4: Update `Program.cs` to wire up Swagger UI**

Replace the contents of `backend/CircuitoMX.Api/Program.cs` with:

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
```

- [ ] **Step 5: Verify the project builds and Swagger UI loads**

```bash
cd backend/CircuitoMX.Api
dotnet run
```

Expected: console shows `Now listening on: http://localhost:5xxx`. Open `http://localhost:5xxx/swagger` in a browser — expect the empty Swagger UI page (no endpoints yet, since no controllers exist). Stop the server with Ctrl+C.

- [ ] **Step 6: Commit**

```bash
cd /home/devojeda/dev/projects/examen-2do-parcial
git add .gitignore backend/
git commit -m "feat(backend): scaffold ASP.NET Core Web API project with Swagger UI"
```

---

### Task 2: SQL Server in Docker

**Files:**
- Create (repo root): `docker-compose.yml`
- Modify: `backend/CircuitoMX.Api/appsettings.Development.json`

**Interfaces:**
- Produces: a running SQL Server container reachable at `localhost,1433` with a known SA password, and a `DefaultConnection` connection string in `appsettings.Development.json` that later tasks (EF Core, migrations) rely on.

- [ ] **Step 1: Create `docker-compose.yml` at the repo root**

```yaml
services:
  sqlserver:
    image: mcr.microsoft.com/mssql/server:2022-latest
    container_name: circuitomx-sqlserver
    environment:
      ACCEPT_EULA: "Y"
      MSSQL_SA_PASSWORD: "CircuitoMX#2026"
      MSSQL_PID: "Developer"
    ports:
      - "1433:1433"
    volumes:
      - circuitomx-sqldata:/var/opt/mssql

volumes:
  circuitomx-sqldata:
```

- [ ] **Step 2: Start the container**

```bash
cd /home/devojeda/dev/projects/examen-2do-parcial
docker compose up -d
```

Expected: `docker compose ps` shows `circuitomx-sqlserver` with state `Up` (wait ~15-20s for SQL Server to finish initializing on first start).

- [ ] **Step 3: Verify SQL Server accepts connections**

```bash
docker exec -it circuitomx-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'CircuitoMX#2026' -C -Q "SELECT 1 AS ok"
```

Expected output includes a row with `ok = 1`. If `mssql-tools18` isn't found, retry with `/opt/mssql-tools/bin/sqlcmd` (older image layout) — either confirms the server is reachable.

- [ ] **Step 4: Add the connection string to `appsettings.Development.json`**

Replace the contents of `backend/CircuitoMX.Api/appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=CircuitoMXDb;User Id=sa;Password=CircuitoMX#2026;TrustServerCertificate=True;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

- [ ] **Step 5: Commit**

```bash
cd /home/devojeda/dev/projects/examen-2do-parcial
git add docker-compose.yml backend/CircuitoMX.Api/appsettings.Development.json
git commit -m "feat(backend): add SQL Server Docker container and dev connection string"
```

---

### Task 3: EF Core models and DbContext

**Files:**
- Create: `backend/CircuitoMX.Api/Models/Category.cs`
- Create: `backend/CircuitoMX.Api/Models/Product.cs`
- Create: `backend/CircuitoMX.Api/Data/CircuitoMXDbContext.cs`
- Modify: `backend/CircuitoMX.Api/Program.cs`
- Modify: `backend/CircuitoMX.Api/CircuitoMX.Api.csproj` (via `dotnet add package`)

**Interfaces:**
- Consumes: `DefaultConnection` connection string from Task 2's `appsettings.Development.json`.
- Produces: `Category` and `Product` classes (in `CircuitoMX.Api.Models`) and `CircuitoMXDbContext` (in `CircuitoMX.Api.Data`) with `DbSet<Category> Categories` and `DbSet<Product> Products`, registered in DI — consumed by Task 4 (seed data/migrations) and Tasks 6-7 (controllers).

- [ ] **Step 1: Add EF Core packages**

```bash
cd backend/CircuitoMX.Api
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Design
```

- [ ] **Step 2: Create `Models/Category.cs`**

```csharp
namespace CircuitoMX.Api.Models;

public class Category
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
```

- [ ] **Step 3: Create `Models/Product.cs`**

```csharp
namespace CircuitoMX.Api.Models;

public class Product
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public required string ImageUrl { get; set; }
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
}
```

- [ ] **Step 4: Create `Data/CircuitoMXDbContext.cs`**

```csharp
using CircuitoMX.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CircuitoMX.Api.Data;

public class CircuitoMXDbContext(DbContextOptions<CircuitoMXDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Product>()
            .Property(p => p.Price)
            .HasPrecision(10, 2);
    }
}
```

- [ ] **Step 5: Register the DbContext in `Program.cs`**

In `backend/CircuitoMX.Api/Program.cs`, add the using and the DI registration:

```csharp
using CircuitoMX.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<CircuitoMXDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
```

- [ ] **Step 6: Verify the project builds**

```bash
cd backend/CircuitoMX.Api
dotnet build
```

Expected: `Build succeeded. 0 Error(s)`.

- [ ] **Step 7: Commit**

```bash
cd /home/devojeda/dev/projects/examen-2do-parcial
git add backend/
git commit -m "feat(backend): add Category/Product models and EF Core DbContext"
```

---

### Task 4: Seed data and initial migration

**Files:**
- Create: `backend/CircuitoMX.Api/Data/CircuitoMXSeedData.cs`
- Modify: `backend/CircuitoMX.Api/Data/CircuitoMXDbContext.cs`
- Create (generated): `backend/CircuitoMX.Api/Migrations/*`

**Interfaces:**
- Consumes: `Category`/`Product` from Task 3, `CircuitoMXDbContext.OnModelCreating`.
- Produces: a `CircuitoMXDb` database on the Dockerized SQL Server with 4 categories and 16 products, ready for Tasks 6-7's controllers to query.

- [ ] **Step 1: Create `Data/CircuitoMXSeedData.cs`**

```csharp
using CircuitoMX.Api.Models;

namespace CircuitoMX.Api.Data;

public static class CircuitoMXSeedData
{
    public static readonly Category[] Categories =
    [
        new() { Id = 1, Name = "Audio" },
        new() { Id = 2, Name = "Cómputo" },
        new() { Id = 3, Name = "Gaming" },
        new() { Id = 4, Name = "Wearables" }
    ];

    public static readonly Product[] Products =
    [
        new() { Id = 1, Name = "Audífonos Inalámbricos NovaBeat X2", Description = "Audífonos inalámbricos con cancelación de ruido activa y 30 horas de batería.", Price = 899.00m, ImageUrl = "https://picsum.photos/seed/circuitomx-1/600/400", CategoryId = 1 },
        new() { Id = 2, Name = "Bocina Portátil PulseWave Mini", Description = "Bocina Bluetooth resistente al agua (IPX6) con 12 horas de batería.", Price = 549.00m, ImageUrl = "https://picsum.photos/seed/circuitomx-2/600/400", CategoryId = 1 },
        new() { Id = 3, Name = "Micrófono USB StreamCast Pro", Description = "Micrófono de condensador USB con soporte antivibración incluido.", Price = 1299.00m, ImageUrl = "https://picsum.photos/seed/circuitomx-3/600/400", CategoryId = 1 },
        new() { Id = 4, Name = "Audífonos Gamer SonicPulse GX", Description = "Audífonos con sonido envolvente 7.1 y micrófono retráctil.", Price = 749.00m, ImageUrl = "https://picsum.photos/seed/circuitomx-4/600/400", CategoryId = 1 },
        new() { Id = 5, Name = "Mouse Inalámbrico OrbitLite M1", Description = "Mouse ergonómico de 2.4GHz con sensor óptico de 1600 DPI.", Price = 399.00m, ImageUrl = "https://picsum.photos/seed/circuitomx-5/600/400", CategoryId = 2 },
        new() { Id = 6, Name = "Teclado Mecánico KeyForge TKL", Description = "Teclado mecánico tamaño TKL con switches rojos e iluminación RGB.", Price = 1099.00m, ImageUrl = "https://picsum.photos/seed/circuitomx-6/600/400", CategoryId = 2 },
        new() { Id = 7, Name = "Hub USB-C ConnectAll 7-en-1", Description = "Hub USB-C con HDMI, lector de tarjetas y 3 puertos USB 3.0.", Price = 649.00m, ImageUrl = "https://picsum.photos/seed/circuitomx-7/600/400", CategoryId = 2 },
        new() { Id = 8, Name = "Base Enfriadora CoolBase Slim", Description = "Base enfriadora para laptop con dos ventiladores silenciosos.", Price = 499.00m, ImageUrl = "https://picsum.photos/seed/circuitomx-8/600/400", CategoryId = 2 },
        new() { Id = 9, Name = "Control Inalámbrico GameGrip Pro", Description = "Control inalámbrico compatible con PC y consolas, doble vibración.", Price = 899.00m, ImageUrl = "https://picsum.photos/seed/circuitomx-9/600/400", CategoryId = 3 },
        new() { Id = 10, Name = "Mousepad XL ArenaGlow RGB", Description = "Mousepad extendido con iluminación RGB perimetral.", Price = 349.00m, ImageUrl = "https://picsum.photos/seed/circuitomx-10/600/400", CategoryId = 3 },
        new() { Id = 11, Name = "Soporte para Audífonos StandUp Neo", Description = "Soporte de escritorio con base antideslizante y puerto USB.", Price = 249.00m, ImageUrl = "https://picsum.photos/seed/circuitomx-11/600/400", CategoryId = 3 },
        new() { Id = 12, Name = "Volante para Carreras TurboWheel Lite", Description = "Volante con force feedback y pedales para juegos de carreras.", Price = 1899.00m, ImageUrl = "https://picsum.photos/seed/circuitomx-12/600/400", CategoryId = 3 },
        new() { Id = 13, Name = "Smartband FitPulse Band 2", Description = "Banda inteligente con monitor de ritmo cardiaco y notificaciones.", Price = 699.00m, ImageUrl = "https://picsum.photos/seed/circuitomx-13/600/400", CategoryId = 4 },
        new() { Id = 14, Name = "Reloj Inteligente ChronoFit Active", Description = "Smartwatch con GPS, resistencia al agua y 7 días de batería.", Price = 1599.00m, ImageUrl = "https://picsum.photos/seed/circuitomx-14/600/400", CategoryId = 4 },
        new() { Id = 15, Name = "Audífonos de Hueso BoneSound Run", Description = "Audífonos de conducción ósea para correr, no bloquean el oído.", Price = 999.00m, ImageUrl = "https://picsum.photos/seed/circuitomx-15/600/400", CategoryId = 4 },
        new() { Id = 16, Name = "Anillo Inteligente PulseRing Mini", Description = "Anillo inteligente con seguimiento de sueño y actividad.", Price = 2199.00m, ImageUrl = "https://picsum.photos/seed/circuitomx-16/600/400", CategoryId = 4 }
    ];
}
```

- [ ] **Step 2: Wire the seed data into `OnModelCreating`**

In `backend/CircuitoMX.Api/Data/CircuitoMXDbContext.cs`, add at the end of `OnModelCreating` (after the existing `Price` precision call):

```csharp
        modelBuilder.Entity<Category>().HasData(CircuitoMXSeedData.Categories);
        modelBuilder.Entity<Product>().HasData(CircuitoMXSeedData.Products);
```

- [ ] **Step 3: Create the initial migration**

```bash
cd backend/CircuitoMX.Api
dotnet ef migrations add InitialCreate
```

Expected: `Migrations/` folder created with `InitialCreate` and `CircuitoMXDbContextModelSnapshot.cs` files, no errors.

- [ ] **Step 4: Apply the migration to the Dockerized database**

```bash
dotnet ef database update
```

Expected: console ends with `Done.`

- [ ] **Step 5: Verify the seed data landed in SQL Server**

```bash
docker exec -it circuitomx-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'CircuitoMX#2026' -C -d CircuitoMXDb -Q "SELECT COUNT(*) AS CategoryCount FROM Categories; SELECT COUNT(*) AS ProductCount FROM Products;"
```

Expected: `CategoryCount = 4` and `ProductCount = 16`.

- [ ] **Step 6: Commit**

```bash
cd /home/devojeda/dev/projects/examen-2do-parcial
git add backend/
git commit -m "feat(backend): seed categories/products and add initial EF Core migration"
```

---

### Task 5: DTOs

**Files:**
- Create: `backend/CircuitoMX.Api/DTOs/CategoryDto.cs`
- Create: `backend/CircuitoMX.Api/DTOs/ProductDto.cs`

**Interfaces:**
- Consumes: `Category`/`Product` entities from Task 3.
- Produces: `CategoryDto`, `CategoryCreateUpdateDto`, `ProductDto`, `ProductCreateUpdateDto` records — consumed by Task 6 (`CategoriesController`) and Task 7 (`ProductsController`).

- [ ] **Step 1: Create `DTOs/CategoryDto.cs`**

```csharp
using System.ComponentModel.DataAnnotations;

namespace CircuitoMX.Api.DTOs;

public record CategoryDto(int Id, string Name);

public record CategoryCreateUpdateDto(
    [Required, MaxLength(100)] string Name
);
```

- [ ] **Step 2: Create `DTOs/ProductDto.cs`**

```csharp
using System.ComponentModel.DataAnnotations;

namespace CircuitoMX.Api.DTOs;

public record ProductDto(
    int Id,
    string Name,
    string? Description,
    decimal Price,
    string ImageUrl,
    int CategoryId,
    string CategoryName
);

public record ProductCreateUpdateDto(
    [Required, MaxLength(150)] string Name,
    [MaxLength(1000)] string? Description,
    [Range(0.01, 999999)] decimal Price,
    [Required] string ImageUrl,
    [Required] int CategoryId
);
```

- [ ] **Step 3: Verify the project builds**

```bash
cd backend/CircuitoMX.Api
dotnet build
```

Expected: `Build succeeded. 0 Error(s)`.

- [ ] **Step 4: Commit**

```bash
cd /home/devojeda/dev/projects/examen-2do-parcial
git add backend/
git commit -m "feat(backend): add Category and Product DTOs with validation"
```

---

### Task 6: CategoriesController

**Files:**
- Create: `backend/CircuitoMX.Api/Controllers/CategoriesController.cs`

**Interfaces:**
- Consumes: `CircuitoMXDbContext` (Task 3), `CategoryDto`/`CategoryCreateUpdateDto` (Task 5).
- Produces: `GET/POST/PUT/DELETE /api/categories` endpoints — consumed by the frontend's `CategoryService` (Task 11) for `GET`, and manually via Swagger for `POST/PUT/DELETE`.

- [ ] **Step 1: Create `Controllers/CategoriesController.cs`**

```csharp
using CircuitoMX.Api.Data;
using CircuitoMX.Api.DTOs;
using CircuitoMX.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CircuitoMX.Api.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController(CircuitoMXDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoryDto>>> GetAll()
    {
        var categories = await db.Categories
            .Select(c => new CategoryDto(c.Id, c.Name))
            .ToListAsync();
        return Ok(categories);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoryDto>> GetById(int id)
    {
        var category = await db.Categories.FindAsync(id);
        if (category is null) return NotFound();
        return Ok(new CategoryDto(category.Id, category.Name));
    }

    [HttpPost]
    public async Task<ActionResult<CategoryDto>> Create(CategoryCreateUpdateDto dto)
    {
        var category = new Category { Name = dto.Name };
        db.Categories.Add(category);
        await db.SaveChangesAsync();
        var result = new CategoryDto(category.Id, category.Name);
        return CreatedAtAction(nameof(GetById), new { id = category.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, CategoryCreateUpdateDto dto)
    {
        var category = await db.Categories.FindAsync(id);
        if (category is null) return NotFound();
        category.Name = dto.Name;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await db.Categories.FindAsync(id);
        if (category is null) return NotFound();
        db.Categories.Remove(category);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
```

- [ ] **Step 2: Run the API and verify via curl**

```bash
cd backend/CircuitoMX.Api
dotnet run &
sleep 3
curl -s http://localhost:5xxx/api/categories | head -c 300
```

(Replace `5xxx` with the HTTP port printed by `dotnet run`.) Expected: a JSON array with 4 categories (`Audio`, `Cómputo`, `Gaming`, `Wearables`).

- [ ] **Step 3: Verify a 404 for a missing category**

```bash
curl -s -o /dev/null -w "%{http_code}\n" http://localhost:5xxx/api/categories/999
```

Expected: `404`. Stop the server (`kill %1` or Ctrl+C if run in foreground).

- [ ] **Step 4: Commit**

```bash
cd /home/devojeda/dev/projects/examen-2do-parcial
git add backend/
git commit -m "feat(backend): add CategoriesController CRUD endpoints"
```

---

### Task 7: ProductsController with search and category filter

**Files:**
- Create: `backend/CircuitoMX.Api/Controllers/ProductsController.cs`

**Interfaces:**
- Consumes: `CircuitoMXDbContext` (Task 3), `ProductDto`/`ProductCreateUpdateDto` (Task 5).
- Produces: `GET/POST/PUT/DELETE /api/products` with `GET /api/products?search=&categoryId=` — consumed by the frontend's `ProductService` (Task 11).

- [ ] **Step 1: Create `Controllers/ProductsController.cs`**

```csharp
using CircuitoMX.Api.Data;
using CircuitoMX.Api.DTOs;
using CircuitoMX.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CircuitoMX.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController(CircuitoMXDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll([FromQuery] string? search, [FromQuery] int? categoryId)
    {
        var query = db.Products.Include(p => p.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Name.Contains(search));

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);

        var products = await query
            .Select(p => new ProductDto(p.Id, p.Name, p.Description, p.Price, p.ImageUrl, p.CategoryId, p.Category!.Name))
            .ToListAsync();

        return Ok(products);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> GetById(int id)
    {
        var product = await db.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);
        if (product is null) return NotFound();
        return Ok(new ProductDto(product.Id, product.Name, product.Description, product.Price, product.ImageUrl, product.CategoryId, product.Category!.Name));
    }

    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create(ProductCreateUpdateDto dto)
    {
        var categoryExists = await db.Categories.AnyAsync(c => c.Id == dto.CategoryId);
        if (!categoryExists) return BadRequest($"CategoryId {dto.CategoryId} no existe.");

        var product = new Product
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            ImageUrl = dto.ImageUrl,
            CategoryId = dto.CategoryId
        };
        db.Products.Add(product);
        await db.SaveChangesAsync();

        var category = await db.Categories.FindAsync(dto.CategoryId);
        var result = new ProductDto(product.Id, product.Name, product.Description, product.Price, product.ImageUrl, product.CategoryId, category!.Name);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ProductCreateUpdateDto dto)
    {
        var product = await db.Products.FindAsync(id);
        if (product is null) return NotFound();

        var categoryExists = await db.Categories.AnyAsync(c => c.Id == dto.CategoryId);
        if (!categoryExists) return BadRequest($"CategoryId {dto.CategoryId} no existe.");

        product.Name = dto.Name;
        product.Description = dto.Description;
        product.Price = dto.Price;
        product.ImageUrl = dto.ImageUrl;
        product.CategoryId = dto.CategoryId;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await db.Products.FindAsync(id);
        if (product is null) return NotFound();
        db.Products.Remove(product);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
```

- [ ] **Step 2: Run the API and verify the full list**

```bash
cd backend/CircuitoMX.Api
dotnet run &
sleep 3
curl -s http://localhost:5xxx/api/products | python3 -c "import json,sys; print(len(json.load(sys.stdin)))"
```

Expected: `16`.

- [ ] **Step 3: Verify the search filter**

```bash
curl -s "http://localhost:5xxx/api/products?search=teclado" | python3 -c "import json,sys; data=json.load(sys.stdin); print([p['name'] for p in data])"
```

Expected: a list containing only `"Teclado Mecánico KeyForge TKL"`.

- [ ] **Step 4: Verify the category filter**

```bash
curl -s "http://localhost:5xxx/api/products?categoryId=3" | python3 -c "import json,sys; data=json.load(sys.stdin); print(len(data), [p['categoryName'] for p in data])"
```

Expected: `4 ['Gaming', 'Gaming', 'Gaming', 'Gaming']`. Stop the server.

- [ ] **Step 5: Commit**

```bash
cd /home/devojeda/dev/projects/examen-2do-parcial
git add backend/
git commit -m "feat(backend): add ProductsController with search and category filter"
```

---

### Task 8: CORS for the Angular dev server

**Files:**
- Modify: `backend/CircuitoMX.Api/Program.cs`

**Interfaces:**
- Produces: a `CORS` policy named `AngularDev` allowing `http://localhost:4200` — required for Task 12+ (frontend) to call the API from the browser.

- [ ] **Step 1: Register and apply the CORS policy in `Program.cs`**

Update `backend/CircuitoMX.Api/Program.cs` to the final version:

```csharp
using CircuitoMX.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<CircuitoMXDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularDev", policy =>
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AngularDev");
app.UseAuthorization();
app.MapControllers();

app.Run();
```

- [ ] **Step 2: Verify the CORS header is present**

```bash
cd backend/CircuitoMX.Api
dotnet run &
sleep 3
curl -s -i -H "Origin: http://localhost:4200" http://localhost:5xxx/api/categories | grep -i "access-control-allow-origin"
```

Expected: `Access-Control-Allow-Origin: http://localhost:4200`.

- [ ] **Step 3: Verify automatic 400 validation for a bad payload**

```bash
curl -s -o /dev/null -w "%{http_code}\n" -X POST http://localhost:5xxx/api/categories -H "Content-Type: application/json" -d '{}'
```

Expected: `400` (the `[ApiController]` attribute auto-validates the required `Name` field via `CategoryCreateUpdateDto`). Stop the server.

- [ ] **Step 4: Commit**

```bash
cd /home/devojeda/dev/projects/examen-2do-parcial
git add backend/
git commit -m "feat(backend): enable CORS for the Angular dev server"
```

Backend is complete. Keep the API running (`dotnet run` in `backend/CircuitoMX.Api`) for the frontend tasks below — several of them verify against the live API.

---

## Part 2 — Frontend (`frontend/circuitomx-web`)

### Task 9: Scaffold the Angular workspace with Bootstrap 5

**Files:**
- Create: `frontend/circuitomx-web/` (full Angular CLI workspace)
- Modify: `frontend/circuitomx-web/angular.json`
- Modify: `frontend/circuitomx-web/package.json` (via `npm install bootstrap`)

**Interfaces:**
- Produces: a runnable Angular 22 standalone workspace with routing enabled and Bootstrap 5 CSS loaded globally, at `frontend/circuitomx-web`.

- [ ] **Step 1: Scaffold the workspace**

```bash
mkdir -p /home/devojeda/dev/projects/examen-2do-parcial/frontend
cd /home/devojeda/dev/projects/examen-2do-parcial/frontend
ng new circuitomx-web --routing --style=css --skip-git --skip-tests --defaults
```

- [ ] **Step 2: Install Bootstrap 5**

```bash
cd circuitomx-web
npm install bootstrap
```

- [ ] **Step 3: Register Bootstrap's CSS in `angular.json`**

In `frontend/circuitomx-web/angular.json`, find the `"styles"` array (under `architect.build.options`) and change it from:

```json
            "styles": [
              "src/styles.css"
            ]
```

to:

```json
            "styles": [
              "node_modules/bootstrap/dist/css/bootstrap.min.css",
              "src/styles.css"
            ]
```

- [ ] **Step 4: Verify the app runs with Bootstrap loaded**

```bash
cd /home/devojeda/dev/projects/examen-2do-parcial/frontend/circuitomx-web
npx ng serve
```

Expected: console prints `Application bundle generation complete` and a local URL (`http://localhost:4200/`). Open it in a browser — expect the default Angular welcome page rendered with Bootstrap's font/base styles active (inspect any element and confirm Bootstrap's CSS rules appear in devtools). Stop the server with Ctrl+C.

- [ ] **Step 5: Commit**

```bash
cd /home/devojeda/dev/projects/examen-2do-parcial
git add frontend/
git commit -m "feat(frontend): scaffold Angular workspace with Bootstrap 5"
```

---

### Task 10: Routes, layout shell (Cabecera/Footer), and placeholder pages

**Files:**
- Create: `frontend/circuitomx-web/src/app/layout/cabecera/cabecera.ts` (+ `.html`, `.css`)
- Create: `frontend/circuitomx-web/src/app/layout/footer/footer.ts` (+ `.html`, `.css`)
- Create: `frontend/circuitomx-web/src/app/features/inicio/inicio.ts` (+ `.html`, `.css`)
- Create: `frontend/circuitomx-web/src/app/features/productos/listado-productos/listado-productos.ts` (+ `.html`, `.css`)
- Create: `frontend/circuitomx-web/src/app/features/productos/detalle-producto/detalle-producto.ts` (+ `.html`, `.css`)
- Create: `frontend/circuitomx-web/src/app/features/contacto/contacto.ts` (+ `.html`, `.css`)
- Modify: `frontend/circuitomx-web/src/app/app.routes.ts`
- Modify: `frontend/circuitomx-web/src/app/app.ts`
- Modify: `frontend/circuitomx-web/src/app/app.html`

**Interfaces:**
- Produces: the route table (`/`, `/productos`, `/productos/:id`, `/contacto`) and the `Cabecera`/`Footer` shell components used by every page. `Inicio`, `ListadoProductos`, `DetalleProducto`, `Contacto` are created here as empty shells and filled in by Tasks 12, 13/14, 15, 16.

- [ ] **Step 1: Generate the layout and feature components**

```bash
cd /home/devojeda/dev/projects/examen-2do-parcial/frontend/circuitomx-web
npx ng generate component layout/cabecera --skip-tests
npx ng generate component layout/footer --skip-tests
npx ng generate component features/inicio --skip-tests
npx ng generate component features/productos/listado-productos --skip-tests
npx ng generate component features/productos/detalle-producto --skip-tests
npx ng generate component features/contacto --skip-tests
```

- [ ] **Step 2: Write `Cabecera` (`src/app/layout/cabecera/cabecera.ts`)**

```typescript
import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';

@Component({
  selector: 'app-cabecera',
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './cabecera.html',
  styleUrl: './cabecera.css'
})
export class Cabecera {}
```

`src/app/layout/cabecera/cabecera.html`:

```html
<nav class="navbar navbar-expand navbar-dark bg-dark px-3">
  <a class="navbar-brand" routerLink="/">CircuitoMX</a>
  <div class="navbar-nav">
    <a class="nav-link" routerLink="/" routerLinkActive="active" [routerLinkActiveOptions]="{ exact: true }">Inicio</a>
    <a class="nav-link" routerLink="/productos" routerLinkActive="active">Productos</a>
    <a class="nav-link" routerLink="/contacto" routerLinkActive="active">Contacto</a>
  </div>
</nav>
```

- [ ] **Step 3: Write `Footer` (`src/app/layout/footer/footer.ts`)**

```typescript
import { Component } from '@angular/core';

@Component({
  selector: 'app-footer',
  imports: [],
  templateUrl: './footer.html',
  styleUrl: './footer.css'
})
export class Footer {}
```

`src/app/layout/footer/footer.html`:

```html
<footer class="bg-light text-center text-muted py-3 mt-5 border-top">
  <p class="mb-0">CircuitoMX &mdash; contacto&#64;circuitomx.com &mdash; 477 000 00 00</p>
</footer>
```

- [ ] **Step 4: Leave the 4 feature components as the CLI-generated placeholders for now** (they already exist from Step 1 with `<p>... works!</p>` templates — Tasks 12, 14, 15, 16 replace their contents).

- [ ] **Step 5: Wire the routes in `src/app/app.routes.ts`**

```typescript
import { Routes } from '@angular/router';
import { Inicio } from './features/inicio/inicio';
import { ListadoProductos } from './features/productos/listado-productos/listado-productos';
import { DetalleProducto } from './features/productos/detalle-producto/detalle-producto';
import { Contacto } from './features/contacto/contacto';

export const routes: Routes = [
  { path: '', component: Inicio },
  { path: 'productos', component: ListadoProductos },
  { path: 'productos/:id', component: DetalleProducto },
  { path: 'contacto', component: Contacto },
  { path: '**', redirectTo: '' }
];
```

- [ ] **Step 6: Wire the app shell in `src/app/app.ts`**

```typescript
import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Cabecera } from './layout/cabecera/cabecera';
import { Footer } from './layout/footer/footer';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, Cabecera, Footer],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {}
```

`src/app/app.html`:

```html
<app-cabecera></app-cabecera>
<main class="container py-4">
  <router-outlet></router-outlet>
</main>
<app-footer></app-footer>
```

- [ ] **Step 7: Verify routing works end-to-end in the browser**

```bash
cd /home/devojeda/dev/projects/examen-2do-parcial/frontend/circuitomx-web
npx ng serve
```

Open `http://localhost:4200/`. Expect: navbar with "CircuitoMX", "Inicio", "Productos", "Contacto"; clicking each link navigates to `/`, `/productos`, `/contacto` and swaps the placeholder text in the middle; manually visiting `http://localhost:4200/productos/5` renders the `DetalleProducto` placeholder (dynamic route); visiting `http://localhost:4200/algo-invalido` redirects to `/`. Stop the server.

- [ ] **Step 8: Commit**

```bash
cd /home/devojeda/dev/projects/examen-2do-parcial
git add frontend/
git commit -m "feat(frontend): add routes, Cabecera/Footer shell, and placeholder pages"
```

---

### Task 11: Models, environment config, and API services

**Files:**
- Create: `frontend/circuitomx-web/src/app/core/models/category.model.ts`
- Create: `frontend/circuitomx-web/src/app/core/models/product.model.ts`
- Create: `frontend/circuitomx-web/src/app/core/services/category.service.ts`
- Create: `frontend/circuitomx-web/src/app/core/services/product.service.ts`
- Create: `frontend/circuitomx-web/src/app/core/interceptors/error.interceptor.ts`
- Modify: `frontend/circuitomx-web/src/environments/environment.ts` (generated in Step 1)
- Modify: `frontend/circuitomx-web/src/environments/environment.development.ts` (generated in Step 1)
- Modify: `frontend/circuitomx-web/src/app/app.config.ts`

**Interfaces:**
- Consumes: `GET /api/categories`, `GET /api/products` (Tasks 6-7).
- Produces: `Category`, `Product` interfaces; `CategoryService.getAll()`, `ProductService.getAll(search?, categoryId?)`, `ProductService.getById(id)` — consumed by Tasks 12, 14, 15.

- [ ] **Step 1: Generate environment files**

```bash
cd /home/devojeda/dev/projects/examen-2do-parcial/frontend/circuitomx-web
npx ng generate environments
```

- [ ] **Step 2: Set the API URL in both environment files**

`src/environments/environment.ts`:

```typescript
export const environment = {
  apiUrl: 'http://localhost:5xxx/api'
};
```

`src/environments/environment.development.ts`:

```typescript
export const environment = {
  apiUrl: 'http://localhost:5xxx/api'
};
```

(Replace `5xxx` with the actual HTTP port the backend prints from `dotnet run`, e.g. `http://localhost:5080/api`.)

- [ ] **Step 3: Create `src/app/core/models/category.model.ts`**

```typescript
export interface Category {
  id: number;
  name: string;
}
```

- [ ] **Step 4: Create `src/app/core/models/product.model.ts`**

```typescript
export interface Product {
  id: number;
  name: string;
  description: string | null;
  price: number;
  imageUrl: string;
  categoryId: number;
  categoryName: string;
}
```

- [ ] **Step 5: Create `src/app/core/services/category.service.ts`**

```typescript
import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Category } from '../models/category.model';

@Injectable({ providedIn: 'root' })
export class CategoryService {
  private http = inject(HttpClient);
  private baseUrl = `${environment.apiUrl}/categories`;

  getAll(): Observable<Category[]> {
    return this.http.get<Category[]>(this.baseUrl);
  }
}
```

- [ ] **Step 6: Create `src/app/core/services/product.service.ts`**

```typescript
import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Product } from '../models/product.model';

@Injectable({ providedIn: 'root' })
export class ProductService {
  private http = inject(HttpClient);
  private baseUrl = `${environment.apiUrl}/products`;

  getAll(search?: string, categoryId?: number): Observable<Product[]> {
    let params = new HttpParams();
    if (search) params = params.set('search', search);
    if (categoryId) params = params.set('categoryId', categoryId);
    return this.http.get<Product[]>(this.baseUrl, { params });
  }

  getById(id: number): Observable<Product> {
    return this.http.get<Product>(`${this.baseUrl}/${id}`);
  }
}
```

- [ ] **Step 7: Create `src/app/core/interceptors/error.interceptor.ts`**

```typescript
import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { catchError, throwError } from 'rxjs';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      console.error(`Error en ${req.method} ${req.url}:`, error.message);
      return throwError(() => new Error('No se pudo completar la solicitud. Verifica tu conexión o intenta más tarde.'));
    })
  );
};
```

- [ ] **Step 8: Provide `HttpClient` with the interceptor in `src/app/app.config.ts`**

```typescript
import { ApplicationConfig, provideBrowserGlobalErrorListeners, provideZonelessChangeDetection } from '@angular/core';
import { provideRouter } from '@angular/router';
import { provideHttpClient, withInterceptors } from '@angular/common/http';

import { routes } from './app.routes';
import { errorInterceptor } from './core/interceptors/error.interceptor';

export const appConfig: ApplicationConfig = {
  providers: [
    provideZonelessChangeDetection(),
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes),
    provideHttpClient(withInterceptors([errorInterceptor]))
  ]
};
```

(`provideZonelessChangeDetection()` is added explicitly here for clarity, even though it matches the CLI's own zoneless default — see the amendment in the Global Constraints section.)

- [ ] **Step 9: Verify the project still builds**

```bash
cd /home/devojeda/dev/projects/examen-2do-parcial/frontend/circuitomx-web
npx ng build
```

Expected: `Application bundle generation complete` with no TypeScript errors.

- [ ] **Step 10: Commit**

```bash
cd /home/devojeda/dev/projects/examen-2do-parcial
git add frontend/
git commit -m "feat(frontend): add models, environment config, API services, and error interceptor"
```

---

### Task 12: Inicio (home page)

**Files:**
- Modify: `frontend/circuitomx-web/src/app/features/inicio/inicio.ts`
- Modify: `frontend/circuitomx-web/src/app/features/inicio/inicio.html`

**Interfaces:**
- Consumes: `ProductService.getAll()` (Task 11).

- [ ] **Step 1: Write `inicio.ts`**

```typescript
import { Component, OnInit, inject, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { ProductService } from '../../core/services/product.service';
import { Product } from '../../core/models/product.model';

@Component({
  selector: 'app-inicio',
  imports: [RouterLink, CurrencyPipe],
  templateUrl: './inicio.html',
  styleUrl: './inicio.css'
})
export class Inicio implements OnInit {
  private productService = inject(ProductService);
  featuredProducts = signal<Product[]>([]);

  ngOnInit(): void {
    this.productService.getAll().subscribe(products => {
      this.featuredProducts.set(products.slice(0, 3));
    });
  }
}
```

- [ ] **Step 2: Write `inicio.html`**

```html
<div class="p-5 mb-4 bg-body-tertiary rounded-3 text-center">
  <h1>CircuitoMX</h1>
  <p class="lead">Accesorios tech para llevar tu setup al siguiente nivel: audio, cómputo, gaming y wearables.</p>
  <a routerLink="/productos" class="btn btn-primary">Ver catálogo</a>
</div>

<h2 class="mb-3">Productos destacados</h2>
<div class="row row-cols-1 row-cols-md-3 g-4">
  @for (product of featuredProducts(); track product.id) {
    <div class="col">
      <div class="card h-100">
        <img [src]="product.imageUrl" [alt]="product.name" class="card-img-top">
        <div class="card-body">
          <h5 class="card-title">{{ product.name }}</h5>
          <p class="card-text">{{ product.price | currency }}</p>
        </div>
      </div>
    </div>
  }
</div>
```

- [ ] **Step 3: Verify in the browser (backend must be running from Task 8)**

```bash
cd /home/devojeda/dev/projects/examen-2do-parcial/frontend/circuitomx-web
npx ng serve
```

Open `http://localhost:4200/`. Expect: banner + "Productos destacados" heading + 3 product cards with real names/prices/images from the API (the first 3 seeded products: NovaBeat X2, PulseWave Mini, StreamCast Pro). Stop the server.

- [ ] **Step 4: Commit**

```bash
cd /home/devojeda/dev/projects/examen-2do-parcial
git add frontend/
git commit -m "feat(frontend): implement Inicio page with featured products"
```

---

### Task 13: Buscador (search + category filter component)

**Files:**
- Create: `frontend/circuitomx-web/src/app/features/productos/buscador/buscador.ts` (+ `.html`, `.css`)

**Interfaces:**
- Produces: `Buscador` component with `@Input() categories`, `@Input() search`, `@Input() selectedCategoryId`, `@Output() searchChange`, `@Output() categoryChange` — consumed by `ListadoProductos` (Task 14).

- [ ] **Step 1: Generate the component**

```bash
cd /home/devojeda/dev/projects/examen-2do-parcial/frontend/circuitomx-web
npx ng generate component features/productos/buscador --skip-tests
```

- [ ] **Step 2: Write `buscador.ts`**

```typescript
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Category } from '../../../core/models/category.model';

@Component({
  selector: 'app-buscador',
  imports: [FormsModule],
  templateUrl: './buscador.html',
  styleUrl: './buscador.css'
})
export class Buscador {
  @Input() categories: Category[] = [];
  @Input() search = '';
  @Input() selectedCategoryId: number | null = null;

  @Output() searchChange = new EventEmitter<string>();
  @Output() categoryChange = new EventEmitter<number | null>();

  onSearchInput(value: string): void {
    this.searchChange.emit(value);
  }

  onCategoryClick(categoryId: number | null): void {
    this.selectedCategoryId = categoryId;
    this.categoryChange.emit(categoryId);
  }
}
```

- [ ] **Step 3: Write `buscador.html`**

```html
<div class="mb-4">
  <input
    type="search"
    class="form-control mb-2"
    placeholder="Buscar productos por nombre..."
    [ngModel]="search"
    (ngModelChange)="onSearchInput($event)">

  <div class="btn-group" role="group">
    <button
      type="button"
      class="btn btn-outline-secondary"
      [class.active]="selectedCategoryId === null"
      (click)="onCategoryClick(null)">
      Todas
    </button>
    @for (category of categories; track category.id) {
      <button
        type="button"
        class="btn btn-outline-secondary"
        [class.active]="selectedCategoryId === category.id"
        (click)="onCategoryClick(category.id)">
        {{ category.name }}
      </button>
    }
  </div>
</div>
```

- [ ] **Step 4: Verify the project builds** (the component isn't used by a route yet, so this is a compile-only check)

```bash
cd /home/devojeda/dev/projects/examen-2do-parcial/frontend/circuitomx-web
npx ng build
```

Expected: `Application bundle generation complete` with no errors.

- [ ] **Step 5: Commit**

```bash
cd /home/devojeda/dev/projects/examen-2do-parcial
git add frontend/
git commit -m "feat(frontend): add Buscador component for search and category filter"
```

---

### Task 14: ListadoProductos (product gallery)

**Files:**
- Modify: `frontend/circuitomx-web/src/app/features/productos/listado-productos/listado-productos.ts`
- Modify: `frontend/circuitomx-web/src/app/features/productos/listado-productos/listado-productos.html`

**Interfaces:**
- Consumes: `ProductService.getAll(search?, categoryId?)`, `CategoryService.getAll()` (Task 11), `Buscador` (Task 13).
- Produces: query-param-driven filtering on `/productos?search=&categoryId=`, and product cards linking to `/productos/:id` (consumed by Task 15's navigation).

- [ ] **Step 1: Write `listado-productos.ts`**

```typescript
import { Component, OnInit, inject, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { ProductService } from '../../../core/services/product.service';
import { CategoryService } from '../../../core/services/category.service';
import { Product } from '../../../core/models/product.model';
import { Category } from '../../../core/models/category.model';
import { Buscador } from '../buscador/buscador';

@Component({
  selector: 'app-listado-productos',
  imports: [CurrencyPipe, RouterLink, Buscador],
  templateUrl: './listado-productos.html',
  styleUrl: './listado-productos.css'
})
export class ListadoProductos implements OnInit {
  private productService = inject(ProductService);
  private categoryService = inject(CategoryService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  products = signal<Product[]>([]);
  categories = signal<Category[]>([]);
  search = '';
  selectedCategoryId: number | null = null;

  ngOnInit(): void {
    this.categoryService.getAll().subscribe(categories => this.categories.set(categories));

    this.route.queryParamMap.subscribe(params => {
      this.search = params.get('search') ?? '';
      const categoryIdParam = params.get('categoryId');
      this.selectedCategoryId = categoryIdParam ? Number(categoryIdParam) : null;
      this.loadProducts();
    });
  }

  private loadProducts(): void {
    this.productService
      .getAll(this.search || undefined, this.selectedCategoryId ?? undefined)
      .subscribe(products => this.products.set(products));
  }

  onSearchChange(search: string): void {
    this.updateQueryParams({ search: search || null });
  }

  onCategoryChange(categoryId: number | null): void {
    this.updateQueryParams({ categoryId: categoryId ?? null });
  }

  private updateQueryParams(params: Record<string, string | number | null>): void {
    this.router.navigate([], {
      relativeTo: this.route,
      queryParams: params,
      queryParamsHandling: 'merge'
    });
  }
}
```

Note: `search` and `selectedCategoryId` stay plain fields here — they are only read from within template bindings passed as `@Input()`s to `Buscador` (`[search]="search"`), which Angular re-evaluates on every change-detection pass triggered by the `products`/`categories` signal writes above, so they don't need to be signals themselves.

- [ ] **Step 2: Write `listado-productos.html`**

```html
<h1 class="mb-4">Catálogo de productos</h1>

<app-buscador
  [categories]="categories()"
  [search]="search"
  [selectedCategoryId]="selectedCategoryId"
  (searchChange)="onSearchChange($event)"
  (categoryChange)="onCategoryChange($event)">
</app-buscador>

<div class="row row-cols-1 row-cols-md-3 g-4">
  @for (product of products(); track product.id) {
    <div class="col">
      <a [routerLink]="['/productos', product.id]" class="text-decoration-none text-reset">
        <div class="card h-100">
          <img [src]="product.imageUrl" [alt]="product.name" class="card-img-top">
          <div class="card-body">
            <h5 class="card-title">{{ product.name }}</h5>
            <p class="card-text text-muted">{{ product.categoryName }}</p>
            <p class="card-text">{{ product.price | currency }}</p>
          </div>
        </div>
      </a>
    </div>
  } @empty {
    <p>No se encontraron productos con esos filtros.</p>
  }
</div>
```

- [ ] **Step 3: Verify search-as-you-type and category filter in the browser**

```bash
cd /home/devojeda/dev/projects/examen-2do-parcial/frontend/circuitomx-web
npx ng serve
```

Open `http://localhost:4200/productos`. Expect: grid of all 16 products + a "Todas" button and one button per category. Type `"mouse"` into the search box — expect the grid to narrow to the 2 mouse-related products as you type, and the URL to update to `/productos?search=mouse`. Clear the search and click "Gaming" — expect exactly 4 products and the URL to show `/productos?categoryId=3`. Combine both (`"volante"` + "Gaming") — expect exactly 1 result. Stop the server.

- [ ] **Step 4: Commit**

```bash
cd /home/devojeda/dev/projects/examen-2do-parcial
git add frontend/
git commit -m "feat(frontend): implement ListadoProductos with live search and category filter"
```

---

### Task 15: DetalleProducto (dynamic route)

**Files:**
- Modify: `frontend/circuitomx-web/src/app/features/productos/detalle-producto/detalle-producto.ts`
- Modify: `frontend/circuitomx-web/src/app/features/productos/detalle-producto/detalle-producto.html`

**Interfaces:**
- Consumes: `ProductService.getById(id)` (Task 11), `:id` route param (Task 10).

- [ ] **Step 1: Write `detalle-producto.ts`**

```typescript
import { Component, OnInit, inject, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { ProductService } from '../../../core/services/product.service';
import { Product } from '../../../core/models/product.model';

@Component({
  selector: 'app-detalle-producto',
  imports: [CurrencyPipe, RouterLink],
  templateUrl: './detalle-producto.html',
  styleUrl: './detalle-producto.css'
})
export class DetalleProducto implements OnInit {
  private route = inject(ActivatedRoute);
  private productService = inject(ProductService);

  product = signal<Product | null>(null);

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.productService.getById(id).subscribe(product => this.product.set(product));
  }
}
```

- [ ] **Step 2: Write `detalle-producto.html`**

```html
@if (product(); as p) {
  <a routerLink="/productos" class="btn btn-link ps-0">&larr; Volver al catálogo</a>
  <div class="row">
    <div class="col-md-6">
      <img [src]="p.imageUrl" [alt]="p.name" class="img-fluid rounded">
    </div>
    <div class="col-md-6">
      <h1>{{ p.name }}</h1>
      <p class="text-muted">{{ p.categoryName }}</p>
      <p>{{ p.description }}</p>
      <p class="fs-3 fw-bold">{{ p.price | currency }}</p>
    </div>
  </div>
} @else {
  <p>Cargando producto...</p>
}
```

- [ ] **Step 3: Verify in the browser**

```bash
cd /home/devojeda/dev/projects/examen-2do-parcial/frontend/circuitomx-web
npx ng serve
```

Open `http://localhost:4200/productos` and click a product card — expect navigation to `/productos/<id>` showing that product's full name, category, description, image, and price. Also visit `http://localhost:4200/productos/9` directly — expect it to show "Control Inalámbrico GameGrip Pro" (confirms the dynamic route works independent of client-side navigation). Stop the server.

- [ ] **Step 4: Commit**

```bash
cd /home/devojeda/dev/projects/examen-2do-parcial
git add frontend/
git commit -m "feat(frontend): implement DetalleProducto dynamic route page"
```

---

### Task 16: Contacto (static page)

**Files:**
- Modify: `frontend/circuitomx-web/src/app/features/contacto/contacto.ts`
- Modify: `frontend/circuitomx-web/src/app/features/contacto/contacto.html`

- [ ] **Step 1: Write `contacto.ts`**

```typescript
import { Component } from '@angular/core';

@Component({
  selector: 'app-contacto',
  imports: [],
  templateUrl: './contacto.html',
  styleUrl: './contacto.css'
})
export class Contacto {}
```

- [ ] **Step 2: Write `contacto.html`**

```html
<h1 class="mb-4">Contacto</h1>
<p>¿Tienes dudas sobre algún producto? Escríbenos:</p>
<ul class="list-unstyled">
  <li><strong>Correo:</strong> contacto&#64;circuitomx.com</li>
  <li><strong>Teléfono:</strong> 477 000 00 00</li>
  <li><strong>Dirección:</strong> León, Guanajuato, México</li>
</ul>
```

- [ ] **Step 3: Verify in the browser**

```bash
cd /home/devojeda/dev/projects/examen-2do-parcial/frontend/circuitomx-web
npx ng serve
```

Open `http://localhost:4200/contacto` (or click "Contacto" in the navbar) — expect the heading and contact info to render. Stop the server.

- [ ] **Step 4: Commit**

```bash
cd /home/devojeda/dev/projects/examen-2do-parcial
git add frontend/
git commit -m "feat(frontend): implement Contacto static page"
```

---

### Task 17: Error handling and loading states

**Files:**
- Modify: `frontend/circuitomx-web/src/app/features/inicio/inicio.ts`
- Modify: `frontend/circuitomx-web/src/app/features/inicio/inicio.html`
- Modify: `frontend/circuitomx-web/src/app/features/productos/listado-productos/listado-productos.ts`
- Modify: `frontend/circuitomx-web/src/app/features/productos/listado-productos/listado-productos.html`
- Modify: `frontend/circuitomx-web/src/app/features/productos/detalle-producto/detalle-producto.ts`
- Modify: `frontend/circuitomx-web/src/app/features/productos/detalle-producto/detalle-producto.html`

**Interfaces:**
- Consumes: the `errorInterceptor` (Task 11), which turns HTTP errors into a rejected `Observable` with a friendly `Error.message`.

- [ ] **Step 1: Add loading/error state to `inicio.ts`**

```typescript
import { Component, OnInit, inject, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { ProductService } from '../../core/services/product.service';
import { Product } from '../../core/models/product.model';

@Component({
  selector: 'app-inicio',
  imports: [RouterLink, CurrencyPipe],
  templateUrl: './inicio.html',
  styleUrl: './inicio.css'
})
export class Inicio implements OnInit {
  private productService = inject(ProductService);
  featuredProducts = signal<Product[]>([]);
  loading = signal(true);
  errorMessage = signal<string | null>(null);

  ngOnInit(): void {
    this.productService.getAll().subscribe({
      next: products => {
        this.featuredProducts.set(products.slice(0, 3));
        this.loading.set(false);
      },
      error: (err: Error) => {
        this.errorMessage.set(err.message);
        this.loading.set(false);
      }
    });
  }
}
```

Add before the `<h2>` in `inicio.html`:

```html
@if (loading()) {
  <p>Cargando productos destacados...</p>
} @else if (errorMessage()) {
  <p class="text-danger">{{ errorMessage() }}</p>
}
```

- [ ] **Step 2: Add loading/error state to `listado-productos.ts`**

Add `loading` and `errorMessage` signals and update `loadProducts()`:

```typescript
  products = signal<Product[]>([]);
  categories = signal<Category[]>([]);
  search = '';
  selectedCategoryId: number | null = null;
  loading = signal(true);
  errorMessage = signal<string | null>(null);

  private loadProducts(): void {
    this.loading.set(true);
    this.errorMessage.set(null);
    this.productService
      .getAll(this.search || undefined, this.selectedCategoryId ?? undefined)
      .subscribe({
        next: products => {
          this.products.set(products);
          this.loading.set(false);
        },
        error: (err: Error) => {
          this.errorMessage.set(err.message);
          this.loading.set(false);
        }
      });
  }
```

Wrap the product grid in `listado-productos.html` with a loading/error check:

```html
@if (loading()) {
  <p>Cargando productos...</p>
} @else if (errorMessage()) {
  <p class="text-danger">{{ errorMessage() }}</p>
} @else {
  <div class="row row-cols-1 row-cols-md-3 g-4">
    @for (product of products(); track product.id) {
      <div class="col">
        <a [routerLink]="['/productos', product.id]" class="text-decoration-none text-reset">
          <div class="card h-100">
            <img [src]="product.imageUrl" [alt]="product.name" class="card-img-top">
            <div class="card-body">
              <h5 class="card-title">{{ product.name }}</h5>
              <p class="card-text text-muted">{{ product.categoryName }}</p>
              <p class="card-text">{{ product.price | currency }}</p>
            </div>
          </div>
        </a>
      </div>
    } @empty {
      <p>No se encontraron productos con esos filtros.</p>
    }
  </div>
}
```

- [ ] **Step 3: Add loading/error state to `detalle-producto.ts`**

```typescript
import { Component, OnInit, inject, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { ProductService } from '../../../core/services/product.service';
import { Product } from '../../../core/models/product.model';

@Component({
  selector: 'app-detalle-producto',
  imports: [CurrencyPipe, RouterLink],
  templateUrl: './detalle-producto.html',
  styleUrl: './detalle-producto.css'
})
export class DetalleProducto implements OnInit {
  private route = inject(ActivatedRoute);
  private productService = inject(ProductService);

  product = signal<Product | null>(null);
  errorMessage = signal<string | null>(null);

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.productService.getById(id).subscribe({
      next: product => this.product.set(product),
      error: (err: Error) => this.errorMessage.set(err.message)
    });
  }
}
```

Update `detalle-producto.html`:

```html
@if (product(); as p) {
  <a routerLink="/productos" class="btn btn-link ps-0">&larr; Volver al catálogo</a>
  <div class="row">
    <div class="col-md-6">
      <img [src]="p.imageUrl" [alt]="p.name" class="img-fluid rounded">
    </div>
    <div class="col-md-6">
      <h1>{{ p.name }}</h1>
      <p class="text-muted">{{ p.categoryName }}</p>
      <p>{{ p.description }}</p>
      <p class="fs-3 fw-bold">{{ p.price | currency }}</p>
    </div>
  </div>
} @else if (errorMessage()) {
  <p class="text-danger">{{ errorMessage() }}</p>
} @else {
  <p>Cargando producto...</p>
}
```

- [ ] **Step 4: Verify the error path by stopping the backend**

```bash
# In the terminal running the backend (Task 8), stop it with Ctrl+C
cd /home/devojeda/dev/projects/examen-2do-parcial/frontend/circuitomx-web
npx ng serve
```

Open `http://localhost:4200/productos` — expect the friendly error message ("No se pudo completar la solicitud...") instead of a blank page or console-only error. Restart the backend (`dotnet run` in `backend/CircuitoMX.Api`) and reload the page — expect it to load products normally again. Stop the frontend server.

- [ ] **Step 5: Commit**

```bash
cd /home/devojeda/dev/projects/examen-2do-parcial
git add frontend/
git commit -m "feat(frontend): add loading and error states to Inicio, ListadoProductos, DetalleProducto"
```

---

### Task 18: Full manual walkthrough (pre-recording checklist)

**Files:** none (verification-only task, ahead of recording the exam evidence video).

- [ ] **Step 1: Start everything**

```bash
cd /home/devojeda/dev/projects/examen-2do-parcial
docker compose up -d
cd backend/CircuitoMX.Api && dotnet run &
cd /home/devojeda/dev/projects/examen-2do-parcial/frontend/circuitomx-web && npx ng serve &
```

- [ ] **Step 2: Walk through every requirement from the spec and confirm it works**

- [ ] `http://localhost:4200/` shows company info + 3 featured products with real data.
- [ ] `http://localhost:4200/productos` shows all 16 products in a responsive grid.
- [ ] Typing in the search box filters the grid live, without a page reload.
- [ ] Clicking a category button filters the grid to that category; clicking "Todas" clears it.
- [ ] Combining search + category narrows correctly; an unmatched combo shows "No se encontraron productos...".
- [ ] Clicking a product card navigates to `/productos/:id` and shows the correct product (dynamic route).
- [ ] `http://localhost:4200/contacto` shows contact info (static route).
- [ ] Navbar links use `routerLink`/`routerLinkActive` and highlight the current page.
- [ ] `http://localhost:5xxx/swagger` lists Categories and Products endpoints; manually run a `POST /api/products` and a `DELETE /api/products/{id}` from Swagger and confirm the changes reflect in `GET /api/products`.

- [ ] **Step 3: Stop all processes**

```bash
kill %1 %2  # dotnet run and ng serve background jobs, adjust job numbers as needed
docker compose down
```

No commit for this task — it's a verification pass. If any check fails, fix the relevant task's files, re-verify, and commit the fix before recording the exam video.
