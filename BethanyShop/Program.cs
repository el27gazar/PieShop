using BethanyShop.Data;
using BethanyShop.Implementation;
using BethanyShop.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("BethanyConnection")));



builder.Services.AddScoped<IPieRepository, PieRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IOrder, OrderRepository>();

builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>();



builder.Services.AddHttpContextAccessor();

 builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddScoped<IShoppingItem, ShoppingItemRepository>(sp=>ShoppingItemRepository.GetCart(sp));

builder.Services.AddControllersWithViews();

var app = builder.Build();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

if(app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
app.UseSession();
app.UseStaticFiles();

app.MapDefaultControllerRoute();// controller=Home, action=Index.
//app.MapControllerRoute(
//    name: default,
//    pattern: "{controller=Pie}/{action=List}/{id?}"
//    );

DbInitializer.Seed(app);

app.Run();
