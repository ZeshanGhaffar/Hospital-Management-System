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
builder.Services.AddSession();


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