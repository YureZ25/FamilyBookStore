using Data;
using Data.Entities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using Services;
using Services.ModelBinders;
using System.Threading.RateLimiting;
using Web.Authentication;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddKeyPerFile("/run/secrets", optional: true);

builder.Services.AddDataLayer();
builder.Services.AddServiceLayer();

builder.Services.AddHttpContextAccessor();
builder.Services
    .AddControllersWithViews()
    .AddMvcOptions(opt =>
    {
        opt.MaxModelValidationErrors = 20;
        opt.ModelBindingMessageProvider.SetValueMustNotBeNullAccessor(_ => "Поле обязательно для заполнения");
        opt.ModelBinderProviders.Insert(0, new IsbnModelBinderProvider());
    })
    .AddViewOptions(opt =>
    {
        opt.HtmlHelperOptions.FormInputRenderMode = FormInputRenderMode.DetectCultureFromInputType;
    });

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath = "/Auth/Login";
        o.LogoutPath = "/Auth/Logout";
        // The cookie outlives a deleted user, so the user is checked on every request.
        o.Events.OnValidatePrincipal = async context =>
        {
            var userManager = context.HttpContext.RequestServices.GetRequiredService<UserManager<User>>();

            if (await userManager.GetUserAsync(context.Principal) is null)
            {
                context.RejectPrincipal();
                await context.HttpContext.SignOutAsync();
            }
        };
    })
    .AddBkspId(builder.Configuration);

// Behind Traefik and a TLS proxy the header holds a chain of addresses, the client is the first one.
// Traefik drops the header from untrusted senders, so the whole chain can be read.
builder.Services.Configure<ForwardedHeadersOptions>(opt => opt.ForwardLimit = null);

builder.Services.AddRateLimiter(opt =>
{
    opt.AddPolicy(RateLimitPolicies.Auth, context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress,
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1) }));

    opt.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    opt.OnRejected = async (context, cancellationToken) =>
    {
        context.HttpContext.Response.ContentType = "text/plain; charset=utf-8";
        await context.HttpContext.Response.WriteAsync("Слишком много попыток, повторите через минуту", cancellationToken);
    };
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultControllerRoute();

await app.RunMigrateDbStartupTask(app.Environment, app.Configuration);
await app.RunInitialUserStartupTask(app.Configuration);

app.Run();
