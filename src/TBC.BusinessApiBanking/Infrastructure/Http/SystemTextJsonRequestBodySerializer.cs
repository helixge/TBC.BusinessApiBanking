using RestEase;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace TBC.BusinessApiBanking.Infrastructure.Http
{
    public class SystemTextJsonRequestBodySerializer : RequestBodySerializer
    {
        private readonly JsonSerializerOptions _options;

        public SystemTextJsonRequestBodySerializer(JsonSerializerOptions options = null)
        {
            _options = options ?? new JsonSerializerOptions(JsonSerializerDefaults.Web);
        }

        public override HttpContent SerializeBody<T>(T body, RequestBodySerializerInfo info)
        {
            if (body == null)
            {
                return null;
            }

            var json = JsonSerializer.Serialize(body, _options);
            return new StringContent(json, Encoding.UTF8, "application/json");
        }
    }
}
