// Copyright (C) TBC Bank. All Rights Reserved.

using System;

namespace TBC.BusinessApiBanking
{
    public class GetAccoutnStatementRequest
    {
        public string AccountNumber { get; set; }

        public string AccountCurrencyCode { get; set; }

        public DateTime PeriodFrom { get; set; }

        public DateTime PeriodTo { get; set; }
    }
}
