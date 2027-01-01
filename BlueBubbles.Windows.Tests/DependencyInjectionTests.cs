using BlueBubbles.Core.Configuration;
using BlueBubbles.Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace BlueBubbles.Windows.Tests;

public class DependencyInjectionTests
{
    [Fact]
    public void RealSettingsService_ResolvesFromContainer()
    {
        // App.xaml.cs registers the concrete SettingsService, whose constructor takes optional
        // parameters (file path, credential store). Guards against a signature change that only
        // fails when the container actually builds it at startup.
        var services = new ServiceCollection();
        services.AddSingleton<AppSettings>();
        services.AddSingleton<ServerConfiguration>();
        services.AddSingleton<ICredentialService, StubCredentialService>();
        services.AddSingleton<ISettingsService, SettingsService>();

        var sp = services.BuildServiceProvider();

        Assert.IsType<SettingsService>(sp.GetRequiredService<ISettingsService>());
    }

    [Fact]
    public void ServerConfiguration_HasValidFcmData_ReturnsFalse_WhenEmpty()
    {
        var config = new ServerConfiguration();
        Assert.False(config.HasValidFcmData);
    }

    [Fact]
    public void ServerConfiguration_HasValidFcmData_ReturnsTrue_WhenPopulated()
    {
        var config = new ServerConfiguration
        {
            FcmProjectId = "test-project",
            FcmApiKey = "test-key",
            FcmApplicationId = "test-app-id"
        };
        Assert.True(config.HasValidFcmData);
    }

    // Stubs
    private class StubCredentialService : ICredentialService
    {
        public void SavePassword(string password) { }
        public string? GetPassword() => null;
        public void DeletePassword() { }
    }
}
