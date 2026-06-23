// Copyright (C) TBC Bank. All Rights Reserved.

using System.Text.Json.Serialization;

namespace TBC.BusinessApiBanking
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum TransferType
    {
        TransferToOwnAccount,
        TransferWithinBank,
        TransferToOtherBankNationalCurrency,
        TransferToOtherBankForeignCurrency,
        TreasuryTransfer
    }
}
