using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MyEshop.Data;
using MyEshop.Data.Repositories;
using System.Drawing.Text;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
#region Db Context
builder.Services.AddDbContext<MyEshopContext>(Options =>
{
    Options.UseSqlServer("Data Source=.;Initial Catalog=EshopCore_DB;Integrated Security=True;TrustServerCertificate=True");
});
#endregion

#region Ioc
builder.Services.AddScoped<IGroupRepository, GroupRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
#endregion

#region Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(Option =>
    {
        Option.LoginPath = "/Account/Login";
        Option.LogoutPath = "/Account/Logout";
        Option.ExpireTimeSpan = TimeSpan.FromMinutes(5);
    });




#endregion
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.UseAuthorization();
app.Use(async (context, next) =>
{
    // Do work that doesn't write Response.
    if (context.Request.Path.StartsWithSegments("/Admin"))
    {
        if (!context.User.Identity.IsAuthenticated)
        {
            context.Response.Redirect("/Account/Login");
            return;
        }
        else if (!bool.Parse(context.User.FindFirstValue("IsAdmin") ?? "false"))
        {
            context.Response.Redirect("/Account/Login");
            return;
        }
    }
    await next.Invoke();
    // Do logging or other work that doesn't write to the Response.
});
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();
