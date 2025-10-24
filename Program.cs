using Microsoft.EntityFrameworkCore;
using VuDucLong_231230830_de01.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var vdlConnectionString = builder.Configuration.GetConnectionString("CNTT1-K64");
builder.Services.AddDbContext<vdlContext>(options => options.UseSqlServer(vdlConnectionString));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=vdlHome}/{action=vdlIndex}/{id?}");

app.Run();
