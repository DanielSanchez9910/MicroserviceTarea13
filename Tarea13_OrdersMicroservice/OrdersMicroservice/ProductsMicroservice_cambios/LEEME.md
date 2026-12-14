# Parte 1: microservicio de productos
Estos archivos van en su proyecto de productos (no se incluye aquí su código).

1. Instale la librería: `dotnet add package RabbitMQ.Client --version 6.8.1`
2. Copie los tres archivos .cs y ajuste el espacio de nombres.
3. En Program.cs: `builder.Services.AddSingleton<IProductEventsPublisher, ProductEventsPublisher>();`
4. En ProductsService, reciba `IProductEventsPublisher _publisher` en el constructor y, en DeleteProduct,
   publique solo si el borrado fue exitoso. Ejemplo (adapte los nombres):

```csharp
bool deleted = await _productsRepository.DeleteProduct(productID);
if (deleted)
    _publisher.PublishDeleted(new ProductDeletionMessage(productID, product.ProductName, DateTime.UtcNow));
return deleted;
```
`product` es el producto que se consulta antes de borrarlo.

Si ya tiene un publicador para las actualizaciones, use el mismo nombre de intercambio (exchange)
en la variable RABBITMQ_PRODUCTS_EXCHANGE, en los dos servicios, y el mismo tipo de intercambio.

## Prueba
Con `docker compose up -d`, encienda los dos servicios y elimine un producto. En la consola de pedidos
debe verse "Producto eliminado". El panel de RabbitMQ está en http://localhost:15672 (guest / guest, solo para pruebas).
