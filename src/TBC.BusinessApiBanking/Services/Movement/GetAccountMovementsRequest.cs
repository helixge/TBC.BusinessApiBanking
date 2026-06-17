// Copyright (C) TBC Bank. All Rights Reserved.

using System;

namespace TBC.BusinessApiBanking
{
    public class GetAccountMovementsRequest
    {
        public string AccountNumber { get; set; }
        public string AccountCurrencyCode { get; set; }
        public DateTime? PeriodFrom { get; set; }
        public DateTime? PeriodTo { get; set; }
        public DateTime? LastMovementTimeStamp { get; set; }
        public int? PageIndex { get; set; }
        public int? PageSize { get; set; }
    }
}
