# TBC Bank Business API Banking .NET Client

[![NuGet Version](https://img.shields.io/nuget/v/Helix.TBC.BusinessApiBanking)](https://www.nuget.org/packages/Helix.TBC.BusinessApiBanking)

[Helix.TBC.BusinessApiBanking](https://www.nuget.org/packages/Helix.TBC.BusinessApiBanking) is a .NET client library for the TBC Bank Business API Banking platform. It provides typed access to account statements, account movements, and single/batch transfer operations, including OAuth authentication and token management out of the box.

## How To Use

> See [ASP.NET Core integration guide](#integrating-with-aspnet-core) below ⬇️

### Define Options

Configure the client with your TBC Bank Business API Banking credentials:

```csharp
var clientOptions = new TBCBusinessApiBankingClientOptions()
{
    ApiKey = "your-api-key",
    ApiSecret = "your-api-secret"
};
```

If you would like to develop on mock data without needing access to a production account, target the test environment:

```csharp
var clientOptions = new TBCBusinessApiBankingClientOptions()
{
    ApiKey = "your-api-key",
    ApiSecret = "your-api-secret",
    Environment = TbcEnvironment.Test
};
```

* **ApiKey** (string) - **Required**
  Your API key (consumer key) provided by TBC Bank.

* **ApiSecret** (string) - **Required**
  Your API secret (consumer secret) provided by TBC Bank.

* **Environment** (`TbcEnvironment`) - *Optional*
  Selects which TBC Bank endpoints to use. Defaults to `TbcEnvironment.Production`.
  * `TbcEnvironment.Production` - `https://api.tbcbank.ge`
  * `TbcEnvironment.Test` - `https://test-api.tbcbank.ge`

## Account Statement Methods

* **GetAccountStatement** \
  Retrieve an account statement for a given account and currency over a date range.

  ```csharp
  var statement = await client.GetAccountStatement(new GetAccoutnStatementRequest
  {
      AccountNumber = "GE00TB0000000000000000",
      AccountCurrencyCode = "GEL",
      PeriodFrom = DateTime.Today.AddDays(-30),
      PeriodTo = DateTime.Today
  }, cancellationToken);
  ```

## Account Movement Methods

* **GetAccountMovements** \
  Retrieve a paged list of account movements (transactions). All filter properties except the account are optional.

  ```csharp
  var movements = await client.GetAccountMovements(new GetAccountMovementsRequest
  {
      AccountNumber = "GE00TB0000000000000000",
      AccountCurrencyCode = "GEL",
      PeriodFrom = DateTime.Today.AddDays(-7),
      PeriodTo = DateTime.Today,
      PageIndex = 0,
      PageSize = 50
  }, cancellationToken);
  ```

* **GetAccountMovementById** \
  Retrieve a single account movement by its identifier.

  ```csharp
  var movement = await client.GetAccountMovementById("movement-id", cancellationToken);
  ```

## Transfer Methods

* **ImportSingleTransfers** \
  Import one or more single transfer orders for processing.

  ```csharp
  var result = await client.ImportSingleTransfers(new ImportSingleTransfersRequest
  {
      SingleTransferOrders = new[]
      {
          new SingleTransferOrder
          {
              TransferType = TransferType.TransferWithinBank,
              TransferExternalId = "ext-001",
              DebitAccount = new AccountIdentification
              {
                  AccountNumber = "GE00TB0000000000000000",
                  AccountCurrencyCode = "GEL"
              },
              CreditAccount = new AccountIdentification
              {
                  AccountNumber = "GE00TB1111111111111111",
                  AccountCurrencyCode = "GEL"
              },
              Amount = new Money { Amount = 12.60m, Currency = "GEL" },
              BeneficiaryName = "Jane Doe",
              Description = "Invoice #254"
          }
      }
  }, cancellationToken);
  ```

* **ImportBatchTransfer** \
  Import a batch transfer order containing multiple transfers grouped under a single batch.

  ```csharp
  var result = await client.ImportBatchTransfer(request, cancellationToken);
  ```

* **GetSingleTransferStatus** \
  Get the current status of a single transfer by its bank transfer id.

  ```csharp
  var status = await client.GetSingleTransferStatus(transferId, cancellationToken);
  ```

* **GetBatchTransferStatus** \
  Get the current status of a batch transfer by its bank batch id.

  ```csharp
  var status = await client.GetBatchTransferStatus(batchId, cancellationToken);
  ```

* **GetSingleTransferId** \
  Resolve the bank-assigned single transfer id from your own external id.

  ```csharp
  var id = await client.GetSingleTransferId("ext-001", cancellationToken);
  ```

* **GetBatchTransferId** \
  Resolve the bank-assigned batch transfer id from your own external id.

  ```csharp
  var id = await client.GetBatchTransferId("batch-ext-001", cancellationToken);
  ```

## Integrating with ASP.NET Core

Follow these steps to integrate the client with your ASP.NET Core application:

### 1. Configure appsettings.json

Add the TBC Business API Banking configuration section to your `appsettings.json`:

```json
{
  "TBCBusinessApiBanking": {
    "ApiKey": "your-api-key",
    "ApiSecret": "your-api-secret"
  }
}
```

`Environment` is optional and defaults to `Production`. If you want to develop against mock data instead of production data, set it to `Test` to target the test environment:

```json
{
  "TBCBusinessApiBanking": {
    "ApiKey": "your-api-key",
    "ApiSecret": "your-api-secret",
    "Environment": "Test"
  }
}
```

### 2. Register Services in Program.cs

Register the TBC Business API Banking services:

```csharp
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Option 1: Use the IHostApplicationBuilder extension with the default section name (recommended)
builder.AddTBCBusinessApiBanking();

// Option 2: Use a custom configuration section name
builder.AddTBCBusinessApiBanking("CustomSectionName");

// Option 3: Register directly on IServiceCollection
builder.Services.AddTBCBusinessApiBanking(
    builder.Configuration,
    "TBCBusinessApiBanking");

var app = builder.Build();
```

### 3. Inject and Use the Client

Inject `ITBCBusinessApiBankingClient` into your controllers or services:

```csharp
[ApiController]
[Route("api/[controller]")]
public class BankingController : ControllerBase
{
    private readonly ITBCBusinessApiBankingClient _bankingClient;
    private readonly ILogger<BankingController> _logger;

    public BankingController(
        ITBCBusinessApiBankingClient bankingClient,
        ILogger<BankingController> logger)
    {
        _bankingClient = bankingClient;
        _logger = logger;
    }

    [HttpGet("statement")]
    public async Task<IActionResult> GetStatement(
        string accountNumber,
        string currencyCode,
        CancellationToken cancellationToken)
    {
        var statement = await _bankingClient.GetAccountStatement(new GetAccoutnStatementRequest
        {
            AccountNumber = accountNumber,
            AccountCurrencyCode = currencyCode,
            PeriodFrom = DateTime.Today.AddDays(-30),
            PeriodTo = DateTime.Today
        }, cancellationToken);

        return Ok(statement);
    }
}
```

## Error Handling

The library throws `TbcApiException` for API-related errors. The exception exposes a `DetailsObject` property carrying additional error details returned by the bank. Always wrap API calls in try-catch blocks:

```csharp
try
{
    var statement = await _bankingClient.GetAccountStatement(request, cancellationToken);
    // Process successful response
}
catch (TbcApiException ex)
{
    _logger.LogError(ex, "TBC Business API Banking error: {Details}", ex.DetailsObject);
    // Handle API error
}
catch (Exception ex)
{
    _logger.LogError(ex, "Unexpected error");
    // Handle unexpected error
}
```

## Requirements

- .NET Standard 2.0 compatible runtime (.NET Framework 4.6.1+ / .NET Core 2.0+ / .NET 5.0 or higher)
- Active TBC Bank Business API Banking account with API credentials (`bab_accounts` and/or `bab_transfers` scopes)
