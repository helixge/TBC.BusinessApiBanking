// Copyright (C) TBC Bank. All Rights Reserved.

using Microsoft.Extensions.DependencyInjection;

namespace TBC.BusinessApiBanking.IntegrationTests.Services;

public class StatementTests : ServiceIntegrationTest
{
    [Fact]
    public async Task Statement_ValidRequest_Succeeds()
    {
        // Arrange
        using var scope = App.Services.CreateScope();
        var client = scope.ServiceProvider.GetRequiredService<ITBCBusinessApiBankingClient>();

        var request = new GetAccoutnStatementRequest()
        {
            AccountCurrencyCode = "GEL",
            AccountNumber = "1",
            PeriodFrom = DateTime.Now.AddDays(-7),
            PeriodTo = DateTime.Now
        };

        // Act
        var response = await client.GetAccountStatement(request, CancellationToken.None);

        // Assert
        Assert.Multiple(
            () => Assert.Equal(DateTime.Now.AddDays(-7), response.OpeningDate),
            () => Assert.Equal(0, response.OpeningBalance),
            () => Assert.Equal(DateTime.Now, response.ClosingDate),
            () => Assert.Equal(0, response.ClosingBalance),
            () => Assert.Equal(0, response.CreditSum),
            () => Assert.Equal(0, response.DebitSum),
            () => Assert.Equal("GEL", response.Currency),
            () => Assert.Equal("1", response.AccountNumber)
        );
    }
}
