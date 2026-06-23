// Copyright (C) TBC Bank. All Rights Reserved.

using System.Collections.Generic;

namespace TBC.BusinessApiBanking
{
    public class ImportSingleTransfersRequest
    {
        public IEnumerable<SingleTransferOrder> SingleTransferOrders { get; set; }
    }
}
