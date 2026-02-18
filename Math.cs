using System;

namespace exam2;

public class Math
{
const double Pi=3.14;
const double E = 2.71;
public double Abs(double value)
    {
        return value *-1;
    }
    public int Abs(int value)
    {
        return value * -1;
    }
    public double Pow( double x, double y)
    {
        double s=1;
        for(int i=0; i<y; i++)
        {
            s*=x;
        }
        return s;
    }
    public double Sqrt(int a)
    {
        for(int i=0; i<=a; i++)
        {
            if (i * i == a)
            {
                return i;
            }

        }
        return 0;
    }
    public int Max(int val1, int val2)
    {
        if (val1 > val2)
        {
            return val1;
        }
        else
        {
            return val2;
        }
    }
     public int Min(int val1, int val2)
    {
        if (val1 < val2)
        {
            return val2;
        }
        else
        {
            return val1;
        }
    }
}
