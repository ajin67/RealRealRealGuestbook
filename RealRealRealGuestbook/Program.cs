using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Add DB Context
builder.Services.AddDbContext<RealRealRealGuestbook.Data.RealRealRealGuestbookContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("RealRealRealGuestbookContext")
    ?? throw new InvalidOperationException("Connection string not found.")));

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.MapStaticAssets();

// --- CHANGE THIS PART BELOW ---
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=GuestEntries}/{action=Index}/{id?}");

app.Run();