using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 🔹 Adicionar controllers
builder.Services.AddControllers();

// 🔹 Swagger (interface pra testar API)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 🔹 Banco de dados em memória
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("AirlinesDB"));

var app = builder.Build();

// 🔹 Configuração do Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 🔹 Middleware padrão
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();