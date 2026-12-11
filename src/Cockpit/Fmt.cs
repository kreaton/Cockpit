using System.Globalization;

namespace Cockpit;

/// <summary>Small formatting helpers (always invariant culture so SVG attributes stay valid).</summary>
public static class Fmt
{
    /// <summary>Number for SVG attributes, max 2 decimals.</summary>
    public static string N(double v) =>
        double.IsFinite(v) ? v.ToString("0.##", CultureInfo.InvariantCulture) : "0";

    public static string I(double v, string format = "0") =>
        v.ToString(format, CultureInfo.InvariantCulture);

    public static double Norm360(double deg) => ((deg % 360) + 360) % 360;

    /// <summary>Smallest signed difference b - a in (-180, 180].</summary>
    public static double AngleDiff(double a, double b)
    {
        var d = Norm360(b - a);
        return d > 180 ? d - 360 : d;
    }
}
