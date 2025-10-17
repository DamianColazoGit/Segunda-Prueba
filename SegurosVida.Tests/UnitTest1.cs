public class BasicTests
{
    [Fact]
    public void BasicTest_ShouldPass()
    {
        Assert.True(true);
    }

    [Fact]
    public void BasicMathTest_ShouldPass()
    {
        var result = 2 + 2;
        Assert.Equal(4, result);
    }

    [Fact]
    public async Task BasicAsyncTest_ShouldPass()
    {
        await Task.Delay(1);
        Assert.True(true);
    }
}