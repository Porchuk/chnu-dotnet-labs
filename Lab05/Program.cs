using Lab05.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ShoppingContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Shopping")));
var app = builder.Build();
app.UseRequestLocalization("en-US");
using (var scope = app.Services.CreateScope())
{
    await SampleData.SeedAsync(scope.ServiceProvider.GetRequiredService<ShoppingContext>());
}
app.MapControllerRoute("default", "{controller=Shopping}/{action=Index}/{id?}");
app.Run();
