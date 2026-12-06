using SampleWebAPI;
using SampleWebAPI.Controllers;
using Xunit;

namespace agenticsdlcpoc.Tests;

public class WeatherForecastControllerTests
{
    [Fact]
    public void Get_ReturnsFiveForecastsWithValidData()
    {
        // Arrange
        var controller = new WeatherForecastController();

        // Act
        var result = controller.Get();

        // Assert
        var forecasts = Assert.IsAssignableFrom<IEnumerable<WeatherForecast>>(result).ToList();
        Assert.Equal(5, forecasts.Count);

        Assert.All(forecasts, forecast =>
        {
            Assert.InRange(forecast.TemperatureC, -20, 54);
            Assert.False(string.IsNullOrWhiteSpace(forecast.Summary));
        });
    }
}
