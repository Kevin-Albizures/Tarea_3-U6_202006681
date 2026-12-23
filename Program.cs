using PideYa.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<CatalogoProductos>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
    app.UseExceptionHandler("/Error");

app.UseStaticFiles();
app.MapControllerRoute("default", "{controller=Menu}/{action=Index}/{id?}");
app.Run();
