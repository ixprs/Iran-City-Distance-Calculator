namespace MAP
{
    internal class City : ICity
    {
        public string Name { get; private set; }
        public NE Loc { get; private set; }

        public City(string name, NE location)
        {
            Name = name;
            Loc = location;
        }
    }
}
