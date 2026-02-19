using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ServiceShop.Data;
using System.Security.Claims;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Swagger
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// API login
builder.Services.AddAuthorization();
builder.Services.AddIdentityApiEndpoints<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = true;
})
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<LibraryIdentityContext>();




// Authorization policies
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminPolicy", policy =>
   policy.RequireRole("Admin"));
});


// Add services to the container.
builder.Services.AddRazorPages(options =>
{
    // user pages
    options.Conventions.AuthorizeFolder("/Devices");
    options.Conventions.AuthorizeFolder("/Services");
    options.Conventions.AuthorizeFolder("/Tickets");


    // anonymous pages
    options.Conventions.AllowAnonymousToPage("/Services/Index");

    // admin pages
    options.Conventions.AuthorizeFolder("/Categories", "AdminPolicy");
    options.Conventions.AuthorizeFolder("/Customers", "AdminPolicy");
    options.Conventions.AuthorizeFolder("/Members", "AdminPolicy");
    options.Conventions.AuthorizePage("/Devices/Create", "AdminPolicy");
    options.Conventions.AuthorizePage("/Devices/Delete", "AdminPolicy");
    options.Conventions.AuthorizePage("/Devices/Edit", "AdminPolicy");
    options.Conventions.AuthorizePage("/Services/Create", "AdminPolicy");
    options.Conventions.AuthorizePage("/Services/Delete", "AdminPolicy");
    options.Conventions.AuthorizePage("/Services/Edit", "AdminPolicy");
    options.Conventions.AuthorizePage("/Tickets/Create", "AdminPolicy");
    options.Conventions.AuthorizePage("/Tickets/Delete", "AdminPolicy");
    options.Conventions.AuthorizePage("/Tickets/Edit", "AdminPolicy");

});


builder.Services.AddDbContext<ServiceShopContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ServiceShopContext") ?? throw new InvalidOperationException("Connection string 'ServiceShopContext' not found.")));

//builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true).AddEntityFrameworkStores<LibraryIdentityContext>();

builder.Services.AddDbContext<LibraryIdentityContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ServiceShopContext") ?? throw new InvalidOperationException("Connection string 'LibraryIdentityContextContext' not found.")));

//builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
//    .AddRoles<IdentityRole>()
//    .AddEntityFrameworkStores<LibraryIdentityContext>();

var app = builder.Build();

// Configure the HTTP request pipeline.
//if (!app.Environment.IsDevelopment())
if(app.Environment.IsDevelopment())
    {
    app.UseSwagger();
    app.UseSwaggerUI();

    //app.UseExceptionHandler("/Error");
    //app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

// API endpoints
app.MapControllers();
// Login endpoints
app.MapIdentityApi<IdentityUser>();


app.MapRazorPages()
   .WithStaticAssets();

app.Run();
