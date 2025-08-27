
namespace ShoppingCart.Models
{
    public class CartSummary
    {
        public decimal SubTotal { get; }
        public decimal Tax {  get; }
        public decimal Total { get; }
        public IReadOnlyCollection<CartItem> Items { get; }
        public CartSummary(decimal subtotal, decimal tax, decimal total, IReadOnlyCollection<CartItem> items) {
            SubTotal = subtotal;
            Tax = tax;
            Total = total;
            Items = items;
        }
    }
}
