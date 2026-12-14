# Tarea 43: canalización de pedidos (dev, qa, uat, staging y prod)

## 1. Cambiar valores
En `azure-pipelines.yml`, reemplace los valores en MAYÚSCULAS.

## 2. Ambientes
Pipelines > Environments: crear dev, qa, uat, staging y prod (si ya existen, se reutilizan).

## 3. Grupos de variables
Pipelines > Library > + Variable group. Crear `orders-dev`, `orders-qa`, `orders-uat`,
`orders-staging` y `orders-prod`, cada uno con (ajuste los valores a su clúster):

| Variable | Ejemplo |
|---|---|
| MONGO_HOST | mongodb |
| MONGO_PORT | 27017 |
| REDIS_HOST | redis |
| REDIS_PORT | 6379 |
| RABBITMQ_HOST | rabbitmq |
| RABBITMQ_PORT | 5672 |
| RABBITMQ_USER | guest |
| RABBITMQ_PASSWORD (marcar como secreta, con el candado) | la de su RabbitMQ |
| PRODUCTS_MICROSERVICE_NAME | products-microservice |
| PRODUCTS_MICROSERVICE_PORT | 8080 |
| USERS_MICROSERVICE_NAME | users-microservice |
| USERS_MICROSERVICE_PORT | 9090 |
| REPLICAS | 1 (2 en prod) |

MongoDB, Redis, RabbitMQ, productos y usuarios deben existir en cada namespace (o use su
dirección completa, por ejemplo `redis.dev.svc.cluster.local`). Este proyecto no los instala.

## 4. Repositorio y ramas
Suba los cambios a `dev` y cree desde ahí las ramas:

    for r in qa uat staging prod; do git branch $r; git push -u origin $r; done

En PowerShell: `foreach ($r in "qa","uat","staging","prod") { git branch $r; git push -u origin $r }`

Luego Pipelines > New pipeline > Azure Repos Git > existing YAML > `azure-pipelines.yml`.
La primera vez autorice (Permit) las conexiones, ambientes y grupos de variables.

## Cómo funciona
Build y Test corren en todas las ramas; solo se despliega el ambiente de la rama.
Comprobar: `kubectl get pods,services -n qa`
