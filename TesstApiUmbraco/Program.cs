using Data.Dapper;
using Data.Data;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args); //vad är args

builder.Services.AddCors(o =>
    o.AddPolicy("AllowWeb", p => p
        .WithOrigins("http://localhost:5173") // Vite/React
        .AllowAnyHeader()
        .AllowAnyMethod()
    )
);

// Add services to the container.
builder.Services.AddSingleton<ISqlConnectionFactory, SqlConnectionFactory>();
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient();


var app = builder.Build();
app.UseCors("AllowWeb");
var asm = typeof(Data.Data.SchemaUpgrade).Assembly;
Data.Data.SchemaUpgrade.Run(app.Configuration, app.Environment, asm, "Data.Migrations.DbUp.");


// Använder SQL Server databas i produktion

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
