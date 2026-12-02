using Lab04.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<ProductStore>();
builder.Services.AddSingleton<Lab04.Models.UserStore>();
builder.Services.AddScoped<IProductService, InMemoryProductService>();
var app = builder.Build();
app.UseRequestLocalization("en-US");
app.Use(async (context, next) =>
{
    await next();
    app.Logger.LogInformation("{Method} {Path} returned {Status}", context.Request.Method,
        context.Request.Path, context.Response.StatusCode);
});
app.MapControllers();
app.MapControllerRoute("default", "{controller=Products}/{action=Index}/{id?}");
app.Run();
