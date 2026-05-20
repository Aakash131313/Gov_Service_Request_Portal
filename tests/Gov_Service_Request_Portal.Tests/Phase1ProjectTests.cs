using Gov_Service_Request_Portal.Core.Enums;

namespace Gov_Service_Request_Portal.Tests;

public class Phase1ProjectTests
{
    [Fact]
    public void RequestStatus_ShouldStartWithSubmitted()
    {
        Assert.Equal(1, (int)RequestStatus.Submitted);
    }
}
