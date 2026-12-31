using RoceTool.Web;

namespace RoceTool.Tests;

public sealed class NumberPresentationTests
{
    [Fact]
    public void UnknownIsDistinctFromAnExplicitZero()
    {
        Assert.Equal("missing", NumberPresentation.Tone(null));
        Assert.Equal("neutral", NumberPresentation.Tone(0m));
    }

    [Fact]
    public void DirectionMatchesDisplayedPrecisionInsteadOfUnroundedNoise()
    {
        Assert.Equal("neutral", NumberPresentation.Tone(0.004m, "N2"));
        Assert.Equal("neutral", NumberPresentation.Tone(-0.004m, "N2"));
        Assert.Equal("positive", NumberPresentation.Tone(0.006m, "N2"));
        Assert.Equal("negative", NumberPresentation.Tone(-0.006m, "N2"));
        Assert.Equal("neutral", NumberPresentation.Tone(0.4m, "N0"));
        Assert.Equal("positive", NumberPresentation.Tone(0.6m, "N0"));
    }

    [Fact]
    public void BasisPointsCanRetainDirectionWhenPercentagePointsDisplayZero()
    {
        Assert.Equal("neutral", NumberPresentation.Tone(0.0001m, "0.##"));
        Assert.Equal("positive", NumberPresentation.Tone(0.01m, "0.##"));
        Assert.Equal("negative", NumberPresentation.Tone(-0.01m, "0.##"));
    }

    [Fact]
    public void GroupedAmountsAndExplicitSignedFormatsKeepTheirDirection()
    {
        Assert.Equal("positive", NumberPresentation.Tone(1234567.89m, "N2"));
        Assert.Equal("negative", NumberPresentation.Tone(-1234567.89m, "+#,##0.####;-#,##0.####;0"));
    }
}
