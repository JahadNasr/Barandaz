namespace Barandaz.Domian.Locations
{
    /// <summary>
    /// استان — داده پایه برای انتخاب استان/شهر در فرم‌ها (از دیتابیس)
    /// </summary>
    public class Province
    {
        public int Id { get; private set; }
        public string Name { get; private set; } = string.Empty;

        private Province() { } // برای EF

        public Province(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}
