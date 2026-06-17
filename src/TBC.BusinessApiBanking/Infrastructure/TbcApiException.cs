using System;

namespace TBC.BusinessApiBanking
{
    public class TbcApiException : Exception
    {
        public object DetailsObject { get; set; }

        public TbcApiException(string message)
            : base(message)
        {
        }

        public TbcApiException(string message, object detailsObject)
            : base(message)
        {
            DetailsObject = detailsObject;
        }

        public TbcApiException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
