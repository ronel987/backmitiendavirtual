using apimitiendavirtual.Models;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;
using System.Text.Json.Serialization;
using System.Text.Json;
var MyAllowSpecificationOrigins = "Permisos";
var builder = WebApplication.CreateBuilder(args);

//Agregada
builder.Services.AddCors(options =>
{
 options.AddPolicy(name: MyAllowSpecificationOrigins,
 policy =>
 {
 policy.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin();
 });
});
// Add services to the container.
// Configure controllers to ignore reference cycles (prevents JSON serialization errors for swagger)
builder.Services.AddControllers()
 .AddJsonOptions(opts =>
 {
 opts.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
 });

var connectionString = builder.Configuration.GetConnectionString("TiendaVirtualDBConn");

if (string.IsNullOrWhiteSpace(connectionString))
{
 // Fallback for development when no connection string is configured
 builder.Services.AddDbContext<TiendaVirtualDbContext>(options =>
 options.UseInMemoryDatabase("TiendaVirtualDevDb"));
}
else
{
 //registrar el contexto y la cadena de conexion("TiendaVirtualDBConn")
 builder.Services.AddDbContext<TiendaVirtualDbContext>(option =>
 option.UseMySql(
 connectionString,
 // Pomelo automáticamente detecta la versión de tu servidor MySQL.
 ServerVersion.AutoDetect(connectionString),
 // Opcional: Configuraciones adicionales, si las necesitas.
 mysqlOptions =>
 {
 mysqlOptions.EnableRetryOnFailure();
 }

));
}

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
 app.UseDeveloperExceptionPage();

 app.Use(async (context, next) =>
 {
 try
 {
 await next();
 }
 catch (Exception ex)
 {
 var logger = app.Services.GetRequiredService<ILogger<Program>>();
 logger.LogError(ex, "Unhandled exception caught by middleware");

 context.Response.StatusCode =500;
 context.Response.ContentType = "application/json";

 var payload = new
 {
 error = ex.Message,
 exception = ex.GetType().FullName,
 stackTrace = ex.StackTrace
 };

 await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
 }
 });

 app.UseSwagger();
 app.UseSwaggerUI();
}

app.UseHttpsRedirection();
//Agregada
app.UseCors(MyAllowSpecificationOrigins);
app.UseAuthorization();
app.MapControllers();
app.Run();
