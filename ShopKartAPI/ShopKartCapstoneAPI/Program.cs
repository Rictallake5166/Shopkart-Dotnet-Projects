using Microsoft.EntityFrameworkCore;
using ShopKartCapstoneAPI.DBCONTEXT;
using ShopKartCapstoneAPI.Repositories.Implementations;
using ShopKartCapstoneAPI.Repositories.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); //Service to add swagger openAPI support
builder.Services.AddCors(options => options.AddDefaultPolicy(builder => builder.WithOrigins("http://example.com").AllowAnyHeader().AllowAnyMethod())); //Service for cross-origin resource sharing
builder.Services.AddScoped<IProductRepository, ProductRepository>(); // Service for product repository
builder.Services.AddScoped<ILocationRepository, LocationRepository>(); // Service for location repository
builder.Services.AddDbContext<Appdbcontext>(options => options.UseSqlServer( //DBcontext service
builder.Configuration.GetConnectionString("IdendbcontextConnection")));
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(); //Middleware for Cross Origin Resource Sharing


app.UseAuthorization(); //Middleware for authorization

app.MapControllers(); 

app.Run(); //Terminal Middleware
