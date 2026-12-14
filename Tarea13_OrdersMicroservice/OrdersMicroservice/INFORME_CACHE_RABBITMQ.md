# Informe: caché de productos con eventos de RabbitMQ

## Consumidores
- `ProductUpdateConsumer` y `ProductDeletionConsumer`, sobre una base común (`RabbitMQConsumer`).
- Intercambio `products.headers.exchange` de tipo headers. Cada cola se liga al encabezado
  `event` = `product.update` o `product.delete`.
- Colas e intercambios duraderos, confirmación manual y hasta 10 mensajes pendientes por consumidor.
  Se pueden ejecutar varias instancias que comparten las colas.

## Caché
- `ProductCache` concentra el acceso a Redis. Clave: `product:{ProductID}`.
- Actualización: guarda los datos nuevos. Eliminación: borra la entrada.
- El cliente de productos lee primero la caché; si no está, consulta la API y la guarda.
- Vencimiento de 300 segundos: si se pierde un aviso, el dato desactualizado dura como máximo 5 minutos.

## Errores y registros
| Caso | Qué pasa |
|---|---|
| Mensaje mal formado o sin ProductID | Se registra y va a la cola `orders.products.dead` |
| Redis no disponible | Se registra; el servicio sigue y consulta la API |
| RabbitMQ no disponible al arrancar | Reintenta cada 5 s sin detener la API |

## Retos y casos límite
- Mensaje de actualización incompleto: se borra la entrada en lugar de guardar datos a medias.
- Mensajes repetidos: no causan problema, guardar o borrar dos veces da el mismo resultado.
- Mensajes fuera de orden o fallo de Redis al borrar: el vencimiento limita el dato viejo a 5 minutos.

## Pruebas propuestas
1. Publicar `product.update` y revisar en Redis la clave `product:{id}` y su vencimiento.
2. Publicar `product.delete` y comprobar que la clave ya no existe.
3. Enviar un texto que no sea JSON y revisar la cola de mensajes fallidos.
