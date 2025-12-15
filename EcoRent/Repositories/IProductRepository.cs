using EcoRent.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcoRent.Repositories
{
    public interface IProductRepository : IRepository<Product>
    {
        Task<IEnumerable<Product>> GetAvailableProductsAsync();
        Task<IEnumerable<Product>> GetProductsByCategoryAsync(string category);
    }
}
