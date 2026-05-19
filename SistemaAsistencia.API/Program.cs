using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using SistemaAsistencia.API.Filters;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirTodo", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var jwtKey = builder.Configuration["Jwt:Key"] ?? "FaltaConfigurarLaLlaveEnAppSettings!";
var keyBytes = Encoding.UTF8.GetBytes(jwtKey);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(keyBytes)
        };
    });

builder.Services.AddValidatorsFromAssemblyContaining<Program>();

builder.Services.AddControllers(options =>
{
    options.Filters.Add<ValidationFilterAttribute>();
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<SistemaAsistencia.API.Repositories.IRepositorioAsistencia, SistemaAsistencia.API.Repositories.RepositorioAsistencia>();
builder.Services.AddScoped<SistemaAsistencia.API.Services.IAsistenciaService, SistemaAsistencia.API.Services.AsistenciaService>();
builder.Services.AddScoped<SistemaAsistencia.API.Repositories.IRepositorioAuth, SistemaAsistencia.API.Repositories.RepositorioAuth>();
builder.Services.AddScoped<SistemaAsistencia.API.Services.IAuthService, SistemaAsistencia.API.Services.AuthService>();
builder.Services.AddScoped<SistemaAsistencia.API.Repositories.IRepositorioEmpleados, SistemaAsistencia.API.Repositories.RepositorioEmpleados>();
builder.Services.AddScoped<SistemaAsistencia.API.Services.IEmpleadoService, SistemaAsistencia.API.Services.EmpleadoService>();
builder.Services.AddScoped<SistemaAsistencia.API.Repositories.IRepositorioCatalogos, SistemaAsistencia.API.Repositories.RepositorioCatalogos>();
builder.Services.AddScoped<SistemaAsistencia.API.Services.ICatalogoService, SistemaAsistencia.API.Services.CatalogoService>();

var app = builder.Build();

app.UseMiddleware<SistemaAsistencia.API.Middlewares.GlobalExceptionHandler>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("PermitirTodo");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();