using DinoZoo.Api.Data;
using DinoZoo.Api.Services;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options =>
     {
         options.JsonSerializerOptions.Converters.Add(
             new JsonStringEnumConverter());
     });
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "String de conexão não encontrada.");

builder.Services.AddDbContext<DinoZooContext>(options =>
    options.UseSqlServer(connectionString)
    .UseSeeding((context, _) =>
    {
        CatalogoSeed.Inicializar((DinoZooContext)context);
        if (builder.Environment.IsDevelopment())
        {
            var nomeZoo = builder.Configuration
                .GetValue<string>("Desenvolvimento:NomeZoo")
                ?? throw new InvalidOperationException(
                    "Nome do zoológico de desenvolvimento não configurado.");

            ZooDesenvolvimentoSeed.Inicializar((DinoZooContext)context, nomeZoo);
        }
    }));

builder.Services.AddScoped<ICatalogoService, CatalogoService>();
builder.Services.AddScoped<IRecintoService, RecintoService>();
builder.Services.AddScoped<IDinossauroService, DinossauroService>();

if (builder.Environment.IsDevelopment())
{
    builder.Services.AddScoped<IZooAtualService, ZooAtualDevService>();
}

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
