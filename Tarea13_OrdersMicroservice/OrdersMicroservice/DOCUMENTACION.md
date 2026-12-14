# Datos del producto en los pedidos

## Cambios
- **OrderItemResponse** tiene dos campos nuevos: `ProductName` (nombre) y `Category` (categoría).
- **OrderMappingProfile** copia esos dos campos desde `ProductDTO`. No copia el precio,
  porque el pedido conserva el precio con el que se hizo.

## Cómo se comunican los microservicios
1. El servicio de pedidos usa `ProductsMicroserviceClient`, que envía
   `GET /api/products/search/product-id/{productID}` al servicio de productos.
2. Cada producto se consulta una sola vez por petición.
3. Con los datos recibidos se completan el nombre y la categoría. No se guardan en MongoDB.

## Manejo de errores
| Situación | Al consultar pedidos | Al crear o actualizar |
|---|---|---|
| El producto no existe | Muestra "Información del producto no disponible" | 400, no guarda |
| El servicio de productos falla | Muestra los pedidos con ese mismo texto | 500, no guarda |

## Pruebas
- Consultar pedidos (todos, por id, por producto y por fecha): cada producto trae nombre y categoría.
- Crear y actualizar: la respuesta trae nombre y categoría.
- Apagar el servicio de productos y consultar: responde 200 con el texto de no disponible.

# Datos del usuario en los pedidos
- **OrderResponse** incluye `UserPersonName` (nombre) y `Email` (correo).
- `UsersMicroserviceClient` consulta `GET /api/users/{userID}`, una vez por usuario en cada petición.
- Se completa al crear, actualizar y consultar pedidos. No se guarda en MongoDB.
- Si el usuario no existe o el servicio falla, el pedido se responde igual, con el texto
  "Información del usuario no disponible" y sin correo.
- Puerto por defecto: 9090 (variables USERS_MICROSERVICE_NAME y USERS_MICROSERVICE_PORT).
