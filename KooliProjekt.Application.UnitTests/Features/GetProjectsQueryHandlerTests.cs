using Xunit;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Features.Projects;

public class GetProjectsQueryHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsNull_WhenRequestIsNull()
    {
        // Arrange
        var handler = new GetProjectsQueryHandler(null);

        // Act
        var result = await handler.Handle(null, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Null(result.Value);
    }
}