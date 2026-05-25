using Microsoft.EntityFrameworkCore;
using TarefasAPI.Application.Services;
using TarefasAPI.Application.Services.Interfaces;
using TarefasAPI.Domain.Repositories;
using TarefasAPI.Infraestructure.Data;
using TarefasAPI.Infraestructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

builder.Services.AddScoped<ITarefaRepository, TarefaRepository>();
builder.Services.AddScoped<ITarefaService, TarefaService>();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "TarefasAPI v1");
    });
}

app.UseHttpsRedirection();

app.UseAuthorization(); //  Ativa sistema de autenticação/autorização -> ex: permite [Authorize] como annotation na Controller

app.MapControllers();

app.Run();
