//using HospMSmvc.Services;
//using HospMSmvc.Services.Implementations;
//using HospMSmvc.Services.Interfaces;
//using Microsoft.AspNetCore.Authorization;

//var builder = WebApplication.CreateBuilder(args);

//// =====================
//// SERVICES
//// =====================
//builder.Services.AddScoped<ICalendarService, CalendarService>();
//builder.Services.AddScoped<IAppointmentClientService, AppointmentClientService>();

//builder.Services.AddControllersWithViews();
//builder.Services.AddHttpContextAccessor();
//builder.Services.AddTransient<JwtHandler>();

//// HTTP CLIENT FOR HOSPITAL API
//builder.Services.AddHttpClient("API", client =>
//{
//    client.BaseAddress = new Uri("https://localhost:7132/api/");
//})
//.AddHttpMessageHandler<JwtHandler>();

//// DISTRIBUTED CACHE & SESSION (SINGLE CLEAN REGISTRATION)
//builder.Services.AddDistributedMemoryCache();
//builder.Services.AddSession(options =>
//{
//    options.IdleTimeout = TimeSpan.FromMinutes(30);
//    options.Cookie.Name = ".HospMS.Session";
//    options.Cookie.HttpOnly = true;
//    options.Cookie.IsEssential = true;
//    options.Cookie.SameSite = SameSiteMode.Lax;
//});

//// COOKIE AUTHENTICATION (ROLE-BASED)
//builder.Services.AddAuthentication("Cookies")
//    .AddCookie("Cookies", options =>
//    {
//        options.Cookie.Name = ".HospMS.Auth";
//        options.LoginPath = "/Account/Login";
//        options.AccessDeniedPath = "/Account/AccessDenied";
//        options.ExpireTimeSpan = TimeSpan.FromHours(8);
//        options.SlidingExpiration = true;
//        options.Cookie.HttpOnly = true;
//        options.Cookie.SameSite = SameSiteMode.Lax;
//    });

//builder.Services.AddAuthorization(options =>
//{
//    // Sab controllers/actions by default authenticated hon (siwaye [AllowAnonymous] ke)
//    options.FallbackPolicy = new AuthorizationPolicyBuilder()
//        .RequireAuthenticatedUser()
//        .Build();
//});

//// =====================
//// BUILD APP
//// =====================
//var app = builder.Build();

//// =====================
//// MIDDLEWARE PIPELINE
//// =====================
//if (!app.Environment.IsDevelopment())
//{
//    app.UseExceptionHandler("/Home/Error");
//    app.UseHsts();
//}

//app.UseHttpsRedirection();
//app.UseStaticFiles();

//app.UseRouting();

//app.UseAuthentication();
//app.UseAuthorization();
//app.UseSession();

//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Account}/{action=Login}/{id?}");

//app.Run();












using HospMSmvc.Services;
using HospMSmvc.Services.Implementations;
using HospMSmvc.Services.Interfaces;
//using JwtAuth.Services.Implementations;
//using JwtAuth.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// =====================
// SERVICES
// =====================
builder.Services.AddScoped<ICalendarService, CalendarService>();
builder.Services.AddScoped<IAppointmentClientService, AppointmentClientService>();


builder.Services.AddControllersWithViews();


//Session enable

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});




// HttpContext Accessor
builder.Services.AddHttpContextAccessor();

// JWT Handler
builder.Services.AddTransient<JwtHandler>();

// HTTP CLIENT (ONLY ONCE - CLEAN)
builder.Services.AddHttpClient("API", client =>
{
    client.BaseAddress = new Uri("https://localhost:7132/api/");
})
.AddHttpMessageHandler<JwtHandler>();

// SESSION
builder.Services.AddDistributedMemoryCache();
//builder.Services.AddSession();


// AUTHENTICATION (COOKIE) necessary role based authentication
builder.Services.AddAuthentication("Cookies").AddCookie("Cookies", options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied"; // <<--- new add
});

builder.Services.AddAuthorization();

// =====================
// BUILD APP
// =====================
var app = builder.Build();

// =====================
// PIPELINE
// =====================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession(); // ✔ correct place

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();