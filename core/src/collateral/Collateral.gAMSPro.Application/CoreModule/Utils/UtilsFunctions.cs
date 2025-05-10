using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Geolocation;

namespace Collateral.gAMSPro.CoreModule.Utils
{
    public static class UtilsFunctions
    {
        public static string IntToRoman(int num)
        {
            List<string> M = new() { "", "M", "MM", "MMM" };
            List<string> C = new() { "", "C", "CC", "CCC", "CD", "D", "DC", "DCC", "DCCC", "CM" };
            List<string> X = new() { "", "X", "XX", "XXX", "XL", "L", "LX", "LXX", "LXXX", "XC" };
            List<string> I = new() { "", "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX" };
            return M[num / 1000] + C[(num % 1000) / 100] + X[(num % 100) / 10] + I[num % 10];
        }

        public static double CalculateDistance(string coord1, string coord2)
        {
            // Parse the input strings to extract latitude and longitude
            var coord1Parts = coord1.Split(',').Select(part => part.Trim()).ToArray();
            var coord2Parts = coord2.Split(',').Select(part => part.Trim()).ToArray();

            if (coord1Parts.Length != 2 || coord2Parts.Length != 2)
            {
                throw new ArgumentException("Coordinates must be in the format 'latitude, longitude'.");
            }

            if (!double.TryParse(coord1Parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out double lat1) ||
                !double.TryParse(coord1Parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out double lon1) ||
                !double.TryParse(coord2Parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out double lat2) ||
                !double.TryParse(coord2Parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out double lon2))
            {
                throw new ArgumentException("Invalid latitude or longitude values.");
            }

            // Create Coordinate instances
            var coord1Location = new Coordinate(lat1, lon1);
            var coord2Location = new Coordinate(lat2, lon2);

            // Calculate the distance in kilometers using the Geolocation library
            double distance = GeoCalculator.GetDistance(coord1Location, coord2Location, 1, DistanceUnit.Kilometers);

            return distance;
        }

    }
}
