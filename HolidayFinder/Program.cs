using HolidayFinder.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Register services before builder.Build().
builder.Services.AddHttpClient<IHolidaysApiService, HolidaysApiService>(
    client =>
    {
        client.BaseAddress = new Uri("https://date.nager.at/");
    });

var app = builder.Build();

// Middleware and routes go after builder.Build().
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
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