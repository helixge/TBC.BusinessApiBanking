// Copyright (C) TBC Bank. All Rights Reserved.

using Microsoft.Extensions.DependencyInjection;

namespace TBC.BusinessApiBanking.IntegrationTests.Services;

public class StatementTests : ServiceIntegrationTest
{
    [Fact]
    public async Task Statement_ValidRequest1_Succeeds()
    {
        // Arrange
        using var scope = App.Services.CreateScope();
        var client = scope.ServiceProvider.GetRequiredService<ITBCBusinessApiBankingClient>();

        var request = new GetAccoutnStatementRequest()
        {
            AccountCurrencyCode = "GEL",
            AccountNumber = "GE48TB7873440574631292",
            PeriodFrom = new DateTime(2025, 01, 01),
            PeriodTo = new DateTime(2025, 03, 01)
        };

        // Act
        var response = await client.GetAccountStatement(request, CancellationToken.None);

        // Assert
        Assert.Multiple(
            () => Assert.Equal(new DateTime(2025, 01, 01), response.OpeningDate),
            () => Assert.Equal(1000.50M, response.OpeningBalance),
            () => Assert.Equal(new DateTime(2025, 03, 01), response.ClosingDate),
            () => Assert.Equal(1250.00M, response.ClosingBalance),
            () => Assert.Equal(500.25M, response.CreditSum),
            () => Assert.Equal(250.75M, response.DebitSum),
            () => Assert.Equal("GEL", response.Currency),
            () => Assert.Equal("GE48TB7873440574631292", response.AccountNumber)
        );
    }

    [Fact]
    public async Task Statement_ValidRequest2_Succeeds()
    {
        // Arrange
        using var scope = App.Services.CreateScope();
        var client = scope.ServiceProvider.GetRequiredService<ITBCBusinessApiBankingClient>();

        var request = new GetAccoutnStatementRequest()
        {
            AccountCurrencyCode = "USD",
            AccountNumber = "GE48TB7873440574631292",
            PeriodFrom = new DateTime(2025, 03, 01),
            PeriodTo = new DateTime(2025, 06, 01)
        };

        // Act
        var response = await client.GetAccountStatement(request, CancellationToken.None);

        // Assert
        Assert.Multiple(
            () => Assert.Equal(new DateTime(2025, 03, 01), response.OpeningDate),
            () => Assert.Equal(new DateTime(2025, 06, 01), response.ClosingDate),
            () => Assert.Equal(0, response.OpeningBalance),
            () => Assert.Equal(0, response.ClosingBalance),
            () => Assert.Equal(0, response.CreditSum),
            () => Assert.Equal(0, response.DebitSum),
            () => Assert.Equal("USD", response.Currency),
            () => Assert.Equal("GE48TB7873440574631292", response.AccountNumber)
        );
    }
}
