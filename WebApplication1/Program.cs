using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Security.Claims;
using System.Threading.RateLimiting;
using WebApplication.Authorization;
using WebApplication1.Conf;
using WebApplication1.WebApplicationData.Data;
using Microsoft.AspNetCore.Localization;
using WebApplicationData.Interfaces;
using WebApplicationData.Repositories;


var builder = Microsoft.AspNetCore.Builder.WebApplication.CreateBuilder(args);


builder.Configuration.Sources.Clear();

builder.Configuration
    .AddJsonFile("sharedsettings.json", optional: true, reloadOnChange: true);

builder.Configuration
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);

builder.Configuration
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true);

Console.WriteLine(builder.Environment.EnvironmentName);

if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddUserSecrets<Program>();
}

builder.Configuration.AddEnvironmentVariables();

var webAppConfiguration = builder.Configuration.Get<WebAppConfig>();

if (webAppConfiguration == null)
{
    throw new InvalidOperationException("WebAppConfiguration section is missing or empty.");
}

builder.Services.AddSingleton(webAppConfiguration);




var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");


builder.Services.AddDbContext<WebApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));


builder.Services.AddDatabaseDeveloperPageExceptionFilter();


builder.Services.AddDefaultIdentity<WebApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<WebApplicationDbContext>();


builder.Services.AddScoped<IWebRepository, WebRepository>();


builder.Services.AddRateLimiter(options =>
{
    options.OnRejected = async (context, _) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        context.HttpContext.Response.ContentType = "text/html";

        var html = @"
        <html>
            <body>
                <h3>Too many requests(. The page will refresh in 1 minute).</h3>
                <script>
                    setTimeout(() => {
                        window.location.reload();
                    }, 60000); // 60 seconds
                </script>
            </body>
        </html>";

        await context.HttpContext.Response.WriteAsync(html);
    };

    //    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
    //    {
    //        if (httpContext.User.Identity?.IsAuthenticated == true)
    //        {
    //            var userId = httpContext.User.Identity?.Name ?? "unknown";
    //            return RateLimitPartition.GetFixedWindowLimiter(
    //                partitionKey: $"user:{userId}",
    //                factory: _ => new FixedWindowRateLimiterOptions
    //                {
    //                    PermitLimit = 10,
    //                    Window = TimeSpan.FromMinutes(1),
    //                    QueueLimit = 0,
    //                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst
    //                });
    //        }
    //        else
    //        {
    //            var ip = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    //            return RateLimitPartition.GetFixedWindowLimiter(
    //                partitionKey: $"ip:{ip}",
    //                factory: _ => new FixedWindowRateLimiterOptions
    //                {
    //                    PermitLimit = 5,
    //                    Window = TimeSpan.FromMinutes(1),
    //                    QueueLimit = 0,
    //                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst
    //                });
    //        }
    //    });
});

builder.Services.AddSingleton<IAuthorizationHandler, IsAuthorHandler>();    
builder.Services.AddSingleton<IAuthorizationHandler, MinimumWorkingHoursHandler>();      
builder.Services.AddSingleton<IAuthorizationHandler, ForumAccessHandler>();  

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ArchivePolicy", policy =>
        policy.RequireClaim("IsVerifiedClient"));

    options.AddPolicy("ResourceOwner", policy =>
        policy.Requirements.Add(new IsAuthorRequirement()));

    options.AddPolicy("PremiumContent", policy =>
        policy.Requirements.Add(new MinimumWorkingHoursRequirement(100)));

    options.AddPolicy("ForumPolicy", policy =>
        policy.Requirements.Add(new ForumAccessRequirement()));
});

builder.Services.AddLocalization(options => options.ResourcesPath = "Resources"); // пункт 2

builder.Services.Configure<RequestLocalizationOptions>(options => // пункт 4
{
    var supportedCultures = new[]
    {
        new CultureInfo("en-US"), 
        new CultureInfo("uk-UA"),
        new CultureInfo("pl-PL")
    };


    options.DefaultRequestCulture = new RequestCulture("uk-UA");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;

    options.RequestCultureProviders = new IRequestCultureProvider[]
    {
        new QueryStringRequestCultureProvider(),   // пункт 8
        new CookieRequestCultureProvider(),        // пункт 7
        new AcceptLanguageHeaderRequestCultureProvider() 
    };
});

builder.Services.AddControllersWithViews(options =>
{
    var policy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
    options.Filters.Add(new AuthorizeFilter(policy));
})
.AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix)
.AddDataAnnotationsLocalization();
    

var app = builder.Build();

app.UseRequestLocalization(); //пункт 5,9 
app.UseRouting();

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages().AllowAnonymous();

app.Run();