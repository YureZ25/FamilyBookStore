using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Services.Services.Contracts;

namespace Web.Authentication
{
    public static class BkspIdExtensions
    {
        /// <summary>
        /// Adds login through bkspID (Logto) when BkspId:ClientId is configured
        /// </summary>
        public static AuthenticationBuilder AddBkspId(this AuthenticationBuilder builder, IConfiguration configuration)
        {
            var section = configuration.GetSection(BkspIdDefaults.Scheme);

            if (string.IsNullOrEmpty(section["ClientId"])) return builder;

            return builder.AddOpenIdConnect(BkspIdDefaults.Scheme, options =>
            {
                section.Bind(options);

                // A public client: the code is protected by PKCE, which is enabled by default.
                options.ResponseType = OpenIdConnectResponseType.Code;
                options.Scope.Add("email");
                options.MapInboundClaims = false;

                // The default SameSite=None requires Secure cookies, which don't work over HTTP in LAN.
                // The provider returns with a GET redirect, so Lax is enough.
                options.ResponseMode = OpenIdConnectResponseMode.Query;
                options.CorrelationCookie.SameSite = SameSiteMode.Lax;
                options.CorrelationCookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
                options.NonceCookie.SameSite = SameSiteMode.Lax;
                options.NonceCookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;

                options.Events.OnTokenValidated = async context =>
                {
                    var authService = context.HttpContext.RequestServices.GetRequiredService<IAuthService>();
                    var result = await authService.GetBkspIdPrincipal(context.Principal, context.HttpContext.RequestAborted);

                    if (result.Success)
                    {
                        context.Principal = result.Data;
                    }
                    else
                    {
                        RedirectToLogin(context.HttpContext, result.ErrorMessage);
                        context.HandleResponse();
                    }
                };

                // The handler has already logged the failure.
                options.Events.OnRemoteFailure = context =>
                {
                    RedirectToLogin(context.HttpContext, "Не удалось войти через bkspID");
                    context.HandleResponse();

                    return Task.CompletedTask;
                };
            });
        }

        private static void RedirectToLogin(HttpContext httpContext, string error)
        {
            var tempData = httpContext.RequestServices
                .GetRequiredService<ITempDataDictionaryFactory>()
                .GetTempData(httpContext);

            tempData[BkspIdDefaults.ErrorKey] = error;
            tempData.Save();

            httpContext.Response.Redirect("/Auth/Login");
        }
    }
}
