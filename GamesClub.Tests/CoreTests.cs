using GamesClubShared.Security;
using GamesClubShared.Utilities;

public class CoreTests
{
    [Theory]
    [InlineData(3600, 100, 100)]
    [InlineData(5400, 100, 150)]
    [InlineData(0, 100, 0)]
    public void Fee_is_correct(int seconds, int rate, int expected) =>
        Assert.Equal(expected, FeeCalculator.Calculate(seconds, rate));

    [Fact]
    public void Password_is_verified()
    {
        string hash = PasswordHasher.Hash("correct-password");

        Assert.True(PasswordHasher.Verify("correct-password", hash, out _));
        Assert.False(PasswordHasher.Verify("wrong-password", hash, out _));
    }
}
