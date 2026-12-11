using System;

namespace MAP
{
    internal static class Distance
    {
        private const double EarthRadiusKm = 6371.0;

        // Returns the great-circle distance between two coordinates in kilometers.
        public static double Calcu(NE city1, NE city2)
        {
            if (city1 == null) throw new ArgumentNullException("city1");
            if (city2 == null) throw new ArgumentNullException("city2");

            double latitudeDifference = city2.N - city1.N;
            double longitudeDifference = city2.E - city1.E;

            double a = Math.Pow(Math.Sin(latitudeDifference / 2.0), 2.0)
                + Math.Cos(city1.N) * Math.Cos(city2.N)
                * Math.Pow(Math.Sin(longitudeDifference / 2.0), 2.0);

            // Protect against tiny floating-point errors outside the [0, 1] range.
            a = Math.Max(0.0, Math.Min(1.0, a));
            double centralAngle = 2.0 * Math.Asin(Math.Sqrt(a));

            return EarthRadiusKm * centralAngle;
        }
    }
}
