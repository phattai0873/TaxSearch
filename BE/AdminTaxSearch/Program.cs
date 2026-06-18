using AdminTaxSearch.Data;
using AdminTaxSearch.Services;
using AdminTaxSearch.Middleware;
using Microsoft.EntityFrameworkCore;
using Mscc.GenerativeAI;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using AdminTaxSearch.Options;

var builder = WebApplication.CreateBuilder(args);

// ----------------------------
// 1. Services
// ----------------------------
builder.Services.AddControllers();

// Bind JwtOptions từ appsettings.json
builder.Services.Configure<JwtOptions>(
    builder.Configuration.GetSection("JwtOptions")
);

var jwtConfig = builder.Configuration
    .GetSection("JwtOptions")
    .Get<JwtOptions>();

var key = Encoding.UTF8.GetBytes(jwtConfig.SecretKey);

// HTTP Client
builder.Services.AddHttpClient();
builder.Services.AddHttpClient<IFastScrapeService, FastScrapeService>();
builder.Services.AddMemoryCache();

// ✅ Add IHttpContextAccessor for TaxService privacy check
builder.Services.AddHttpContextAccessor();


// Đăng ký Service
builder.Services.AddScoped<ChatbotService>();
builder.Services.AddScoped<TaxService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IApikeyService, ApikeyService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<ILookupService, LookupService>();
builder.Services.AddScoped<UserService>();

// Authentication (JWT)
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtConfig.Issuer,
            ValidAudience = jwtConfig.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            // Map role claim properly
            RoleClaimType = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role"
        };
    });

// DbContext SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// CORS cho Angular
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:4200", "http://localhost:4300", "http://localhost:62107")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials());
});

// Gemini
builder.Services.AddSingleton<GoogleAI>(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    var apiKey = config["Gemini:ApiKey"];
    return new GoogleAI(apiKey);
});

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// ----------------------------
// 2. Build app
// ----------------------------
var app = builder.Build();

// ----------------------------
// 3. Middleware
// ----------------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();

app.UseHttpsRedirection();

// Authentication + API Key
app.UseAuthentication();
app.UseApiKeyAuthentication();   // PHẢI sau UseAuthentication()
app.UseAuthorization();

app.MapControllers();

app.Run();
