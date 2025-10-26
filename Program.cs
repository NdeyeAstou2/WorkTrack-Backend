using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using WorkTrackAPI.Data;
using WorkTrackAPI.Mapping;
using WorkTrackAPI.Models;
using WorkTrackAPI.Services;
using BCrypt.Net;

var builder = WebApplication.CreateBuilder(args);

// 🔧 Configuration des services
builder.Services.AddControllers();

// 🔗 Connexion à PostgreSQL
builder.Services.AddDbContext<WorkTrackContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// 🧭 AutoMapper pour DTOs
builder.Services.AddAutoMapper(typeof(MappingProfile));

// 🔐 Injection du service JWT
builder.Services.AddScoped<JwtService>();

// 🔐 Authentification JWT
var jwtSettings = builder.Configuration.GetSection("Jwt");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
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
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings["Key"] ?? throw new InvalidOperationException("JWT Key is missing"))
            )
        };
    });

// 📦 Swagger avec support JWT
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Entrez votre token JWT ici : Bearer {votre_token}"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

var app = builder.Build();

// 🔧 Pipeline HTTP
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// 👤 Ajout d’un utilisateur de test
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<WorkTrackContext>();

    if (!context.Utilisateurs.Any(u => u.NomUtilisateur == "amine"))
    {
        var utilisateur = new Utilisateur
        {
            NomUtilisateur = "amine",
            Email = "amine@example.com",
            Roles = "Parent,Apprenant,Administration,Enseignant,ResponsablePedagogique",
            MotDePasseHash = BCrypt.Net.BCrypt.HashPassword("123456")
        };

        context.Utilisateurs.Add(utilisateur);
        context.SaveChanges();
    }
}

app.Run();
