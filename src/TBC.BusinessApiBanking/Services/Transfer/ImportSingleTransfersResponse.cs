// Copyright (C) TBC Bank. All Rights Reserved.

using System.Collections.Generic;

namespace TBC.BusinessApiBanking
{
    public class ImportSingleTransfersResponse
    {
        public IEnumerable<SingleTransferResult> SingleTransferResults { get; set; }
    }
}
