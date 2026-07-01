# CircuitoMX — Diseño de la aplicación (Examen 2do Parcial, Desarrollo Web Integral)

## Contexto

Examen práctico individual (UTL, Ingeniería en Desarrollo y Gestión de Software). Requiere desarrollar
una aplicación orientada a servicios para una empresa comercializadora ficticia:

- **Backend:** ASP .NET Core + SQL Server.
- **Frontend:** Angular, con rutas estáticas, dinámicas y programadas.
- Entrega individual; el nombre de la empresa y de los productos debe ser único (no coincidir con el
  ejemplo del PDF, "La Tienda de Toño", ni con el de otros compañeros).
- Se debe evidenciar con un video mostrando la funcionalidad, más acceso al código fuente de backend y
  frontend.

Fuente: `docs/Examen Practico 2do Parcial Desarrollo Web Int v2.pdf` y `docs/instrucciones.png`.

## Empresa / tema elegido

**CircuitoMX** — tienda de accesorios tech (audífonos, mouses, teclados, cargadores, wearables, etc.).

## Alcance

### Backend — `CircuitoMX.Api` (ASP.NET Core 10 Web API)

**Modelo de datos (EF Core Code-First, SQL Server):**

```
Category
  Id (int, PK)
  Name (string, required, max 100)
  Products (nav collection)

Product
  Id (int, PK)
  Name (string, required, max 150)
  Description (string, max 1000)
  Price (decimal(10,2))
  ImageUrl (string) — URL en línea (no se maneja upload de archivos)
  CategoryId (int, FK, required)
  Category (nav)
```

Relación 1:N — Category → Products. Cada producto pertenece exactamente a una categoría.

**Endpoints (Controllers + Swagger/OpenAPI):**

```
GET    /api/categories
GET    /api/categories/{id}
POST   /api/categories
PUT    /api/categories/{id}
DELETE /api/categories/{id}

GET    /api/products                → soporta query params: ?search= (nombre, contains, case-insensitive)
                                                              ?categoryId= (filtro exacto)
                                                              (combinables)
GET    /api/products/{id}
POST   /api/products
PUT    /api/products/{id}
DELETE /api/products/{id}
```

- CRUD completo en ambos recursos (Products, Categories), aunque el frontend solo consume los `GET`.
  Se prueban manualmente vía Swagger.
- DTOs separados de las entidades EF: `ProductDto` (lectura, incluye `CategoryName`),
  `ProductCreateUpdateDto` (escritura), `CategoryDto`.
- 404 explícito si no existe el recurso solicitado. Middleware de excepciones global que devuelve
  `ProblemDetails` para errores no controlados (500) y respuestas de validación (400) para DTOs
  inválidos (`[Required]`, rangos en precio, etc.).
- CORS habilitado para el origen de desarrollo de Angular (`http://localhost:4200`).

**Seed data:** ~4 categorías (Audio, Cómputo, Gaming, Wearables) y 12-16 productos con `ImageUrl`
apuntando a imágenes en línea (ej. picsum.photos o URLs libres de accesorios tech), cargados vía
`HasData` en la migración inicial.

**Entorno de desarrollo:**

- `docker-compose.yml` en la raíz del repo con un contenedor de SQL Server
  (`mcr.microsoft.com/mssql/server`).
- `appsettings.Development.json` con la cadena de conexión apuntando a ese contenedor.
- `dotnet ef database update` aplica migraciones + seed data.

### Frontend — `CircuitoMX.Web` (Angular 22, standalone components, Bootstrap 5)

**Rutas** (cubre estáticas, dinámica y programada, como pide el video de referencia del examen):

```
/                → InicioComponent            (estática)
/productos       → ListadoProductosComponent  (estática; acepta query params ?search= y ?categoryId=)
/productos/:id   → DetalleProductoComponent   (dinámica; navegación programada desde las cards)
/contacto        → ContactoComponent          (estática)
**               → redirect a "/"
```

**Árbol de componentes** (sigue los wireframes del PDF):

```
AppComponent
 ├─ CabeceraComponent        (nav: Inicio | Productos | Contacto, routerLink + routerLinkActive)
 ├─ <router-outlet>
 │   ├─ InicioComponent            → banner + info de la empresa + 3 productos destacados
 │   │                               (GET /api/products, toma un subconjunto)
 │   ├─ ListadoProductosComponent
 │   │   ├─ BuscadorComponent       (input de búsqueda + botones/chips de categoría;
 │   │   │                           actualiza query params de la ruta actual)
 │   │   └─ grid de cards de producto (click → routerLink programado a /productos/:id)
 │   ├─ DetalleProductoComponent    (lee :id via ActivatedRoute, GET /api/products/{id})
 │   └─ ContactoComponent           (info estática: correo, teléfono, dirección)
 └─ FooterComponent           (contacto: correo, teléfono — igual que en el wireframe)
```

**Búsqueda en vivo + filtro por categoría:**
`BuscadorComponent` expone un campo de texto (`ngModel`/reactive form) y selección de categoría. Cada
cambio actualiza los query params de `/productos` (`search`, `categoryId`) mediante `Router.navigate`
con `queryParamsHandling: 'merge'`. `ListadoProductosComponent` se suscribe a `queryParamMap` y vuelve a
pedir a la API (o filtra en memoria sobre el listado ya cargado) en cada cambio, logrando el filtrado
"mientras se escribe".

**Capa de datos:** `ProductService` y `CategoryService` (`providedIn: 'root'`) usando `HttpClient`,
tipados con interfaces `Product` / `Category` que reflejan los DTOs del backend. `environment.ts` /
`environment.development.ts` con `apiUrl` apuntando al backend local.

**Manejo de errores (frontend):** interceptor HTTP que captura errores de la API y expone un mensaje de
error genérico a los componentes en vez de dejar la pantalla en blanco; estado de "cargando" mientras
llega la respuesta de la API.

## Fuera de alcance

- Autenticación / autorización (no la pide el examen).
- UI de administración (crear/editar/eliminar productos desde el frontend) — el CRUD de escritura se
  valida solo vía Swagger.
- Testing automatizado (unit/e2e) — explícitamente fuera de alcance por decisión del usuario; el examen
  se valida con un video de funcionalidad grabado manualmente.
- Manejo de archivos/imágenes subidas — se usan URLs en línea.

## Estructura de repositorio propuesta

```
examen-2do-parcial/
├── docs/                          (ya existe: PDF + instrucciones + specs)
├── backend/
│   └── CircuitoMX.Api/            (ASP.NET Core Web API, EF Core, Controllers, DTOs, Data/Migrations)
├── frontend/
│   └── circuitomx-web/            (Angular app)
└── docker-compose.yml             (contenedor SQL Server para desarrollo)
```
