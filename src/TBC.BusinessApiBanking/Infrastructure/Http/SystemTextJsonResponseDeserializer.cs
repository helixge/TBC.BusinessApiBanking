using RestEase;
using System.Net.Http;
using System.Text.Json;

namespace TBC.BusinessApiBanking.Infrastructure.Http
{
    public class SystemTextJsonResponseDeserializer : ResponseDeserializer
    {
        private readonly JsonSerializerOptions _options;

        public SystemTextJsonResponseDeserializer(JsonSerializerOptions options = null)
        {
            _options = options ?? new JsonSerializerOptions(JsonSerializerDefaults.Web);
        }

        public override T Deserialize<T>(string content, HttpResponseMessage response, ResponseDeserializerInfo info)
        {
            if (string.IsNullOrEmpty(content))
            {
                return default;
            }

            return JsonSerializer.Deserialize<T>(content, _options);
        }
    }
}
