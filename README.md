# 📦 Gestor de Entregas para Tienda Virtual

Sistema para administrar las entregas de una tienda virtual: clientes, pedidos, repartidores y entregas. Está construido con **.NET 10**, una API REST con arquitectura por capas y un frontend **Blazor WebAssembly**.

## 1. Idea del proyecto

Una tienda virtual necesita saber quién compró, qué pidió, quién lo reparte y cuándo se entrega. El sistema permite:

- Registrar, consultar, editar y eliminar **clientes**.
- Registrar, consultar, editar y eliminar **repartidores**.
- Registrar **pedidos** asociados a un cliente, con su estado (`Pendiente`, `En camino`, `Entregado`) y filtrarlos por estado.
- Registrar **entregas** que relacionan un pedido con un repartidor y una dirección.

**Objetivos**
- Aplicar los conceptos de POO (clases, constructores, clases abstractas, sobrecarga, herencia y polimorfismo).
- Separar el sistema en capas con responsabilidades claras.
- Mantener frontend y backend como aplicaciones independientes que se comunican por HTTP.

## 2. Arquitectura

```
Gestordeentrega.Web (Blazor WASM)  ──HTTP/JSON──▶  Gestordeentrega.api (Controllers)
                                                          │
                                                  Gestordeentrega.Application (Servicios, DTOs)
                                                          │
                                                  Gestordeentrega.Infrastructure (EF Core, Repositorios)
                                                          │
                                                  Gestordeentrega.Domain (Entidades, contratos)
                                                          │
                                                     SQL Server
```

| Capa | Responsabilidad |
|---|---|
| **Domain** | Entidades (`Customer`, `Order`, `Delivery`, `DeliveryDriver`), `BaseEntity` e `IBaseRepository<T>`. |
| **Infrastructure** | `GestorContext` (EF Core), repositorios, modelos, excepciones y migraciones. |
| **Application** | Servicios con la lógica y validaciones, y DTOs de entrada/salida. |
| **api** | Controladores REST, Swagger y CORS. |
| **Web** | Interfaz Blazor WebAssembly (CRUD de las cuatro entidades). |

**Arquitectura distribuida:** el frontend y la API se despliegan por separado y solo se comunican por HTTP/JSON.

## 3. Diagrama de clases

```mermaid
classDiagram
    class BaseEntity {
        <<abstract>>
        +int Id
        +DateTime CreatedAt
        +Describe()* string
    }
    class Customer {
        +string Name
        +string Phone
        +string Email
        +Describe() string
    }
    class DeliveryDriver {
        +string Name
        +string Phone
        +Describe() string
    }
    class Order {
        +string Product
        +string Status
        +DateTime OrderDate
        +int CustomerId
        +Describe() string
    }
    class Delivery {
        +string Address
        +DateTime DeliveryDate
        +int OrderId
        +int DeliveryDriverId
        +Describe() string
    }

    BaseEntity <|-- Customer
    BaseEntity <|-- DeliveryDriver
    BaseEntity <|-- Order
    BaseEntity <|-- Delivery

    Customer "1" --> "*" Order : realiza
    Order "1" --> "*" Delivery : se entrega en
    DeliveryDriver "1" --> "*" Delivery : reparte

    class IBaseRepository~T~ {
        <<interface>>
        +GetAllAsync() List~T~
        +GetByIdAsync(id) T
        +AddAsync(entity) T
        +UpdateAsync(entity)
        +DeleteAsync(id)
    }
    class BaseRepository~T~ {
        <<abstract>>
        #GestorContext _context
    }
    class OrderRepository {
        +GetAllAsync(status) List~Order~
        +GetOrdersAsync() List~OrderModel~
        +CreateOrderAsync(model) OrderModel
    }
    IBaseRepository~T~ <|.. BaseRepository~T~
    BaseRepository~T~ <|-- OrderRepository
```

## 4. Conceptos de POO aplicados

- **Clases normales:** `Customer`, `Order`, `Delivery`, `DeliveryDriver`, servicios y repositorios.
- **Constructores:** cada entidad tiene un constructor vacío (lo usa EF Core) y otro con todos sus atributos. Servicios y repositorios reciben sus dependencias por constructor.
- **Clases abstractas:** `BaseEntity`, `BaseRepository<T>` y `BaseService`.
- **Métodos abstractos y polimorfismo:** `BaseEntity.Describe()` es abstracto y cada entidad lo implementa con `override`.
- **Sobrecarga:** `GetAllAsync()` y `GetAllAsync(string status)` en `OrderRepository` y `OrderService`.
- **Herencia e interfaces:** todas las entidades heredan de `BaseEntity`; los repositorios implementan `IBaseRepository<T>`.

## 5. Endpoints de la API

Cada recurso (`Customers`, `DeliveryDrivers`, `Orders`, `Deliveries`) expone:

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/{recurso}` | Lista todos |
| GET | `/api/{recurso}/{id}` | Obtiene uno |
| POST | `/api/{recurso}` | Crea |
| PUT | `/api/{recurso}/{id}` | Actualiza |
| DELETE | `/api/{recurso}/{id}` | Elimina |

Adicional: `GET /api/Orders?status=Pendiente` filtra los pedidos por estado.

## 6. Cómo ejecutarlo

**Requisitos:** .NET 10 SDK y SQL Server (LocalDB o instancia local).

1. Revisa la cadena de conexión en `Gestordeentrega/Gestordeentrega.api/appsettings.json`.
2. Inicia la API (crea la base de datos y aplica las migraciones al arrancar):
   ```
   dotnet run --project Gestordeentrega/Gestordeentrega.api
   ```
3. En otra terminal, inicia el frontend:
   ```
   dotnet run --project Gestordeentrega/Gestordeentrega.Web
   ```
4. Swagger está disponible en la URL de la API en modo Development.

> La API debe correr en `http://localhost:5116` y el frontend en `http://localhost:5200` (configurados en `Gestordeentrega.Web/Program.cs` y en el CORS de la API).

## 7. Tecnologías

.NET 10 · ASP.NET Core Web API · Entity Framework Core · SQL Server · Blazor WebAssembly · Swagger
