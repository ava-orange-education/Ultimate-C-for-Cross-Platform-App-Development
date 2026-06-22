using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection; // Add this using directive
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models; // Add this using directive if not present
using System.Text;
using PoCJwt;

var builder = WebApplication.CreateBuilder(args);

// Bind JWT options
var jwtSection = builder.Configuration.GetSection("Jwt");
var issuer = jwtSection["Issuer"];
var audience = jwtSection["Audience"];
var key = jwtSection["Key"];


builder.Services.AddSingleton(new TokenOptions
{
    Issuer = issuer!,
    Audience = audience!,
    Key = key!,
    AccessTokenLifetime = TimeSpan.FromMinutes(15)
});
builder.Services.AddSingleton<ITokenService, TokenService>();


// Add Authentication + Authorization
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = issuer,

            ValidateAudience = true,
            ValidAudience = audience,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key!)),

            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(2) // small tolerance for clock drift
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer(); 

// ...
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "PoCJwt API",
        Version = "v1",
        Description = "Proof of Concept for JWT authentication"
    });

    // Add Bearer security definition
    var securityScheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Description = "Enter a valid JWT Bearer token",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Reference = new OpenApiReference
        {
            Type = ReferenceType.SecurityScheme,
            Id = "Bearer"
        }
    };

    options.AddSecurityDefinition("Bearer", securityScheme);

    // Require Bearer token by default (applies to protected endpoints)
    var securityRequirement = new OpenApiSecurityRequirement
    {
        {
            securityScheme,
            Array.Empty<string>()
        }
    };
    options.AddSecurityRequirement(securityRequirement);
});


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();   // must come before UseAuthorization
app.UseAuthorization();

app.MapControllers();

app.MapPost("/auth/login", (LoginRequest req, ITokenService tokens) =>
{
    // Demo validation: replace with a real user check
    var isValid = req.UserName == "demo" && req.Password == "P@ssw0rd!";
    if (!isValid) return Results.Unauthorized();

    var jwt = tokens.CreateAccessToken(userId: "u-1001", userName: req.UserName, roles: new[] { "Reader" });
    return Results.Ok(new LoginResponse(jwt));
});

app.Run();