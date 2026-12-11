namespace MAP
{
    // Geographic coordinates are stored in radians for the Haversine formula.
    internal class NE
    {
        public double N { get; private set; } // Latitude
        public double E { get; private set; } // Longitude

        public NE(double latitudeDegrees, double longitudeDegrees)
        {
            N = latitudeDegrees * System.Math.PI / 180.0;
            E = longitudeDegrees * System.Math.PI / 180.0;
        }
    }
}
