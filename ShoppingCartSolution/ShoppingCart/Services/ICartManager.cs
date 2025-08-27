
using ShoppingCart.Models;

namespace ShoppingCart.Services
{
    public interface ICartManager
    {
        Task AddProductAsync(string productName, int quantity);
        CartSummary GetCartSummary();
    }
}
