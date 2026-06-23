// Copyright (C) TBC Bank. All Rights Reserved.

using System.Collections.Generic;

namespace TBC.BusinessApiBanking
{
    public class GetTransferOrderStatusResponse
    {
        public string Status { get; set; }

        public TransferStatusInfo SingleTransferData { get; set; }

        public IEnumerable<TransferStatusInfo> BatchTransferData { get; set; }
    }
}
