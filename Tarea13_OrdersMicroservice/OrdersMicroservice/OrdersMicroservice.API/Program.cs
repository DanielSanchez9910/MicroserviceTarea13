using BusinessLogicLayer;
using BusinessLogicLayer.HttpClients;
using DataAccessLayer;
using OrdersMicroservice.API.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDataAccessLayer(builder.Configuration);
builder.Services.AddBusinessLogicLayer(); // incluye FluentValidation y AutoMapper

// Cliente del microservicio de productos (dirección por variables de entorno).
string productsHost = Environment.GetEnvironmentVariable("PRODUCTS_MICROSERVICE_NAME") ?? "localhost";
string productsPort = Environment.GetEnvironmentVariable("PRODUCTS_MICROSERVICE_PORT") ?? "8080";
builder.Services.AddHttpClient<ProductsMicroserviceClient>(client =>
{
    client.BaseAddress = new Uri($"http://{productsHost}:{productsPort}");
    client.Timeout = TimeSpan.FromSeconds(10);
});

// Cliente del microservicio de usuarios.
string usersHost = Environment.GetEnvironmentVariable("USERS_MICROSERVICE_NAME") ?? "localhost";
string usersPort = Environment.GetEnvironmentVariable("USERS_MICROSERVICE_PORT") ?? "9090";
builder.Services.AddHttpClient<UsersMicroserviceClient>(client =>
{
    client.BaseAddress = new Uri($"http://{usersHost}:{usersPort}");
    client.Timeout = TimeSpan.FromSeconds(10);
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, "OrdersMicroservice.API.xml")));

// 4200 es el puerto del frontend en Angular.
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();
app.UseCors();
app.MapControllers();

app.Run();
