# Plan de pruebas manuales

Inicie MongoDB y la API (ver README.md). Use Swagger (http://localhost:5000/swagger),
Postman o el archivo pruebas.http. Ejecute los casos en este orden.

| N.º | Caso | Petición | Resultado esperado |
|---|---|---|---|
| 1 | Crear pedido válido | POST /api/orders | 201, pedido creado y dirección en el encabezado Location |
| 2 | Consultar el creado | GET de la dirección recibida | 200, total = precio x cantidad |
| 3 | Crear sin productos | POST con orderItems vacío | 400 |
| 4 | Crear con cantidad 0 | POST con quantity 0 | 400 |
| 5 | Actualizar | PUT /api/orders/{id}, mismo id en el cuerpo | 200, total recalculado |
| 6 | Ids distintos | PUT con otro orderID en el cuerpo | 400 |
| 7 | Actualizar inexistente | PUT con un id que no existe (en ambos sitios) | 404 |
| 8 | Eliminar | DELETE /api/orders/{id} | 200, true |
| 9 | Eliminar otra vez | DELETE con el mismo id | 404 |
| 10 | Id vacío | DELETE /api/orders/00000000-0000-0000-0000-000000000000 | 400 |
| 11 | Id mal escrito | DELETE /api/orders/abc | 400 |
| 12 | Base de datos apagada | `docker compose stop` y luego un POST válido | 500 |

Ejemplo con curl (caso 1):

    curl -i -X POST http://localhost:5000/api/orders -H "Content-Type: application/json" -d '{"userID":"22222222-2222-2222-2222-222222222222","orderDate":"2026-12-14T15:00:00Z","orderItems":[{"productID":"33333333-3333-3333-3333-333333333333","unitPrice":25,"quantity":2}]}'

## Validación de productos
Use en los casos 1 a 11 un productID que exista en el microservicio de productos.

| N.º | Caso | Resultado esperado |
|---|---|---|
| 13 | POST con un productID que no existe | 400, indica el producto |
| 14 | PUT con un productID que no existe | 400, el pedido no cambia |
| 15 | POST con el microservicio de productos apagado | 500, no se guarda el pedido |
