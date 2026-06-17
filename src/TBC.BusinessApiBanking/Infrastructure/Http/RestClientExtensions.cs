using Microsoft.Extensions.DependencyInjection;
using RestEase;
using RestEase.HttpClientFactory;
using System;

namespace TBC.BusinessApiBanking.Infrastructure.Http
{
    public static class RestClientExtensions
    {
        public static IHttpClientBuilder AddRestEaseHttpClient<TService>(
            this IServiceCollection services,
            Action<RestClientOptions> configureOptions,
            Action<IHttpClientBuilder> httpClientBuilderAction = null,
            Action<RestClient> restClientConfiguration = null)
            where TService : class
        {
            var options = new RestClientOptions();
            configureOptions(options);

            var builder = services
                .AddHttpClient(typeof(TService).FullName, httpClient => httpClient.BaseAddress = new Uri(options.Address))
                .UseWithRestEaseClient<TService>(client =>
                {
                    client.ResponseDeserializer = new SystemTextJsonResponseDeserializer();
                    client.RequestBodySerializer = new SystemTextJsonRequestBodySerializer();
                    restClientConfiguration?.Invoke(client);
                });

            httpClientBuilderAction?.Invoke(builder);

            return builder;
        }
    }
}
