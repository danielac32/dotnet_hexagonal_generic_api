 
using Microsoft.EntityFrameworkCore;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using api_generic.Infrastructure.Persistence;
using api_generic.Infrastructure.Repositories;
using api_generic.Infrastructure.Services;
using api_generic.Application.UseCases;
using api_generic.seeder;
using api_generic.Infrastructure.Services;
var builder = WebApplication.CreateBuilder(args);

// ================================
// 🔐 Cargar configuración desde appsettings.json
// ================================

var host = builder.Configuration.GetSection("AllowedHosts");
var urls = builder.Configuration["Urls"] ?? "http://localhost:5288";


// ================================
// 🛠️ Configurar servicios
// ================================

builder.WebHost.UseUrls(urls);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=app.db")
);

builder.Services.AddControllers();

var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]!);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

builder.Services.AddAuthorization();
 
builder.Services.AddScoped<PasswordService>();
builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<LoginUserUseCase>();
builder.Services.AddScoped<RegisterUserUseCase>();
builder.Services.AddScoped<UsersUseCase>();
builder.Services.AddScoped<Seeder>();
builder.Services.AddScoped<ApiResponseService>();
/*
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<ApiResponseService>();
builder.Services.AddScoped<Seeder>();
builder.Services.AddScoped<DireccionRepository>();
builder.Services.AddScoped<CargoRepository>();
builder.Services.AddScoped<RoleRepository>();
builder.Services.AddScoped<DireccionCargoRolService>();
builder.Services.AddScoped<OracleDb>();
**/
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();
app.MapControllers();

app.Run();