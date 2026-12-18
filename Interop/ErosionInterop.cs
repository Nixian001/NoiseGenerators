using System.Runtime.InteropServices.JavaScript;

public partial class ErosionInterop
{
    [JSExport]
    public static double[] ThermalErode(double[] sourceMap, int iterations, double c, double T, bool trace = false)
    {
        return ThermalErosion.Erode(sourceMap, iterations, c, T, trace);
    }

    [JSExport]
    public static double[] HydroErode(double[] sourceMap, int iterations, bool trace = false)
    {
        return HydroErosion.Erode(sourceMap, iterations, trace);
    }

    [JSExport]
    public static double[] CombinedErosion(double[] sourceMap, 
        int titer, double tc, double tT, bool t_trace,
        int hiter, bool h_trace)
    {
        double[] basemap = ThermalErode(sourceMap, titer, tc, tT, t_trace);
        return HydroErode(basemap, hiter, h_trace);
    }
}