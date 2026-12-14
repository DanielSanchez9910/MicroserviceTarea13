# Microservicio de pedidos (Tarea 13)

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
- Crear, actualizar y eliminar están en el servicio; sus direcciones en la API son la Tarea 14.
- NuGet puede mostrar un aviso de seguridad sobre AutoMapper 13.0.1. Es la versión gratuita usada aquí.
