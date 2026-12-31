using nuevaApiAspNet.services;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using nuevaApiAspNet.models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using nuevaApiAspNet.DTOs;
using nuevaApiAspNet.validators;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddCors(options =>
{
    options.AddPolicy("ventas", policy =>
    {
        policy.WithOrigins("http://localhost:4200").AllowAnyMethod().AllowAnyHeader().AllowCredentials();
    });
});

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<TokenService>();
builder.Services.AddScoped<ImagenService>();
builder.Services.AddScoped<IAtributoService, AtributoService>();
var connection = builder.Configuration.GetConnectionString("PostgresConnection");
builder.Services.AddDbContext<GeneralContext>(options =>
{
    options.UseNpgsql(connection);
});
builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<IValidator<CategoriaDto>, ValidatorCategoria>();
builder.Services.AddScoped<IValidator<ProductoDto>, ValidatorProducto>();
builder.Services.AddScoped<IPasswordHasher<usuario>, PasswordHasher<usuario>>();
builder.Services.AddScoped<IProductoService, ProductoService>();
var hasher = new PasswordHasher<usuario>();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            RoleClaimType = "rol",
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)),
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapPost("/registrarse", async (RegisterRequest request, IPasswordHasher<usuario> hasher, GeneralContext context) =>
{
    var user = await context.Usuarios.AnyAsync(usuar => usuar.NombreUsuario == request.nombreUsuario);
    if (user == true) 
        return Results.Conflict("el usuario ya existe");

    if (request.nombreUsuario == "" || request.Password == "" || request.Rol == "")
    {
        Console.WriteLine("adadad");
        Console.WriteLine("usuario: " + request.nombreUsuario);
        Console.WriteLine("contraseña: " + request.Password);
        Console.WriteLine("rol: " + request.Rol);
        return Results.Conflict("uno o varios datos estan vacios");
    }

    var nuevo = new usuario
    {
        NombreUsuario = request.nombreUsuario,
        Rol = request.Rol
    };
    nuevo.PasswordHash = hasher.HashPassword(nuevo, request.Password);
    nuevo.PasswordHash = nuevo.PasswordHash.Substring(0, 60);
    Console.WriteLine(nuevo.PasswordHash);
    context.Usuarios.Add(nuevo);
    await context.SaveChangesAsync();
    return Results.Created($"/usuarios/{nuevo.usuarioId}", new { nuevo.usuarioId, nuevo.NombreUsuario });
});

app.MapPost("/login", (LoginRequest request, TokenService tokens, IPasswordHasher<usuario> hasher, GeneralContext usu) =>
{
    var user = usu.Usuarios.FirstOrDefault(element => element.NombreUsuario == request.nombreUsuario);
    if (user == null) return Results.BadRequest("el usuario o la contraseña son incorrectos o estan vacios");
    var resultado = hasher.VerifyHashedPassword(
        user, user.PasswordHash, request.Password);

    if (resultado == PasswordVerificationResult.Failed)
        return Results.Unauthorized();

    return Results.Ok(new { code = tokens.generarToken(user), username = user.NombreUsuario, rol = user.Rol});
});

app.UseHttpsRedirection();
app.UseCors("ventas");

app.UseAuthentication();
app.UseAuthorization();
//justo antes de mapControllers
app.UseStaticFiles();
app.MapControllers();

app.Run();
public record RegisterRequest(string nombreUsuario, string Password, string Rol);
public record LoginRequest(string nombreUsuario, string Password, string Rol);
