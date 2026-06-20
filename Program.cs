using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.CognitiveServices.Speech.Transcription;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Silent_Voice.Data;
using Silent_Voice.Helpers;
using Silent_Voice.Services.Implementations;
using Silent_Voice.Services.Interfaces;
using System.Text;
using static System.Net.WebRequestMethods;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddOpenApi();


var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    connectionString = "Server=tcp:s-v.database.windows.net,1433;Initial Catalog=SilentVoiceDB;Persist Security Info=False;User ID=Khaled_Badreldin;Password=kh@123456;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";
}

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));


var jwtSettings = builder.Configuration.GetSection("Jwt");

var secretKey = jwtSettings["SecretKey"];
var issuer = jwtSettings["Issuer"] ?? "SilentVoiceAPI";
var audience = jwtSettings["Audience"] ?? "SilentVoiceClients";
var expiry = jwtSettings["ExpiryMinutes"] ?? "1440";

if (string.IsNullOrWhiteSpace(secretKey))
{
    secretKey = "THIS_IS_DEV_SECRET_KEY_CHANGE_ME";
}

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

        ValidIssuer = issuer,
        ValidAudience = audience,

        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(secretKey)
        )
    };
});


builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IVoiceService, VoiceService>();
builder.Services.AddScoped<ISignService, SignService>();
builder.Services.AddHttpClient<ITranslationService, TranslationService>();
builder.Services.AddScoped<JwtHelper>();

builder.Services.AddHttpClient();


var app = builder.Build();


app.UseExceptionHandler("/error");

app.Map("/error", (HttpContext context) =>
{
    var exception =
        context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()
        ?.Error;

    return Results.Json(new
    {
        message = exception?.Message,
        inner = exception?.InnerException?.Message,
        type = exception?.GetType().Name
    });
});


app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();


app.MapControllers();
app.MapOpenApi();
app.MapScalarApiReference();

app.Run();