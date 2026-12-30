namespace Barandaz.Domian.Locations
{
    /// <summary>
    /// شهر — وابسته به استان
    /// </summary>
    public class City
    {
        public int Id { get; private set; }
        public int ProvinceId { get; private set; }
        public string Name { get; private set; } = string.Empty;

        private City() { } // برای EF

        public City(int id, int provinceId, string name)
        {
            Id = id;
            ProvinceId = provinceId;
            Name = name;
        }
    }
}
