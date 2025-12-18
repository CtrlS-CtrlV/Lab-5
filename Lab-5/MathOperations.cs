using System;

public class MathOperations
{
    public double Add(double a, double b) => a + b;
    public double[] Add(double[] a, double[] b)
    {
        if (a.Length != b.Length) throw new ArgumentException("Масиви мають бути однакової довжини");
        double[] result = new double[a.Length];
        for (int i = 0; i < a.Length; i++) result[i] = a[i] + b[i];
        return result;
    }
}