namespace Cockpit.Services;

public enum UnitSystem { Aviation, Metric }

public static class Units
{
    public static double Speed(double mps, UnitSystem u) => u == UnitSystem.Aviation ? mps * 1.943844 : mps * 3.6;
    public static string SpeedUnit(UnitSystem u) => u == UnitSystem.Aviation ? "kt" : "km/h";

    public static double Altitude(double m, UnitSystem u) => u == UnitSystem.Aviation ? m * 3.280840 : m;
    public static string AltitudeUnit(UnitSystem u) => u == UnitSystem.Aviation ? "ft" : "m";

    public static double Vertical(double mps, UnitSystem u) => u == UnitSystem.Aviation ? mps * 196.850394 : mps;
    public static string VerticalUnit(UnitSystem u) => u == UnitSystem.Aviation ? "fpm" : "m/s";
}
