# Microservicio de pedidos (Tareas 13 y 14)

## Carpetas
- DataAccessLayer: capa de datos (entidades y repositorio de MongoDB).
- BusinessLogicLayer: reglas (objetos de datos, validadores, servicio y AutoMapper).
- OrdersMicroservice.API: controlador, manejo de errores y configuración.

## Cómo ejecutarlo
Necesitas el SDK de .NET 8 y Docker Desktop.

1. `docker compose up -d`  (inicia MongoDB con un pedido de ejemplo)
2. `dotnet run --project OrdersMicroservice.API`
3. Abre http://localhost:5000/swagger

En `pruebas.http` están las consultas listas para probar.

## Notas
- Incluye crear, actualizar y eliminar (Tarea 14). Plan de pruebas: PLAN_DE_PRUEBAS.md.
- NuGet puede mostrar un aviso de seguridad sobre AutoMapper 13.0.1. Es la versión gratuita usada aquí.

## Validación de productos (sección 7)
Al crear o actualizar un pedido, cada producto se consulta en el microservicio de productos,
que debe estar encendido. Ajuste PRODUCTS_MICROSERVICE_NAME y PRODUCTS_MICROSERVICE_PORT
en OrdersMicroservice.API/Properties/launchSettings.json (por defecto localhost:8080).
En las pruebas, reemplace el productID de ejemplo por uno que exista en ese servicio.
