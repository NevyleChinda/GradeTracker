using GradeTracker.Core;
using Xunit;

namespace GradeTracker.Tests;
/* Name: Nevyle Chinda
 *Filename: GradeCalculatorTests.cs
 * Description: This class contains unit tests for the GradeCalculator class.
 * Date: 2026-12-16
 */
public class GradeCalculatorTests
{
    // xUnit creates a brand-new copy of this class for every test,
    // so each test gets its own fresh calculator.
    private readonly GradeCalculator _calc = new GradeCalculator();

    // [Fact] = one test with no inputs.
    [Fact]
    public void ToLetter_100Percent_ReturnsAPlus()
    {
        string result = _calc.ToLetter(100);

        Assert.Equal("A+", result);
    }

    // [Theory] + [InlineData] = the same test run once for each row.
    // The boundary values (89.99 & 90) are where errors are.
    [Theory]
    [InlineData(90.0, "A+")]
    [InlineData(89.99, "A")]
    [InlineData(80.0, "A")]
    [InlineData(79.99, "B")]
    [InlineData(70.0, "B")]
    [InlineData(60.0, "C")]
    [InlineData(50.0, "D")]
    [InlineData(49.99, "F")]
    [InlineData(0.0, "F")]
    public void ToLetter_ReturnsCorrectLetter(double percent, string expected)
    {
        string result = _calc.ToLetter(percent);

        Assert.Equal(expected, result);
    }

    // Assert.Throws checks that bad input causes the right exception.
    [Theory]
    [InlineData(-1.0)]
    [InlineData(100.5)]
    public void ToLetter_OutOfRange_Throws(double percent)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _calc.ToLetter(percent));
    }

    [Fact]
    public void Average_OfThreeScores_IsCorrect()
    {
        var scores = new List<double> { 80, 90, 100 };

        double result = _calc.Average(scores);

        Assert.Equal(90.0, result, 2); // 2 = compare to 2 decimal places
    }

    [Fact]
    public void Average_EmptyList_Throws()
    {
        Assert.Throws<ArgumentException>(() => _calc.Average(new List<double>()));
    }

    // [MemberData] = the test rows come from a property instead of being written on the test.
    public static TheoryData<List<double>, double> AverageCases => new TheoryData<List<double>, double>
    {
        { new List<double> { 80, 90, 100 }, 90.0 },
        { new List<double> { 70, 85 }, 77.5 },
        { new List<double> { 100 }, 100.0 }
    };

    [Theory]
    [MemberData(nameof(AverageCases))]
    public void Average_ReturnsExpectedValue(List<double> scores, double expected)
    {
        double result = _calc.Average(scores);

        Assert.Equal(expected, result, 2);
    }

    [Theory]
    [InlineData(100.0, true)]
    [InlineData(50.0, true)]
    [InlineData(49.9, false)]
    [InlineData(0.0, false)]
    public void IsPassing_ReturnsExpectedResult(double percent, bool expected)
    {
        bool result = _calc.IsPassing(percent);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void Highest_ReturnsLargestScore()
    {
        var scores = new List<double> { 72, 95, 88 };

        double result = _calc.Highest(scores);

        Assert.Equal(95.0, result, 2);
    }

    [Fact]
    public void Highest_SingleScore_ReturnsThatScore()
    {
        var scores = new List<double> { 64.5 };

        double result = _calc.Highest(scores);

        Assert.Equal(64.5, result, 2);
    }

    [Fact]
    public void Highest_HighestIsFirst_ReturnsIt()
    {
        var scores = new List<double> { 100, 40, 55 };

        double result = _calc.Highest(scores);

        Assert.Equal(100.0, result, 2);
    }

    [Fact]
    public void Highest_EmptyList_Throws()
    {
        Assert.Throws<ArgumentException>(() => _calc.Highest(new List<double>()));
    }
}