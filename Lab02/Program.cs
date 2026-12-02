using Lab02.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<ITimeService, SimpleTimeService>();
var app = builder.Build();
app.MapDefaultControllerRoute();
app.Run();
