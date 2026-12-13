using System.Runtime.InteropServices.JavaScript;

public partial class ErosionInterop
{
    [JSExport]
    public static double[] Erode(double[] sourceMap, int iterations, int c, bool trace = false)
    {
        return ThermalErosion.Erode(sourceMap, iterations, c, trace);
    }
}