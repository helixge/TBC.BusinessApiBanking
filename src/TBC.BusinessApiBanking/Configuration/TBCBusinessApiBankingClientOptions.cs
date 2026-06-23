using System.ComponentModel.DataAnnotations;

namespace TBC.BusinessApiBanking
{
    public class TBCBusinessApiBankingClientOptions
    {
        [Required]
        [MinLength(1)]
        public string ApiKey { get; set; }

        [Required]
        [MinLength(1)]
        public string ApiSecret { get; set; }

        [Url]
        public string OAuthUrl { get; set; }

        [Url]
        public string ApiBaseUrl { get; set; }

        public string OAuthUrlOrDefault()
        {
            if (string.IsNullOrWhiteSpace(OAuthUrl))
            {
                return Constants.DefaultOAuthUrl;
            }

            return OAuthUrl;
        }

        public string ApiBaseUrlOrDefault()
        {
            if (string.IsNullOrWhiteSpace(ApiBaseUrl))
            {
                return Constants.DefaultBaseUrl;
            }

            if (ApiBaseUrl.EndsWith("/") is false)
            {
                return $"{ApiBaseUrl}/";
            }
            return ApiBaseUrl;
        }
    }
}
