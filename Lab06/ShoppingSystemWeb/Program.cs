using Microsoft.EntityFrameworkCore;
using ShoppingSystemWeb.Services;
using Microsoft.Extensions.DependencyInjection;
using ShoppingSystemWeb.Data;
using ShoppingSystemWeb.Models;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ShoppingSystemWebContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("ShoppingSystemWebContext")));

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<IGreetingService, GreetingService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
	var services = scope.ServiceProvider;
    services.GetRequiredService<ShoppingSystemWebContext>().Database.EnsureCreated();
	SeedData.Initialize(services);
}


	// Configure the HTTP request pipeline.
	if (!app.Environment.IsDevelopment())
	{
		app.UseExceptionHandler("/Home/Error");
		// The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
		app.UseHsts();
	}

app.UseRequestLocalization("en-US");

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
	name: "default",
	pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
