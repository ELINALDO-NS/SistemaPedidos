using Microsoft.EntityFrameworkCore;
using SistemaPedidos.Data;

var builder = WebApplication.CreateBuilder(args);

// 🔌 REGISTRO DO BANCO DE DADOS: Necessário para o EF Core rodar as Migrations!
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

app.MapGet("/", () => "Sistema de Pedidos Rodando!");

app.Run();