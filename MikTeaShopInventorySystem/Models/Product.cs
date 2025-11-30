using SQLite;

namespace MikTeaShopInventorySystem.Models
{
    public class Product
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Name { get; set; }
        public string Category { get; set; }
        public string CategoryImage { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        // MUST exist for SQLite
        public Product() { }
    }
}
