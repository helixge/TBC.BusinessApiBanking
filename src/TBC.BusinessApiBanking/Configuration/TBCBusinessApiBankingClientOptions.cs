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

        public TbcEnvironment Environment { get; set; }

        public string GetOAuthUrl()
        {
            switch (Environment)
            {
                case TbcEnvironment.Test:
                    return Constants.TestOAuthUrl;
                case TbcEnvironment.Production:
                default:
                    return Constants.ProductionOAuthUrl;
            }
        }

        public string GetApiBaseUrl()
        {
            switch (Environment)
            {
                case TbcEnvironment.Test:
                    return Constants.TestBaseUrl;
                case TbcEnvironment.Production:
                default:
                    return Constants.ProductionBaseUrl;
            }
        }
    }
}
