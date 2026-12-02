using Microsoft.EntityFrameworkCore;
using RelacionesConEFCore.Data;
using RelacionesConEFCore.Helpers;  

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Add DataBase Context
var connStrName = "csZ1TowerG1i";
var connStr = builder.Configuration.GetConnectionString(connStrName);
//builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connStr));
builder.Services
    .AddDbContext<ApplicationDbContext>(options => 
    options.UseSqlServer(connStr).UseLazyLoadingProxies());

var app = builder.Build();

// Manejo de datos para la demostración del DbContext en Consola
using (var scope = app.Services.CreateScope())
{
    Helpers.ManejoDeDatos(scope.ServiceProvider.GetRequiredService<ApplicationDbContext>());
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
