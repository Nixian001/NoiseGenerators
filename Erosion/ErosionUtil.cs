public class ErosionUtil
{
    public static int Mod(int x, int m)
    {
        if (x < m && x >= 0) return x;

        if (x == -1) return m - 1;
        else return 0;
    }
}