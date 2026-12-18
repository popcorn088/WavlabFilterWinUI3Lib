using System;
using System.Numerics;

namespace WavlabFilterWinUI3Lib
{
    public static class Characteristics
    {
        public static Complex FrequencyResponse(double[] numCoefs, double[] denCoefs, double normalizedFrequency)
        {
            Complex numerator = 0;
            Complex denominator = 1.0;
            double omega = 2 * Math.PI * normalizedFrequency;
            for (int i = 0; i < numCoefs.Length; i++)
            {
                numerator += numCoefs[i] * Complex.Exp(-Complex.ImaginaryOne * omega * i);
            }
            for (int i = 0; i < denCoefs.Length; i++)
            {
                denominator += denCoefs[i] * Complex.Exp(-Complex.ImaginaryOne * omega * i);
            }
            return numerator / denominator;
        }

        public static double Type1FrequencyResponse(double[] numCoefs, double normalizedFrequency)
        {
            double omega = 2 * Math.PI * normalizedFrequency;
            double sum = numCoefs[0];
            for (int i = 1; i < numCoefs.Length; i++)
            {
                sum += 2 * numCoefs[i] * Math.Cos(i * omega);
            }
            return sum;
        }

        public static double Type2FrequencyResponse(double[] numCoefs, double normalizedFrequency)
        {
            double omega = 2 * Math.PI * normalizedFrequency;
            double sum = 0.0;
            for (int i = 0; i < numCoefs.Length; i++)
            {
                sum += 2 * numCoefs[i] * Math.Cos((i - 1.0 / 2.0) * omega);
            }
            return sum;
        }

        public static double Type3FrequencyResponse(double[] numCoefs, double normalizedFrequency)
        {
            double omega = 2 * Math.PI * normalizedFrequency;
            double sum = numCoefs[0];
            for (int i = 1; i < numCoefs.Length; i++)
            {
                sum += 2 * numCoefs[i] * Math.Sin(i * omega);
            }
            return sum;
        }

        public static double Type4FrequencyResponse(double[] numCoefs, double normalizedFrequency)
        {
            double omega = 2 * Math.PI * normalizedFrequency;
            double sum = 0.0;
            for (int i = 0; i < numCoefs.Length; i++)
            {
                sum += 2 * numCoefs[i] * Math.Sin((i - 1.0 / 2.0) * omega);
            }
            return sum;
        }
    }
}
