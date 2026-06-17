// Copyright (C) TBC Bank. All Rights Reserved.

using Microsoft.Extensions.Configuration;
using TBC.BusinessApiBanking;
using TBC.BusinessApiBanking.Infrastructure.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace Microsoft.Extensions.DependencyInjection
{
    public static class IConfigurationExtentions
    {
        internal const string DefaultConfigurationSectionKey = "TBCBusinessApiBanking";

        public static void AddTBCBusinessApiBanking(
            this IHostApplicationBuilder host)
            => AddTBCBusinessApiBanking(
                host,
                DefaultConfigurationSectionKey);

        public static void AddTBCBusinessApiBanking(
            this IHostApplicationBuilder host,
            string configurationSectionKey)
            => host.Services.AddTBCBusinessApiBanking(
                host.Configuration,
                configurationSectionKey);

        public static IServiceCollection AddTBCBusinessApiBanking(
            this IServiceCollection services,
            IConfiguration configuration,
            string configurationSectionKey)
        {
            services
                .AddOptions<TBCBusinessApiBankingClientOptions>()
                .Bind(configuration.GetSection(configurationSectionKey))
                .ValidateDataAnnotations()
                .ValidateOnStart();

            services
                .AddTransient<IAccessTokenService, AccessTokenService>()
                .AddTransient<ITBCBusinessApiBankingClient, TBCBusinessApiBankingClient>();

            var section = configuration.GetSection(configurationSectionKey);
            var oauthUrl = section[nameof(TBCBusinessApiBankingClientOptions.OAuthUrl)];
            oauthUrl = string.IsNullOrWhiteSpace(oauthUrl) ? Constants.DefaultOAuthUrl : oauthUrl;
            var apiKey = section[nameof(TBCBusinessApiBankingClientOptions.ApiKey)];
            var apiSecret = section[nameof(TBCBusinessApiBankingClientOptions.ApiSecret)];

            services.AddRestEaseHttpClient<ITbcOAuthClient>(
                options => options.Address = oauthUrl,
                builder => builder.AddHttpMessageHandler(() => new BasicAuthenticationHttpClientDelegatingHandler(apiKey, apiSecret)));

            var apiBaseUrl = new TBCBusinessApiBankingClientOptions
            {
                ApiBaseUrl = section[nameof(TBCBusinessApiBankingClientOptions.ApiBaseUrl)]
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
