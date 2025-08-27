

using ShoppingCart.Models;

namespace ShoppingCart.Services
{
    public class CartManager : ICartManager
    {
        private readonly IPriceApiClient _priceApiClient;
        private readonly List<CartItem> _items = new();
        private const decimal TaxRate = 0.125m;
        public CartManager(IPriceApiClient priceApiClient) {
            _priceApiClient = priceApiClient;
        }
        public async Task AddProductAsync(string productName, int quantity)
        {
            var price = await _priceApiClient.GetPriceAsync(productName);
            var product = new Product(productName, price);

            var existing = _items.FirstOrDefault(i => i.Product.Name == productName);
            if (existing != null)
            {
                existing.UpdateQuantity(quantity);
            }
            else
            {
                _items.Add(new CartItem(product, quantity));
            }
        }
        public CartSummary GetCartSummary()
        {
            var subtotal = _items.Sum(i => i.GetTotalPrice());
            var tax = Math.Round(subtotal * TaxRate, 2);
            var total = Math.Round(subtotal + tax, 2);
            return new CartSummary(
                subtotal,
                tax,
                total,
                _items.AsReadOnly()
            );
        }
    }
}
