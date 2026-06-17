// Copyright (C) TBC Bank. All Rights Reserved.

using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;

namespace TBC.BusinessApiBanking.IntegrationTests.Services;

public abstract class ServiceIntegrationTest : IDisposable
{
    protected IHost App { get; init; }

    protected ServiceIntegrationTest()
    {
        App = BuildHost();
    }

    public void Dispose()
    {
        App.Dispose();
    }

    private static IHost BuildHost()
    {
        var builder = Host.CreateApplicationBuilder();
        builder.Configuration.AddUserSecrets<ServiceIntegrationTest>();
        builder.AddTBCBusinessApiBanking();

        var host = builder.Build();
        return host;
    }
}
