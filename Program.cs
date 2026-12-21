using Microsoft.EntityFrameworkCore;
using RetroGameStore.Data;

var builder = WebApplication.CreateBuilder(args);

// Add the database context
builder.Services.AddDbContext<RetroStoreContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("RetroStoreConnection")));

builder.Services.AddRazorPages();
builder.Services.AddScoped<IGameRepository, EfGameRepository>();
builder.Services.AddControllersWithViews();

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
app.UseAuthorization();

app.MapRazorPages();

app.Run();