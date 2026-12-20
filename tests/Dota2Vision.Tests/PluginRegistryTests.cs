using Dota2Vision.PluginLoader;
using Xunit;

namespace Dota2Vision.Tests;

public class PluginRegistryTests
{
    [Fact]
    public void LoadAll_returns_zero_when_root_missing()
    {
        var registry = new PluginRegistry("/nonexistent/path/for/dota2vision");
        Assert.Equal(0, registry.LoadAll());
        Assert.Empty(registry.Visuals);
    }

    [Fact]
    public void Unload_unknown_plugin_returns_false()
    {
        var registry = new PluginRegistry("/tmp");
        Assert.False(registry.Unload("plugin.doesnotexist"));
    }
}