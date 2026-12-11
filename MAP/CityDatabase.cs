using System;
using System.Collections.Generic;
using System.Linq;

namespace MAP
{
    internal static class CityDatabase
    {
        public static readonly List<City> All = new List<City>
        {
            new City("Tabriz", new NE(38.08, 46.29)),
            new City("Orumiyeh", new NE(37.55, 45.07)),
            new City("Ardabil", new NE(38.25, 48.30)),
            new City("Zanjan", new NE(36.67, 48.48)),
            new City("Tehran", new NE(35.69, 51.39)),
            new City("Arak", new NE(34.09, 49.69)),
            new City("Esfahan", new NE(32.66, 51.68)),
            new City("Karaj", new NE(35.83, 50.99)),
            new City("Ilam", new NE(33.64, 46.42)),
            new City("Bushehr", new NE(28.92, 50.83)),
            new City("Shahre-Kord", new NE(32.33, 50.83)),
            new City("Birjand", new NE(32.87, 59.22)),
            new City("Mashhad", new NE(36.30, 59.60)),
            new City("Bojnurd", new NE(37.27, 57.34)),
            new City("Ahvaz", new NE(31.32, 48.68)),
            new City("Semnan", new NE(35.57, 53.38)),
            new City("Zahedan", new NE(29.50, 60.86)),
            new City("Shiraz", new NE(29.59, 52.58)),
            new City("Qazvin", new NE(36.27, 50.00)),
            new City("Qom", new NE(34.64, 50.88)),
            new City("Sanandaj", new NE(35.32, 46.99)),
            new City("Kerman", new NE(30.28, 57.08)),
            new City("Kermanshah", new NE(34.31, 47.06)),
            new City("Yasuj", new NE(30.67, 51.59)),
            new City("Gorgan", new NE(36.84, 54.44)),
            new City("Rasht", new NE(37.28, 49.59)),
            new City("KhorramAbad", new NE(33.48, 48.35)),
            new City("Sari", new NE(36.56, 53.06)),
            new City("BandarAbbas", new NE(27.19, 56.28)),
            new City("Hamadan", new NE(34.80, 48.51)),
            new City("Yazd", new NE(31.90, 54.37))
        };

        public static City GetCity(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return null;

            return All.FirstOrDefault(city =>
                string.Equals(city.Name, name.Trim(), StringComparison.OrdinalIgnoreCase));
        }
    }
}
