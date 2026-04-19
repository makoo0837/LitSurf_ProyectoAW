using Microsoft.EntityFrameworkCore;
using ProyectoAplicacionWeb.Models.LitSurf;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();


//poner el builder de la base de datos
//builder.Services.AddDbContext<LitSurfContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("Name=ConnectionStrings:dbContext")));
builder.Services.AddDbContext<LitSurfContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("dbContext")));

// web service de open library
builder.Services.AddHttpClient<ProyectoAplicacionWeb.Services.OpenLibraryService>();

var app = builder.Build();



// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
