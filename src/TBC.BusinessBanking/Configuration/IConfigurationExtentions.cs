// Copyright (C) TBC Bank. All Rights Reserved.

using Microsoft.Extensions.Configuration;
using TBC.BusinessBanking;
using TBC.BusinessBanking.Infrastructure.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace Microsoft.Extensions.DependencyInjection
{
    public static class IConfigurationExtentions
    {
        internal const string DefaultConfigurationSectionKey = "TBCBusinessBanking";

        public static void AddTBCBusinessBanking(
            this IHostApplicationBuilder host)
            => AddTBCBusinessBanking(
                host,
                DefaultConfigurationSectionKey);

        public static void AddTBCBusinessBanking(
            this IHostApplicationBuilder host,
            string configurationSectionKey)
            => host.Services.AddTBCBusinessBanking(
                host.Configuration,
                configurationSectionKey);

        public static IServiceCollection AddTBCBusinessBanking(
            this IServiceCollection services,
            IConfiguration configuration,
            string configurationSectionKey)
        {
            services
                .AddOptions<TBCBusinessBankingClientOptions>()
                .Bind(configuration.GetSection(configurationSectionKey))
                .ValidateDataAnnotations()
                .ValidateOnStart();

            services
                .AddTransient<IAccessTokenService, AccessTokenService>()
                .AddTransient<ITBCBusinessBankingClient, TBCBusinessBankingClient>();

            var section = configuration.GetSection(configurationSectionKey);
            var oauthUrl = section[nameof(TBCBusinessBankingClientOptions.OAuthUrl)];
            oauthUrl = string.IsNullOrWhiteSpace(oauthUrl) ? Constants.DefaultOAuthUrl : oauthUrl;
            var apiKey = section[nameof(TBCBusinessBankingClientOptions.ApiKey)];
            var apiSecret = section[nameof(TBCBusinessBankingClientOptions.ApiSecret)];

            services.AddRestEaseHttpClient<ITbcOAuthClient>(
                options => options.Address = oauthUrl,
                builder => builder.AddHttpMessageHandler(() => new BasicAuthenticationHttpClientDelegatingHandler(apiKey, apiSecret)));

            var apiBaseUrl = new TBCBusinessBankingClientOptions
            {
                ApiBaseUrl = section[nameof(TBCBusinessBankingClientOptions.ApiBaseUrl)]
            }.ApiBaseUrlOrDefault();

            services.AddTransient<AccessTokenAuthenticationHttpClientDelegatingHandler>();

            services.AddRestEaseHttpClient<ITbcStatementClient>(
                options => options.Address = apiBaseUrl,
                builder => builder.AddHttpMessageHandler<AccessTokenAuthenticationHttpClientDelegatingHandler>());

            services.AddRestEaseHttpClient<ITbcMovementClient>(
                options => options.Address = apiBaseUrl,
                builder => builder.AddHttpMessageHandler<AccessTokenAuthenticationHttpClientDelegatingHandler>());

            return services;
        }
    }
}
