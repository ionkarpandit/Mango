using Mango.Web.Service;
using Mango.Web.Service.IService;
using Mango.Web.Utility;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddHttpClient();                                       //// Add HttpClient service for making HTTP requests: OS
builder.Services.AddHttpClient<ICouponService, CouponService>();        //// Register the CouponService for dependency injection: OS

SD.CouponAPIBase = builder.Configuration["ServiceUrls:CouponAPI"];      //// Read the CouponAPI base URL from appsettings.json and assign it to SD class: OS
builder.Services.AddScoped<IBaseService, BaseService>();                //// Register the CouponService for dependency injection: OS
builder.Services.AddScoped<ICouponService, CouponService>();            //// Register the CouponService for dependency injection: OS

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
