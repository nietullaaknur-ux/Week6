using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Week5.Data;
using Week5.Models;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite(builder.Configuration.GetConnectionString("Default") ?? "Data Source=week6-demo.db"));
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options => {
 options.Password.RequiredLength = 8;
 options.Password.RequireDigit = true;
 options.Password.RequireUppercase = true;
 options.User.RequireUniqueEmail = true;
}).AddEntityFrameworkStores<AppDbContext>().AddDefaultTokenProviders();
builder.Services.ConfigureApplicationCookie(o => { o.LoginPath="/Account/Login"; o.AccessDeniedPath="/Account/AccessDenied"; });
var app = builder.Build();
using (var scope = app.Services.CreateScope()) {
 var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
 await db.Database.MigrateAsync();
 var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
 foreach(var role in new[]{"Admin","Student"}) if(!await roles.RoleExistsAsync(role)) Check(await roles.CreateAsync(new IdentityRole(role)));
 var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
 var email = app.Configuration["Admin:Email"]; var password = app.Configuration["Admin:Password"];
 if(!string.IsNullOrWhiteSpace(email) && !string.IsNullOrWhiteSpace(password)) {
  var admin = await users.FindByEmailAsync(email);
  if(admin == null) { admin = new ApplicationUser {UserName=email, Email=email, FirstName="Admin", LastName="Admin"}; Check(await users.CreateAsync(admin,password)); Check(await users.AddToRoleAsync(admin,"Admin")); }
  else if(!await users.IsInRoleAsync(admin,"Admin")) throw new InvalidOperationException("Admin email already belongs to a non-admin account.");
 }
}
app.UseHttpsRedirection(); app.UseRouting(); app.UseAuthentication(); app.UseAuthorization();
app.MapControllerRoute("default", "{controller=Students}/{action=Index}/{id?}");
app.Run();
static void Check(IdentityResult result) { if(!result.Succeeded) throw new InvalidOperationException(string.Join("; ",result.Errors.Select(e=>e.Code))); }
