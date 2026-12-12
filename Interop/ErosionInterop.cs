using System.Runtime.InteropServices.JavaScript;

public partial class ErosionInterop
{
    [JSExport]
    public static double[] Erode(double[] sourceMap, int iterations)
    {
        return ThermalErosion.Erode(sourceMap, iterations);
    }
}