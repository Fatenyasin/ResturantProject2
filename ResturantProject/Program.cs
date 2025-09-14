using Microsoft.EntityFrameworkCore;
using ResturantProject;
using ResturantProject.Models;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<UserContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ResturantContextStr")));


// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ResturantContext>(options =>

options.UseSqlServer(

builder.Configuration.GetConnectionString("ResturantContextStr")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();


}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

builder.Services.AddSession();
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
