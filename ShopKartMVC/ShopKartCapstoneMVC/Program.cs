using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ShopKart.Repository;
using ShopKartCapstoneMVC.Areas.Identity.Data;
using ShopKartCapstoneMVC.Repositories.Interfaces;
var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("IdendbcontextConnection") ?? throw new InvalidOperationException("Connection string 'IdendbcontextConnection' not found.");

builder.Services.AddDbContext<Idendbcontext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<Idendbcontext>();

builder.Services.AddScoped<IWishlistRepository,WishlistRepository>(); //Registering service for wishlist repository

builder.Services.AddHttpClient(); //Http client service for consuming APIs

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles(); //Middleware for static files

app.UseRouting(); //Middleware for Routing

app.MapRazorPages();
app.UseAuthentication(); //Middleware for Authentication 

app.UseAuthorization(); // Middleware for Authorization

app.MapControllerRoute( //Conventional Routing
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run(); //Terminal Middleware 
