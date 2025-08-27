
namespace ShoppingCart.Models
{
    public class CartItem
    {
        public Product Product { get; }

        public int Quantity { get; set; }

        public CartItem(Product product, int quantity) { 
            Product = product;
            Quantity = quantity;
        }
        public void UpdateQuantity(int additionalQuantity) {
            Quantity += additionalQuantity;
        }
        public decimal GetTotalPrice() => Product.Price * Quantity;
    }
}
