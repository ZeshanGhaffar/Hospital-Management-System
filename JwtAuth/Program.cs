using JwtAuth.Data;
using JwtAuth.Services.Implementations;
using JwtAuth.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// =====================
// DATABASE CONFIG
// =====================

builder.Services.AddDbContext<HospitalManagementSContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// =====================
// SERVICES
// =====================

builder.Services.AddScoped<IPatientService, PatientService>();
builder.Services.AddScoped<IDoctorService, DoctorService>();
builder.Services.AddScoped<IScheduleService, ScheduleService>();
builder.Services.AddScoped<ISlotService, SlotService>();
builder.Services.AddScoped<ISpecializationService, SpecializationService>();
builder.Services.AddScoped<IStaffService, StaffService>();
builder.Services.AddScoped<INurseService, NurseService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IActivityLogService, ActivityLogService>();

// =====================
// JWT AUTHENTICATION
// =====================

var key = builder.Configuration["Jwt:Key"];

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

        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])
        )
    };
});

// =====================
// CONTROLLERS + JSON FIX
// =====================

builder.Services
    .AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        // ✅ FIX 1: camelCase JSON (Frontend friendly)
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;

        // ✅ FIX 2: avoid circular reference crash
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

// =====================
// AUTHORIZATION
// =====================

builder.Services.AddAuthorization();

// =====================
// OPEN API / SWAGGER
// =====================

builder.Services.AddOpenApi();

// =====================
// BUILD APP
// =====================

var app = builder.Build();

// =====================
// MIDDLEWARE PIPELINE
// =====================

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication(); // 🔴 MUST BE BEFORE AUTHORIZATION
app.UseAuthorization();

// =====================
// ROUTING
// =====================

app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();