# CotizaGo API

ASP.NET Core Web API .NET 10 para comparación de precios y cotizaciones. Persistencia activa: Google Cloud Firestore.

## Requisitos y ejecución
.NET 10 SDK, proyecto Firebase con Firestore y credenciales de aplicación de Google. Mantener las credenciales fuera del repositorio.

```powershell
git checkout feature/firebase-mvp
dotnet user-secrets set "Firebase:ProjectId" "<project-id>" --project CotizaGo.Api
dotnet user-secrets set "Jwt:Key" "<clave aleatoria de al menos 32 bytes>" --project CotizaGo.Api
dotnet user-secrets set "Firebase:SeedDemo" "true" --project CotizaGo.Api
dotnet dev-certs https --trust
dotnet build
dotnet run --project CotizaGo.Api --launch-profile https
```

Configurar GOOGLE_APPLICATION_CREDENTIALS con la ruta local al archivo de credenciales. SeedDemo es opcional y solo se ejecuta en desarrollo. Swagger: https://localhost:7084/swagger/index.html. CORS de desarrollo: http://localhost:4200.

## Arquitectura
- Domain: entidades del negocio.
- Application: contratos, DTO y casos de uso.
- Infrastructure: persistencia, Firebase y autenticación.
- Api: controladores, configuración HTTP, JWT y manejo de errores.

```mermaid
flowchart LR
 A[Angular] --> B[API .NET 10]
 B --> C[Application]
 C --> D[Domain]
 B --> E[Infrastructure]
 E --> F[(Firestore)]
```

## Endpoints
| Método | Ruta |
|---|---|
| GET | /api/productos |
| GET | /api/productos/{id} |
| GET | /api/categorias |
| GET | /api/ferreterias |
| GET | /api/sucursales |
| GET | /api/comparacion/{productoId} |
| POST | /api/auth/register |
| POST | /api/auth/login |
| GET, POST | /api/cotizaciones |
| DELETE | /api/cotizaciones/{id} |
| PUT | /api/admin/categorias/{id}, productos/{id}, ferreterias/{id}, sucursales/{id} |
| PUT | /api/admin/precios |

Cotizaciones requieren JWT; administración requiere rol Administrador. Registro público crea clientes. Asignar administradores exclusivamente desde un entorno de confianza.

## Limitaciones
Administración básica usa Firestore directamente desde el controlador (excepción temporal a Clean Architecture). IDs administrativos manuales; sin eliminación de catálogo. Datos de prueba ficticios. SQL Server se conserva como alternativa histórica, no como persistencia activa. Verificar compilación y autorización antes de entregar.
