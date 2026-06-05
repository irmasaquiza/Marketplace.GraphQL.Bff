# Marketplace GraphQL BFF

BFF GraphQL para la app móvil **MarketplaceApp** (React Native). Orquesta el flujo de compra/reserva consumiendo el bus REST existente. No reemplaza microservicios ni se conecta a RabbitMQ.

## Arquitectura

```
MarketplaceApp (React Native)
        ↓  GraphQL /graphql
Marketplace.GraphQL.Bff
        ↓  REST
┌───────┼───────────────┐
│ Vuelos │ Clientes │ Bus Reservas │
└───────┴───────────────┘
        ↓ (interno)
     RabbitMQ / eventos
```

## Configuración

`appsettings.json`:

```json
{
  "Integrations": {
    "Vuelos": { "BaseUrl": "https://localhost:44385" },
    "Clientes": { "BaseUrl": "https://localhost:44391" },
    "Reservas": { "BaseUrl": "https://localhost:44366" }
  }
}
```

- **Vuelos**: booking (`/api/v1/booking/...`)
- **Clientes**: pasajeros (`POST /api/v1/pasajeros`)
- **Reservas**: bus de integración / middleware (`/api/v1/reservas`, `/api/v1/portal/cliente/...`)

## Autenticación

Las operaciones protegidas requieren header HTTP:

```
Authorization: Bearer <jwt>
```

El BFF reenvía el JWT a los microservicios REST.

## Endpoint GraphQL

- URL: `https://localhost:7299/graphql`
- IDE (Banana Cake Pop): `https://localhost:7299/graphql`

## Queries

| Query | Descripción | Auth |
|-------|-------------|------|
| `buscarVuelos(input)` | Buscar vuelos disponibles | No |
| `vueloDetalle(idVuelo)` | Detalle de vuelo | No |
| `escalasVuelo(idVuelo)` | Escalas del vuelo | No |
| `asientosPorVuelo(idVuelo, clase)` | Asientos disponibles | No |
| `misReservas` | Reservas del cliente | Sí |
| `detalleReserva(idReserva)` | Detalle de reserva | Sí |
| `misFacturas` | Facturas del cliente | Sí |
| `facturaPorReserva(idReserva)` | Factura de una reserva | Sí |
| `misBoletos` | Boletos del cliente | Sí |
| `boletoPorReserva(idReserva)` | Boletos de una reserva | Sí |

## Mutations

| Mutation | Descripción | Auth |
|----------|-------------|------|
| `registrarPasajero(input)` | Crear pasajero | Sí |
| `crearReserva(input)` | Crear reserva PEN | Sí |
| `pagarReserva(idReserva, input)` | Pagar y emitir | Sí |

## Ejemplo: flujo marketplace

```graphql
query Buscar {
  buscarVuelos(input: {
    origen: "GYE"
    destino: "UIO"
    fecha: "2026-06-15T00:00:00Z"
    page: 1
    limit: 10
  }) {
    idVuelo
    numeroVuelo
    precioTotal
    asientosDisponibles
  }
}

mutation FlujoCompleto {
  registrarPasajero(input: {
    nombrePasajero: "Juan"
    apellidoPasajero: "Pérez"
    tipoDocumentoPasajero: "CEDULA"
    numeroDocumentoPasajero: "1720000000"
  }) {
    idPasajero
  }
}
```

## Ejecución local

```bash
cd Marketplace.GraphQL.Bff
dotnet run
```

Requisitos: MS Vuelos, MS Clientes y bus Reservas (middleware) levantados con las URLs configuradas.

## React Native

Configurar la URL del BFF en la app:

```
EXPO_PUBLIC_GRAPHQL_URL=https://localhost:7299/graphql
```

Enviar el JWT del login en cada request GraphQL vía header `Authorization`.
