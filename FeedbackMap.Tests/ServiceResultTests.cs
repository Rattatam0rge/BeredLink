
using FeedbackMap.Services;

namespace FeedbackMap.Tests;

public class ServiceResultTests
{
    [Fact]
    public void Ok_ReturnsSuccessfulResult()
    {
        var result = ServiceResult.Ok("Success");

        Assert.True(result.Success);
        Assert.Equal("Success", result.Message);
        Assert.False(result.Forbidden);
    }

    [Fact]
    public void Fail_ReturnsUnsuccessfulResult()
    {
        var result = ServiceResult.Fail("Something went wrong");

        Assert.False(result.Success);
        Assert.Equal("Something went wrong", result.Message);
    }

    [Fact]
    public void Deny_ReturnsForbiddenResult()
    {
        var result = ServiceResult.Deny();

        Assert.False(result.Success);
        Assert.True(result.Forbidden);
    }
}
