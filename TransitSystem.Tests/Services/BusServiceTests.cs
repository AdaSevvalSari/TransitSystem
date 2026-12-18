using Moq;
using TransitSystem.Core.Constants;
using TransitSystem.Core.Entities;
using TransitSystem.Core.Exceptions;
using TransitSystem.Core.Interfaces;
using TransitSystem.Core.Services;

namespace TransitSystem.Tests.Services;

public class BusServiceTests
{
    private readonly Mock<IBusRepository> _buses = new();
    private readonly Mock<IBusPositionRepository> _positions = new();
    private readonly BusService _service;

    public BusServiceTests()
    {
        _buses.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(new Bus { Id = 1, Plate = "34 TT 400" });
        _positions.Setup(r => r.GetHistoryAsync(1, It.IsAny<DateTime>(), It.IsAny<CancellationToken>())).ReturnsAsync([]);
        _service = new BusService(_buses.Object, _positions.Object);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(BusHistory.MaxMinutes + 1)]
    [InlineData(int.MaxValue)]
    public async Task Positions_invalid_minutes_is_bad_request(int minutes)
    {
        var ex = await Assert.ThrowsAsync<BadRequestException>(() => _service.GetPositionsAsync(1, minutes));

        Assert.Equal("invalid_minutes", ex.Type);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(30)]
    [InlineData(BusHistory.MaxMinutes)]
    public async Task Positions_valid_minutes_reads_history(int minutes)
    {
        var before = DateTime.UtcNow;

        await _service.GetPositionsAsync(1, minutes);

        _positions.Verify(r => r.GetHistoryAsync(1,
            It.Is<DateTime>(since => since <= before.AddMinutes(-minutes).AddSeconds(1)
                                     && since >= before.AddMinutes(-minutes).AddSeconds(-1)),
            It.IsAny<CancellationToken>()));
    }

    [Fact]
    public async Task Positions_unknown_bus_is_not_found()
    {
        var ex = await Assert.ThrowsAsync<NotFoundException>(() => _service.GetPositionsAsync(999, 30));

        Assert.Equal("bus_not_found", ex.Type);
    }
}
