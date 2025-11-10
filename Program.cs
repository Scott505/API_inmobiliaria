using Microsoft.EntityFrameworkCore;
using ApiNet.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Security.Claims;

/* // Generar un hash de una clave actualizar BD

static void Main()
{
    string clavehash = BCrypt.Net.BCrypt.HashPassword("clave123");
    Console.WriteLine(clavehash);
}
    Main();*/

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<DataContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))
    )
);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    var secreto = builder.Configuration["TokenJWT:SecretKey"];
    if (string.IsNullOrEmpty(secreto))
        throw new Exception("La clave secreta para JWT no está configurada.");

    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["TokenJWT:Issuer"],
        ValidAudience = builder.Configuration["TokenJWT:Audience"],
        IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
            System.Text.Encoding.UTF8.GetBytes(secreto)),
        NameClaimType = ClaimTypes.NameIdentifier


    };
});


builder.Services.AddControllers();

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();


app.MapControllers();

app.Run();
