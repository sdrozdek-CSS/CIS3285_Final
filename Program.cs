// CIS 3285 Final Project
// Program.cs - Entry point for the RetroGameStore application
using Microsoft.EntityFrameworkCore;
using RetroGameStore.Data;
using RetroGameStore.Services;

var builder = WebApplication.CreateBuilder(args);

// Add the database context
builder.Services.AddDbContext<RetroStoreContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("RetroStoreConnection")));

builder.Services.AddRazorPages();
builder.Services.AddScoped<IGameRepository, EfGameRepository>();
builder.Services.AddControllersWithViews();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICartService, SessionCartService>();

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<RetroStoreContext>();
    await db.Database.MigrateAsync();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapRazorPages();

app.Run();