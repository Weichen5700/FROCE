using System.Globalization;

namespace RoceTool.Web;

/// <summary>Describes a displayed change's direction, never an investment-quality judgment.</summary>
public static class NumberPresentation
{
    public static string Tone(decimal? value, string format = "N2")
    {
        if (value is null) return "missing";
        // Match the view's precision before choosing a color, including pp versus bp.
        var text = value.Value.ToString(format, CultureInfo.InvariantCulture);
        if (!decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var displayed))
            return "neutral";
        return displayed > 0 ? "positive" : displayed < 0 ? "negative" : "neutral";
    }
}
