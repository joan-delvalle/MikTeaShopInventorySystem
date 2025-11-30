using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MikTeaShopInventorySystem.Models;
using SQLite;

namespace MikTeaShopInventorySystem.Data
{
    public class ProductDatabase
    {
        private readonly SQLiteAsyncConnection _database;

        public ProductDatabase(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<Product>().Wait();
        }

        public Task<List<Product>> GetProductsAsync() =>
            _database.Table<Product>().ToListAsync();

        public Task<int> SaveProductAsync(Product product) =>
            product.Id != 0 ? _database.UpdateAsync(product) : _database.InsertAsync(product);

        public Task<int> DeleteProductAsync(Product product) =>
            _database.DeleteAsync(product);
    }
}
