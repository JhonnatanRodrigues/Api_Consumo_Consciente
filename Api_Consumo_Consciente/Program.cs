using Api_Consumo_Consciente.Repository.Contexto;
using Api_Consumo_Consciente.Repository.Contexto.Interceptors;
using Microsoft.OpenApi.Models;
using Microsoft.EntityFrameworkCore;
using Api_Consumo_Consciente.SharedKernel.Middlewares;
using Api_Consumo_Consciente.Configs;
using Api_Consumo_Consciente.SharedKernel.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Controllers
builder.Services.AddControllers();


// Configurações de acordo com o ambiente - mudar no ambientelaunch
builder.Configuration
       .SetBasePath(Directory.GetCurrentDirectory())
       .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
       .AddEnvironmentVariables();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

//Autenticação
var key = Encoding.ASCII.GetBytes(Settings.Secret);
builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
    .AddJwtBearer(x =>
    {
        x.RequireHttpsMetadata = false;
        x.SaveToken = true;
        x.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),

            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true
        };
    });

builder.Services
       .AddEntityFrameworkMySql()
       .AddEntityFrameworkProxies();

builder.Services.AddDbContext<ContextoBanco>((sp, options) =>
{
    options.UseMySql(builder.Configuration.GetConnectionString("DefaultConnection"),
                     ServerVersion.Parse("8.0.36-mysql"),
                     mySqlOptions => mySqlOptions.EnableStringComparisonTranslations())
           .UseLazyLoadingProxies()
           .AddInterceptors(sp.GetRequiredService<SessionSaveChangesInterceptor>());
});

//Injeção de idependencia
builder.IdiManual();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Minha API",
        Version = "v1"
    });
});

var app = builder.Build();


app.UseMiddleware<UserMiddleware>();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Minha API v1");
});

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthentication(); 

app.UseAuthorization();

app.MapControllers();

app.Run();
