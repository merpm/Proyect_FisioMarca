var builder = WebApplication.CreateBuilder(args);

// MVC y Razor Views
builder.Services.AddControllersWithViews();

// Session para conservar la sesión del usuario y su JWT
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(2);
    options.Cookie.Name = ".FisioMarca.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;
});

// Cliente HTTP para consumir FisioMarca API
builder.Services.AddHttpClient("FisioMarcaApi", client =>
{
    var baseUrl = builder.Configuration["BackendApi:BaseUrl"];

    if (string.IsNullOrWhiteSpace(baseUrl))
    {
        throw new InvalidOperationException(
            "No se configuró BackendApi:BaseUrl.");
    }

    client.BaseAddress = new Uri(baseUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Session antes de ejecutar los controladores
app.UseSession();

app.UseAuthorization();

// Ruta predeterminada: Login
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();