using optimizerDuck.Services.Configuration;

namespace optimizerDuck.Test.Services.Configuration;

public sealed class ConfigManagerTests : IDisposable
{
    private readonly string _tempDirectory = Path.Combine(
        Path.GetTempPath(),
        $"optimizerDuck-config-{Guid.NewGuid():N}"
    );

    [Fact]
    public void ValidateConfig_MissingFile_CreatesEmptyConfigWithoutFormatException()
    {
        Directory.CreateDirectory(_tempDirectory);
        var configPath = Path.Combine(_tempDirectory, "appsettings.json");

        ConfigManager.ValidateConfig(configPath);

        Assert.Equal("{}", File.ReadAllText(configPath));
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-json")]
    [InlineData("{broken}")]
    public void ValidateConfig_InvalidContent_ResetsToEmptyConfig(string content)
    {
        Directory.CreateDirectory(_tempDirectory);
        var configPath = Path.Combine(_tempDirectory, "appsettings.json");
        File.WriteAllText(configPath, content);

        ConfigManager.ValidateConfig(configPath);

        Assert.Equal("{}", File.ReadAllText(configPath));
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDirectory))
            Directory.Delete(_tempDirectory, true);
    }
}
