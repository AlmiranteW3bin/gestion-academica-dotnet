using Microsoft.EntityFrameworkCore;
using POOII_T2_Chapilliquen.BL;
using POOII_T2_Chapilliquen.DAL;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<InstitucionContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("CadenaSQL")));

builder.Services.AddScoped<CursoBL>();
builder.Services.AddScoped<DocenteBL>();
builder.Services.AddScoped<AlumnoBL>();

var app = builder.Build();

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
