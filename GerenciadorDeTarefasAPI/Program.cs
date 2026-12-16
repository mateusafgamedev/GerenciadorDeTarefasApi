using GerenciadorDeTarefasAPI.Common;
using GerenciadorDeTarefasAPI.Data;
using GerenciadorDeTarefasAPI.Data.Seed;
using GerenciadorDeTarefasAPI.Dtos.Respostas;
using GerenciadorDeTarefasAPI.Entity;
using GerenciadorDeTarefasAPI.Middleware;
using GerenciadorDeTarefasAPI.Services.Usuario;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers(options =>
{
    options.ModelBindingMessageProvider.SetNonPropertyAttemptedValueIsInvalidAccessor(
       valor => $"O valor '{valor}' não é válido.");
    options.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor(
        (valor, campo) => $"O valor '{valor}' não é válido para {campo}.");
    options.ModelBindingMessageProvider.SetMissingRequestBodyRequiredValueAccessor(
        () => "O corpo da requisição é obrigatório.");
})
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()))
    .ConfigureApiBehaviorOptions(options =>
    {
       
        options.InvalidModelStateResponseFactory = context =>
        {
            //var response = new ApiResponse<object>
            //{
            //    Status = false,
            //    Message = "Verifique os campos informados.",
            //    Erros = context.ModelState
            //    .Where(e => e.Value?.Errors.Count > 0)
            //    .ToDictionary(
            //        e => e.Key,
            //        e => e.Value!.Errors.Select(err => err.ErrorMessage).Take(1).ToList())
            //};

            //return new BadRequestObjectResult(response);

            // Se o JSON do corpo não pôde ser lido, os outros erros são só consequência disso
            var errosDeJson = context.ModelState
                .Where(e => e.Key.StartsWith("$.") && e.Value?.Errors.Count > 0)
                .ToDictionary(
                    e => e.Key[2..],
                    e => new List<string> { "O valor informado não é válido para este campo." });

            var erros = errosDeJson.Count > 0
                ? errosDeJson
                : context.ModelState
                    .Where(e => e.Value?.Errors.Count > 0)
                    .ToDictionary(
                        e => e.Key,
                        e => e.Value!.Errors.Select(err => err.ErrorMessage).Take(1).ToList());

            var response = new ApiResponse<object>
            {
                Status = false,
                Message = "Verifique os campos informados.",
                Erros = erros
            };

            return new BadRequestObjectResult(response);

        };
    });

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options => 
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

builder.Services.AddScoped<IUsuarioService, UsuarioService>();

builder.Services.AddIdentityCore<UsuarioEntity>(options =>
{
    //Configuração de Senha
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireDigit = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 8;
    options.Password.RequiredUniqueChars = 4;

    options.User.RequireUniqueEmail = true;


}).AddRoles<IdentityRole<Guid>>()
.AddEntityFrameworkStores<AppDbContext>()
.AddSignInManager()
.AddDefaultTokenProviders()
.AddErrorDescriber<IdentityErrorDescriberPtBr>();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();


builder.Services.Configure<AdminOptions>(builder.Configuration.GetSection("Admin"));
builder.Services.AddScoped<SeedRoles>();
builder.Services.AddScoped<AdminSeed>();



var app = builder.Build();

app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapScalarApiReference();
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<SeedRoles>().InicializarRolesAsync();
    await scope.ServiceProvider.GetRequiredService<AdminSeed>().CriarAdminAsync();
}

app.Run();
