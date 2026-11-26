# TicketSale

API RESTful de venta de tickets hecha con **C# y ASP.NET Core (.NET 9)**.
Guarda los datos en **SQLite** usando **Entity Framework Core**, y protege las rutas
con **JWT** según el rol (Administrador / Cliente).

## Estructura del proyecto

```
BaseDatos/     instrucciones para SQLite
Controllers/   Reciben la petición HTTP y devuelven la respuesta
Data/          TicketSaleDbContext y UnitOfWork (Entity Framework Core)
Dtos/          Datos que entran y salen, con sus validaciones ([Required], [StringLength], [Range]...)
Excepciones/   Errores de negocio (404, 409, 401)
Middlewares/   ManejoErroresMiddleware: convierte TODAS las excepciones en JSON
Modelos/       Cliente, Evento, TipoTicket, Venta, TicketEmitido (una tabla cada uno)
Repositorios/  Interfaz + implementación con Entity Framework Core
Servicios/     Interfaz + implementación con las reglas de negocio
Program.cs     Configuración e inyección de dependencias
TicketSale.postman_collection.json   Colección de pruebas
```

Flujo de una petición: `Controller → IServicio → IRepositorio → TicketSaleDbContext → SQLite`. Los controladores solo conocen
las interfaces de los servicios, y los servicios solo las interfaces de los repositorios.

## Cómo ejecutar

Se requiere el SDK de **.NET 9**.

### Base de datos SQLite

La aplicación usa el archivo `ventix.db`, configurado en `appsettings.json`. Al iniciar, aplica automáticamente las migraciones pendientes y crea el administrador predeterminado si todavía no existe.

```
dotnet restore
dotnet run
```

Para crear migraciones después de modificar los modelos, instala `dotnet-ef` si aún no está disponible y ejecuta desde la carpeta del proyecto:

```
dotnet tool install --global dotnet-ef --version 9.0.0
dotnet ef migrations add <Nombre> --context TicketSaleSqliteDbContext --output-dir Migrations/SQLite
```

Si ya existe una base `ventix.db` con información, haz una copia antes de cambiar modelos o recrear migraciones. No borres el archivo para evitar perder datos.

La API queda en `http://localhost:5000`. El **administrador se crea solo** la primera vez que inicia
(datos en `appsettings.json`, sección `Admin`):

| Correo | Contraseña |
|---|---|
| admin@ticketsale.local | Admin123! |

Documentación OpenAPI (solo en desarrollo): `http://localhost:5000/openapi/v1.json`

## Cómo probar con Postman

1. Importar `TicketSale.postman_collection.json`.
2. Con la API encendida y la base creada, abrir la colección y pulsar **Run collection**. Los datos quedan
   guardados en SQLite (`ventix.db`); cada ejecución usa correos nuevos, así que se puede repetir sin limpiar nada.
3. Las 7 carpetas se ejecutan en orden y se pasan solas los tokens e ids. Cada petición
   incluye pruebas automáticas (código de estado y formato de la respuesta).

| Carpeta | Qué prueba |
|---|---|
| 1. Autenticación | Login de administrador, registro y login de cliente |
| 2. Administrador - eventos y tickets | POST y PUT de eventos y tipos de ticket |
| 3. Consultas públicas | GET sin token |
| 4. Cliente - compra y consulta | POST de compra, GET de ventas/tickets, PUT de perfil |
| 5. Administrador - consultas | Listados de administración |
| 6. Errores y validaciones | 400, 401, 403, 404 y 409 esperados, y seguridad entre clientes |
| 7. Cancelar y desactivar | DELETE de ventas, tipos de ticket y eventos |

También se incluye `TicketSale.http` para probar desde Visual Studio / VS Code.

## Endpoints

Rol: **Público** = sin token · **Cliente** / **Admin** = requiere JWT (`Authorization: Bearer <token>`).

### Autenticación y clientes
| Acción | Verbo | Ruta | Rol | Éxito |
|---|---|---|---|---|
| Iniciar sesión | POST | `/api/auth/login` | Público | 200 |
| Ver quién soy | GET | `/api/auth/me` | Cliente/Admin | 200 |
| Registrarse | POST | `/api/clientes` | Público | 201 |
| Ver mi perfil | GET | `/api/clientes/me` | Cliente | 200 |
| Actualizar mi perfil | PUT | `/api/clientes/me` | Cliente | 200 |
| Listar clientes (`?pagina=1&tamanoPagina=20` opcionales) | GET | `/api/clientes` | Admin | 200 |
| Ver un cliente | GET | `/api/clientes/{id}` | Admin | 200 |

### Eventos
| Acción | Verbo | Ruta | Rol | Éxito |
|---|---|---|---|---|
| Registrar un evento | POST | `/api/eventos` | Admin | 201 |
| Consultar eventos (`?buscar=`, `?pagina=1&tamanoPagina=20` opcionales) | GET | `/api/eventos` | Público | 200 |
| Consultar un evento | GET | `/api/eventos/{id}` | Público | 200 |
| Actualizar un evento | PUT | `/api/eventos/{id}` | Admin | 200 |
| Eliminar (desactivar) un evento | DELETE | `/api/eventos/{id}` | Admin | 204 |

### Tipos de ticket
| Acción | Verbo | Ruta | Rol | Éxito |
|---|---|---|---|---|
| Registrar un tipo de ticket | POST | `/api/tickets` | Admin | 201 |
| Consultar los de un evento (`?eventoId=` obligatorio) | GET | `/api/tickets` | Público | 200 |
| Consultar uno | GET | `/api/tickets/{id}` | Público | 200 |
| Actualizar nombre y precio | PUT | `/api/tickets/{id}` | Admin | 200 |
| Eliminar (desactivar) | DELETE | `/api/tickets/{id}` | Admin | 204 |

### Ventas y tickets emitidos
| Acción | Verbo | Ruta | Rol | Éxito |
|---|---|---|---|---|
| Registrar una compra | POST | `/api/ventas` | Cliente | 201 |
| Consultar todas las ventas (`?pagina=1&tamanoPagina=20` opcionales) | GET | `/api/ventas` | Admin | 200 |
| Consultar una venta | GET | `/api/ventas/{id}` | Dueño o Admin | 200 |
| Consultar venta con cliente y entradas | GET | `/api/ventas/{id}/detalle` | Dueño o Admin | 200 |
| Consultar las ventas de un cliente (`?pagina=1&tamanoPagina=20` opcionales) | GET | `/api/ventas/cliente/{clienteId}` | Dueño o Admin | 200 |
| Cancelar una venta | DELETE | `/api/ventas/{id}` | Dueño o Admin | 204 |
| Consultar todas las entradas emitidas | GET | `/api/tickets-emitidos` | Admin | 200 |
| Consultar una entrada | GET | `/api/tickets-emitidos/{id}` | Dueño o Admin | 200 |
| Consultar las entradas de un cliente | GET | `/api/tickets-emitidos/cliente/{clienteId}` | Dueño o Admin | 200 |

Los listados paginados mantienen el cuerpo JSON como arreglo para no romper los clientes existentes. La paginación se ejecuta en SQL con `Skip`/`Take`; la respuesta incluye `X-Pagina`, `X-Tamano-Pagina`, `X-Total-Elementos` y `X-Total-Paginas`. El tamaño permitido es de 1 a 100 y la página debe estar entre 1 y 1 000 000. La búsqueda de eventos se filtra en SQL mediante `Where`.

## Persistencia y relaciones

`TicketSaleDbContext` configura las claves foráneas con borrado restringido para conservar el historial:

- `TipoTicket.EventoId` → `Evento.Id`
- `Venta.ClienteId` → `Cliente.Id` y `Venta.TipoTicketId` → `TipoTicket.Id`
- `TicketEmitido.VentaId` → `Venta.Id` y `TicketEmitido.ClienteId` → `Cliente.Id`

Las ventas y los tickets emitidos conservan copias de los nombres/precio del momento de compra. El endpoint de detalle incluye la información del cliente y los tickets emitidos, pero no expone el hash de contraseña.

Las altas y modificaciones guardan mediante `IUnitOfWork`. Compra y cancelación ejecutan el cambio de stock, la venta y los tickets en una transacción SQL: si una operación falla, se revierte el conjunto completo.

### Ejemplos

**Crear evento** — `POST /api/eventos` (Admin)
```json
{
  "nombre": "Concierto 2027",
  "descripcion": "Evento musical",
  "lugar": "Lima",
  "fecha": "2027-05-20T20:00:00",
  "categoria": "Concierto"
}
```
Respuesta `201`:
```json
{ "id": "EV-1A2B3C4D", "nombre": "Concierto 2027", "descripcion": "Evento musical",
  "lugar": "Lima", "fecha": "2027-05-21T01:00:00Z", "categoria": "Concierto", "activo": true }
```

**Comprar entradas** — `POST /api/ventas` (Cliente). El precio nunca se envía: se lee del tipo de ticket.
```json
{ "tipoTicketId": "TT-5E6F7A8B", "cantidad": 2 }
```
Respuesta `201`: `{ "venta": { ... "total": 240, "estado": "Pagado" }, "tickets": [ { "codigo": "TK-A8F42C1B", ... }, ... ] }`

## Validaciones

Se hacen con anotaciones en los DTOs. Si algo falla, la API responde `400` con todos los mensajes juntos.

| DTO | Reglas |
|---|---|
| CrearClienteRequest | Nombre 3-100, correo válido, contraseña 6-72 |
| ActualizarClienteRequest | Igual; contraseña opcional |
| EventoRequest | Nombre 3-100, descripción máx. 500, lugar 2-100, categoría 2-50, fecha ISO 8601 y futura |
| CrearTipoTicketRequest | Evento obligatorio, nombre 2-50, precio 0.01-100000, stock 1-100000 |
| ActualizarTipoTicketRequest | Nombre 2-50, precio 0.01-100000 |
| CrearVentaRequest | Tipo de ticket obligatorio, cantidad 1-10 |

Las fechas sin zona horaria se interpretan como hora de Lima (UTC−5) y se guardan en UTC.
También se aceptan fechas ISO 8601 con `Z` u offset (`2027-05-20T20:00:00Z`).

## Manejo de errores (centralizado)

Los servicios lanzan excepciones y **un solo middleware** (`ManejoErroresMiddleware`) las convierte
en respuestas. Todos los errores tienen el mismo formato:

```json
{ "status": 404, "mensaje": "No existe el evento indicado", "fecha": "2026-10-18T15:30:00Z" }
```

| Código | Cuándo |
|---|---|
| 400 | Validación fallida, fecha pasada o mal escrita, evento sin vigencia |
| 401 | Sin token, token inválido/vencido o credenciales incorrectas |
| 403 | Token válido pero sin el rol necesario |
| 404 | El recurso no existe (o es de otro cliente) |
| 409 | Correo repetido, stock insuficiente, venta ya cancelada, o la base de datos rechazó el dato |
| 500 | Error inesperado (mensaje genérico; el detalle solo va al log) |

## Reglas de negocio

- **No se vende de más:** descontar el stock es un solo `UPDATE ... WHERE stock >= cantidad`, una operación atómica en SQLite.
- **Precio histórico:** la venta guarda una copia del precio y de los nombres al comprar.
- **Eliminar = desactivar:** eventos y tipos de ticket no se borran, para conservar el historial.
- **Cancelar una venta:** queda en estado `Cancelada`, sus tickets pasan a `Anulado` y el stock vuelve.
- Un ticket por cada entrada comprada, con código único tipo `TK-A8F42C1B`.
- Un cliente solo ve y cancela lo suyo; lo ajeno responde 404 para no revelar si existe.
- El registro público siempre crea clientes; el único administrador sale de la configuración.

## Autenticación

La API valida tokens JWT y almacena contraseñas BCrypt, pero conserva su autenticación propia basada en `Cliente`; todavía no usa ASP.NET Core Identity (`UserManager`/`SignInManager`). Migrar a Identity implicaría adaptar el esquema y los usuarios existentes, por lo que requiere una decisión de compatibilidad y una migración de datos antes de reemplazar el flujo actual.

## Pendiente para una siguiente etapa
Varios tipos de ticket en una misma compra y pasarela de pago real.
