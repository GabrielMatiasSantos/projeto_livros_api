using livros_api.Banco_de_dados;
using livros_api.Servicos;
using livros_api.Servicos.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.Filters;
using System.Text;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.

string pastaProjeto = builder.Environment.ContentRootPath;

builder.Services.AddDbContext<LivrosContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("Conexao")!.Replace("|DataDirectory|", pastaProjeto));
});

builder.Services.AddScoped<IAutores, AutoresServico>();
builder.Services.AddScoped<IEditoras, EditorasServico>();
builder.Services.AddScoped<ILivros, LivrosServico>();
builder.Services.AddScoped<IAdministradores, AdministradoresServico>();
builder.Services.AddScoped<ILogin, LoginServico>();
builder.Services.AddScoped<ILogs, LogsServico>();


builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme
    {
        Description = "Autenticação JWT",
        In = ParameterLocation.Header,
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey
    });

    options.OperationFilter<SecurityRequirementsOperationFilter>();
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>

  options.TokenValidationParameters = new TokenValidationParameters
  {
      ValidateIssuerSigningKey = true,
      IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration.GetSection("AppSettings:Token").Value!)),
      ValidateAudience = false,
      ValidateIssuer = false
  }
);


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
