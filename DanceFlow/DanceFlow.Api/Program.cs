// Mariana Alejandra López Rodríguez 2026-0911

using System.Text.Json.Serialization;
using DanceFlow.Business.Exceptions;
using DanceFlow.Business.Services;
using DanceFlow.Data;
using DanceFlow.Data.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<DanceFlowDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DanceFlowDb")));

builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IDanceClassRepository, DanceClassRepository>();
builder.Services.AddScoped<IInscriptionRepository, InscriptionRepository>();

builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<IDanceClassService, DanceClassService>();
builder.Services.AddScoped<IInscriptionService, InscriptionService>();

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Las reglas de negocio que fallan se devuelven como 400 con el mensaje
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (BusinessException ex)
    {
        context.Response.StatusCode = 400;
        await context.Response.WriteAsJsonAsync(new { error = ex.Message });
    }
});

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();