using LIGClaw.Desktop.Infrastructure.Platform;

namespace LIGClaw.Desktop.Tests;

public sealed class WindowsPlatformProfileTests
{
    [Fact]
    public void DetectsTheCurrentWindowsInstallation()
    {
        var profile = WindowsPlatformDetector.Detect();

        var productType = Microsoft.Win32.Registry.GetValue(
            @"HKEY_LOCAL_MACHINE\SYSTEM\CurrentControlSet\Control\ProductOptions", "ProductType", null);
        Assert.NotNull(productType);
        var isWorkstation = string.Equals(productType as string, "WinNT", StringComparison.OrdinalIgnoreCase);
        Assert.Equal(isWorkstation, profile.IsWorkstation);
        Assert.Equal(isWorkstation && OperatingSystem.IsWindowsVersionAtLeast(10, 0, 17763), profile.IsSupported);
    }

    [Theory]
    [InlineData(17763)]
    [InlineData(19045)]
    [InlineData(21999)]
    public void ClassifiesSupportedWindows10Builds(int build)
    {
        var profile = WindowsPlatformProfile.Classify(10, 0, build, isWorkstation: true);

        Assert.Equal(WindowsClientRelease.Windows10, profile.Release);
        Assert.True(profile.Supports(WindowsCapability.Win32DesktopShell));
        Assert.True(profile.Supports(WindowsCapability.UserNotification));
        Assert.True(profile.Supports(WindowsCapability.AppLaunch));
        Assert.True(profile.Supports(WindowsCapability.ExplorerContext));
        Assert.True(profile.Supports(WindowsCapability.UiAutomation));
        Assert.False(profile.Supports(WindowsCapability.Windows11Shell));
    }

    [Theory]
    [InlineData(22000)]
    [InlineData(22631)]
    [InlineData(26100)]
    [InlineData(30000)]
    public void ClassifiesWindows11AndFutureBuildsByCapability(int build)
    {
        var profile = WindowsPlatformProfile.Classify(10, 0, build, isWorkstation: true);

        Assert.Equal(WindowsClientRelease.Windows11OrLater, profile.Release);
        Assert.True(profile.Supports(WindowsCapability.Windows11Shell));
    }

    [Theory]
    [InlineData(17134, true)]
    [InlineData(20348, false)]
    public void RejectsUnsupportedOrServerPlatforms(int build, bool isWorkstation)
    {
        var profile = WindowsPlatformProfile.Classify(10, 0, build, isWorkstation);

        Assert.False(profile.IsSupported);
        Assert.Equal(WindowsCapability.None, profile.Capabilities);
    }
}
