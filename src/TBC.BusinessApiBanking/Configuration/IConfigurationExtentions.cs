// Copyright (C) TBC Bank. All Rights Reserved.

using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using TBC.BusinessApiBanking;
using TBC.BusinessApiBanking.Infrastructure.Http;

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
            var clientOptions = new TBCBusinessApiBankingClientOptions
            {
                ApiKey = section[nameof(TBCBusinessApiBankingClientOptions.ApiKey)],
                ApiSecret = section[nameof(TBCBusinessApiBankingClientOptions.ApiSecret)]
            };

            if (Enum.TryParse<TbcEnvironment>(
                section[nameof(TBCBusinessApiBankingClientOptions.Environment)],
                ignoreCase: true,
                out var environment))
            {
                clientOptions.Environment = environment;
            }

            var oauthUrl = clientOptions.GetOAuthUrl();
            var apiKey = clientOptions.ApiKey;
            var apiSecret = clientOptions.ApiSecret;

            services.AddRestEaseHttpClient<ITbcOAuthClient>(
                options => options.Address = oauthUrl,
                builder => builder.AddHttpMessageHandler(() => new BasicAuthenticationHttpClientDelegatingHandler(apiKey, apiSecret)));

            var apiBaseUrl = clientOptions.GetApiBaseUrl();

            services.AddRestEaseHttpClient<ITbcStatementClient>(
                options => options.Address = apiBaseUrl,
                builder => builder.AddHttpMessageHandler(provider =>
                    new AccessTokenAuthenticationHttpClientDelegatingHandler(
                        provider.GetRequiredService<IAccessTokenService>(),
                        Constants.AccountsScope)));

            services.AddRestEaseHttpClient<ITbcMovementClient>(
                options => options.Address = apiBaseUrl,
                builder => builder.AddHttpMessageHandler(provider =>
                    new AccessTokenAuthenticationHttpClientDelegatingHandler(
                        provider.GetRequiredService<IAccessTokenService>(),
                        Constants.AccountsScope)));

            services.AddRestEaseHttpClient<ITbcTransferClient>(
                options => options.Address = apiBaseUrl,
                builder => builder.AddHttpMessageHandler(provider =>
                    new AccessTokenAuthenticationHttpClientDelegatingHandler(
                        provider.GetRequiredService<IAccessTokenService>(),
                        Constants.TransfersScope)));

            return services;
        }
    }
}
