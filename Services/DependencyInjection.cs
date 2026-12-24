using Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Services.Services;
using Services.Services.Contracts;

namespace Services
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddServiceLayer(this IServiceCollection services)
        {
            services.AddMemoryCache();

            services
                .AddIdentityCore<User>(options => options.Password.RequireUppercase = false)
                .AddClaimsPrincipalFactory<AuthService>()
                .AddErrorDescriber<RussianIdentityErrorDescriber>()
                .AddDefaultTokenProviders();
            services.Configure<DataProtectionTokenProviderOptions>(options => options.TokenLifespan = TimeSpan.FromHours(1));
            services.AddScoped<IAuthService, AuthService>();

            services.AddOptions<EmailSettings>().BindConfiguration(EmailSettings.Key);
            services.AddScoped<IEmailService, EmailService>();

            services.AddScoped<IBookService, BookService>();
            services.AddScoped<IStoreService, StoreService>();
            services.AddScoped<IAuthorService, AuthorService>();
            services.AddScoped<IGenreService, GenreService>();
            services.AddScoped<IBookQuoteService, BookQuoteService>();

            services.AddScoped<IImageService, ImageService>();
            services.AddScoped<ISearchService, SearchService>();

            return services;
        }
    }
}
