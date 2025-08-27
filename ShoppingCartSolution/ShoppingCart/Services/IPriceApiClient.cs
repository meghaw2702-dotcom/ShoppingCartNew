

namespace ShoppingCart.Services
{
    public interface IPriceApiClient
    {
        Task<decimal> GetPriceAsync(string productName);
    }
}
