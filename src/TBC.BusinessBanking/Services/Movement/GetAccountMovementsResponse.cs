// Copyright (C) TBC Bank. All Rights Reserved.

using System.Collections.Generic;

namespace TBC.BusinessBanking
{
    public class GetAccountMovementsResponse
    {
        public IEnumerable<AccountMovementTransaction> Transactions { get; set; }

        public IEnumerable<AccountMovementsPager> Pager { get; set; }

        public int Total { get; set; }
    }
}
