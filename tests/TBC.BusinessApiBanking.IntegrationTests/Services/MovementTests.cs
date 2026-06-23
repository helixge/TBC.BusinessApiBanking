// Copyright (C) TBC Bank. All Rights Reserved.

using System.Net;
using Microsoft.Extensions.DependencyInjection;
using RestEase;

namespace TBC.BusinessApiBanking.IntegrationTests.Services;

public class MovementTests : ServiceIntegrationTest
{
    private const string TestAccountNumber = "GE48TB7873440574631292";

    [Fact]
    public async Task MovementById_Debit_Succeeds()
    {
        // Arrange
        using var scope = App.Services.CreateScope();
        var client = scope.ServiceProvider.GetRequiredService<ITBCBusinessApiBankingClient>();

        // Act
        var response = await client.GetAccountMovementById("018716808825.1", CancellationToken.None);

        // Assert
        Assert.NotNull(response);
        Assert.NotNull(response.Transaction);
        Assert.Multiple(
            () => Assert.EndsWith(".1", response.Transaction.MovementId),
            () => Assert.True(response.Transaction.IsDebit));
    }

    [Fact]
    public async Task MovementById_DebitCredit_Succeeds()
    {
        // Arrange
        using var scope = App.Services.CreateScope();
        var client = scope.ServiceProvider.GetRequiredService<ITBCBusinessApiBankingClient>();

        // Act
        var response = await client.GetAccountMovementById("018716808825.2", CancellationToken.None);

        // Assert
        Assert.NotNull(response);
        Assert.NotNull(response.Transaction);
        Assert.Multiple(
            () => Assert.EndsWith(".2", response.Transaction.MovementId),
            () => Assert.False(response.Transaction.IsDebit));
    }

    [Fact]
    public async Task MovementById_Single_Succeeds()
    {
        // Arrange
        using var scope = App.Services.CreateScope();
        var client = scope.ServiceProvider.GetRequiredService<ITBCBusinessApiBankingClient>();

        // Act
        var response = await client.GetAccountMovementById("018383341565.1", CancellationToken.None);

        // Assert
        Assert.NotNull(response);
        Assert.NotNull(response.Transaction);
        Assert.Multiple(
            () => Assert.EndsWith(".1", response.Transaction.MovementId),
            () => Assert.True(response.Transaction.IsDebit));
    }

    [Fact]
    public async Task Movements_EmptyList_Succeeds()
    {
        // Arrange
        using var scope = App.Services.CreateScope();
        var client = scope.ServiceProvider.GetRequiredService<ITBCBusinessApiBankingClient>();

        var request = new GetAccountMovementsRequest()
        {
            PeriodFrom = new DateTime(2025, 01, 01),
            PeriodTo = new DateTime(2025, 01, 31),
            PageIndex = 0,
            PageSize = 100
        };

        // Act
        var response = await client.GetAccountMovements(request, CancellationToken.None);

        // Assert
        Assert.NotNull(response);
        Assert.Multiple(
            () => Assert.Equal(0, response.Total),
            () => Assert.Empty(response.Transactions));
    }

    [Fact]
    public async Task Movements_PeriodFilter_Succeeds()
    {
        // Arrange
        using var scope = App.Services.CreateScope();
        var client = scope.ServiceProvider.GetRequiredService<ITBCBusinessApiBankingClient>();

        var request = new GetAccountMovementsRequest()
        {
            PeriodFrom = new DateTime(2026, 02, 01),
            PeriodTo = new DateTime(2026, 06, 30),
            PageIndex = 0,
            PageSize = 100
        };

        // Act
        var response = await client.GetAccountMovements(request, CancellationToken.None);

        // Assert
        Assert.NotNull(response);
        Assert.NotNull(response.Transactions);
        AssertPager(response, expectedPageIndex: 0, expectedPageSize: 100);
    }

    [Fact]
    public async Task Movements_WithoutPeriodFilter_Succeeds()
    {
        // Arrange
        using var scope = App.Services.CreateScope();
        var client = scope.ServiceProvider.GetRequiredService<ITBCBusinessApiBankingClient>();

        var request = new GetAccountMovementsRequest()
        {
            PageIndex = 0,
            PageSize = 100
        };

        // Act
        var response = await client.GetAccountMovements(request, CancellationToken.None);

        // Assert
        Assert.NotNull(response);
        Assert.NotNull(response.Transactions);
        AssertPager(response, expectedPageIndex: 0, expectedPageSize: 100);
    }

    [Fact]
    public async Task Movements_PagingFirstPage_Succeeds()
    {
        // Arrange
        using var scope = App.Services.CreateScope();
        var client = scope.ServiceProvider.GetRequiredService<ITBCBusinessApiBankingClient>();

        var request = new GetAccountMovementsRequest()
        {
            PeriodFrom = new DateTime(2026, 02, 01),
            PeriodTo = new DateTime(2026, 06, 30),
            PageIndex = 0,
            PageSize = 20
        };

        // Act
        var response = await client.GetAccountMovements(request, CancellationToken.None);

        // Assert
        Assert.NotNull(response);
        Assert.NotNull(response.Transactions);
        AssertPager(response, expectedPageIndex: 0, expectedPageSize: 20);
    }

    [Fact]
    public async Task Movements_PagingNextPage1_Succeeds()
    {
        // Arrange
        using var scope = App.Services.CreateScope();
        var client = scope.ServiceProvider.GetRequiredService<ITBCBusinessApiBankingClient>();

        var request = new GetAccountMovementsRequest()
        {
            PeriodFrom = new DateTime(2026, 02, 01),
            PeriodTo = new DateTime(2026, 06, 30),
            PageIndex = 1,
            PageSize = 20
        };

        // Act
        var response = await client.GetAccountMovements(request, CancellationToken.None);

        // Assert
        Assert.NotNull(response);
        Assert.NotNull(response.Transactions);
        AssertPager(response, expectedPageIndex: 1, expectedPageSize: 20);
    }

    [Fact]
    public async Task Movements_PagingNextPage2_Succeeds()
    {
        // Arrange
        using var scope = App.Services.CreateScope();
        var client = scope.ServiceProvider.GetRequiredService<ITBCBusinessApiBankingClient>();

        var request = new GetAccountMovementsRequest()
        {
            PeriodFrom = new DateTime(2026, 02, 01),
            PeriodTo = new DateTime(2026, 06, 30),
            PageIndex = 2,
            PageSize = 20
        };

        // Act
        var response = await client.GetAccountMovements(request, CancellationToken.None);

        // Assert
        Assert.NotNull(response);
        Assert.NotNull(response.Transactions);
        AssertPager(response, expectedPageIndex: 2, expectedPageSize: 20);
    }

    [Fact]
    public async Task Movements_ByIbanGel_Succeeds()
    {
        // Arrange
        using var scope = App.Services.CreateScope();
        var client = scope.ServiceProvider.GetRequiredService<ITBCBusinessApiBankingClient>();

        var request = new GetAccountMovementsRequest()
        {
            AccountNumber = TestAccountNumber,
            AccountCurrencyCode = "GEL",
            PeriodFrom = new DateTime(2026, 06, 01),
            PeriodTo = new DateTime(2026, 06, 30),
            PageIndex = 0,
            PageSize = 100
        };

        // Act
        var response = await client.GetAccountMovements(request, CancellationToken.None);

        // Assert
        Assert.NotNull(response);
        Assert.NotNull(response.Transactions);
        AssertPager(response, expectedPageIndex: 0, expectedPageSize: 100);
    }

    [Fact]
    public async Task Movements_ByIbanUsd_Succeeds()
    {
        // Arrange
        using var scope = App.Services.CreateScope();
        var client = scope.ServiceProvider.GetRequiredService<ITBCBusinessApiBankingClient>();

        var request = new GetAccountMovementsRequest()
        {
            AccountNumber = TestAccountNumber,
            AccountCurrencyCode = "USD",
            PeriodFrom = new DateTime(2026, 06, 01),
            PeriodTo = new DateTime(2026, 06, 30),
            PageIndex = 0,
            PageSize = 100
        };

        // Act
        var response = await client.GetAccountMovements(request, CancellationToken.None);

        // Assert
        Assert.NotNull(response);
        Assert.NotNull(response.Transactions);
        AssertPager(response, expectedPageIndex: 0, expectedPageSize: 100);
    }

    [Fact]
    public async Task Movements_TimeStampFilter_Succeeds()
    {
        // Arrange
        using var scope = App.Services.CreateScope();
        var client = scope.ServiceProvider.GetRequiredService<ITBCBusinessApiBankingClient>();

        var request = new GetAccountMovementsRequest()
        {
            LastMovementTimeStamp = new DateTime(2026, 06, 09),
            PageIndex = 0,
            PageSize = 100
        };

        // Act
        var response = await client.GetAccountMovements(request, CancellationToken.None);

        // Assert
        Assert.NotNull(response);
        Assert.NotNull(response.Transactions);
        AssertPager(response, expectedPageIndex: 0, expectedPageSize: 100);
    }

    [Fact]
    public async Task Movements_NotAuthorized_ThrowsApiException()
    {
        // Arrange
        using var scope = App.Services.CreateScope();
        var client = scope.ServiceProvider.GetRequiredService<ITBCBusinessApiBankingClient>();

        var request = new GetAccountMovementsRequest()
        {
            PeriodFrom = new DateTime(2024, 01, 01),
            PeriodTo = new DateTime(2024, 01, 31),
            PageIndex = 0,
            PageSize = 100
        };

        // Act
        var exception = await Assert.ThrowsAsync<ApiException>(
            () => client.GetAccountMovements(request, CancellationToken.None));

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, exception.StatusCode);
    }

    [Fact]
    public async Task Movements_GeneralError_ThrowsApiException()
    {
        // Arrange
        using var scope = App.Services.CreateScope();
        var client = scope.ServiceProvider.GetRequiredService<ITBCBusinessApiBankingClient>();

        var request = new GetAccountMovementsRequest()
        {
            PeriodFrom = new DateTime(2024, 02, 01),
            PeriodTo = new DateTime(2024, 03, 31),
            PageIndex = 0,
            PageSize = 100
        };

        // Act
        var exception = await Assert.ThrowsAsync<ApiException>(
            () => client.GetAccountMovements(request, CancellationToken.None));

        // Assert
        Assert.Equal(HttpStatusCode.InternalServerError, exception.StatusCode);
    }

    private static void AssertPager(GetAccountMovementsResponse response, int expectedPageIndex, int expectedPageSize)
    {
        Assert.NotNull(response.Pager);
        var pager = Assert.Single(response.Pager);
        Assert.Multiple(
            () => Assert.Equal(expectedPageIndex, pager.PageIndex),
            () => Assert.Equal(expectedPageSize, pager.PageSize));
    }
}
