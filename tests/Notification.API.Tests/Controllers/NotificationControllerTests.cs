namespace Notification.API.Tests.Controllers;

public class NotificationControllerTests
{
    private readonly Mock<INotificationRepository> _repositoryMock;
    private readonly NotificationController _controller;

    public NotificationControllerTests()
    {
        _repositoryMock = new Mock<INotificationRepository>();
        _controller = new NotificationController(_repositoryMock.Object);
    }

    [Fact]
    public async Task Notifications_ShouldReturnOkWithNotificationDtos_WhenNotificationsExist()
    {
        // Arrange
        var notifications = new List<NotificationLog>
        {
            new()
            {
                Id = 1,
                UserName = "user1",
                Message = "Order created successfully",
                SentDate = DateTime.UtcNow
            },
            new()
            {
                Id = 2,
                UserName = "user2",
                Message = "Order confirmed",
                SentDate = DateTime.UtcNow
            }
        };

        _repositoryMock.Setup(r => r.GetNotificationLogs()).ReturnsAsync(notifications);

        // Act
        var result = await _controller.Notifications();

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        okResult!.StatusCode.Should().Be(StatusCodes.Status200OK);

        var notificationDtos = okResult.Value as IEnumerable<NotificationDto>;
        var enumerable = notificationDtos!.ToList();
        enumerable.Should().NotBeNull();
        enumerable!.Should().HaveCount(2);
        enumerable.Should().Contain(n => n.Id == 1 && n.UserName == "user1");
        enumerable.Should().Contain(n => n.Id == 2 && n.UserName == "user2");
    }

    [Fact]
    public async Task Notifications_ShouldReturnOkWithEmptyList_WhenNoNotificationsExist()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetNotificationLogs()).ReturnsAsync(new List<NotificationLog>());

        // Act
        var result = await _controller.Notifications();

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        okResult!.StatusCode.Should().Be(StatusCodes.Status200OK);

        var notificationDtos = okResult.Value as IEnumerable<NotificationDto>;
        var enumerable = notificationDtos!.ToList();
        enumerable.Should().NotBeNull();
        enumerable!.Should().BeEmpty();
    }
}