using Moq;
using ShoppingCart.Services;

namespace Tests
{
    public class CartTests
    {
        private readonly Mock<IPriceApiClient> _priceApiMock;
        private readonly CartManager _cartManager;
        private const decimal TaxRate = 0.125m; 

        public CartTests()
        {
            _priceApiMock = new Mock<IPriceApiClient>();
            _cartManager = new CartManager(_priceApiMock.Object);
        }
        [Fact]
        public async Task AddProducts_ShouldCalculateTotalsCorrectly()
        {
            // Arrange
            var priceApiClientMock = new Mock<IPriceApiClient>();
            priceApiClientMock.Setup(p => p.GetPriceAsync("cornflakes"))
                              .ReturnsAsync(2.52m);
            priceApiClientMock.Setup(p => p.GetPriceAsync("weetabix"))
                              .ReturnsAsync(9.98m);

            var cartManager = new CartManager(priceApiClientMock.Object);

            // Act
            await cartManager.AddProductAsync("cornflakes", 1);
            await cartManager.AddProductAsync("cornflakes", 1); // should merge → 2 total
            await cartManager.AddProductAsync("weetabix", 1);
            var summary = cartManager.GetCartSummary();

            // Assert – items
            Assert.Equal(2, summary.Items.Count);
            Assert.Equal(2, summary.Items.First(i => i.Product.Name == "cornflakes").Quantity);
            Assert.Equal(1, summary.Items.First(i => i.Product.Name == "weetabix").Quantity);

            // Assert – totals
            Assert.Equal(15.02m, summary.SubTotal);
            Assert.Equal(1.88m, summary.Tax);
            Assert.Equal(16.90m, summary.Total);
        }

        [Fact]
        public async Task AddingSameProductTwice_ShouldUpdateTheQuantity()
        {
            // Arrange
            _priceApiMock.Setup(p => p.GetPriceAsync("cornflakes"))
                               .ReturnsAsync(2.52m);

            // Act
            await _cartManager.AddProductAsync("cornflakes", 1);
            await _cartManager.AddProductAsync("cornflakes", 2); // total 3
            var summary = _cartManager.GetCartSummary();

            // Expected values (calculated dynamically)
            decimal expectedSubtotal = 2.52m * 3;
            decimal expectedTax = Math.Round(expectedSubtotal * TaxRate, 2);
            decimal expectedTotal = Math.Round(expectedSubtotal + expectedTax, 2);

            // Assert
            Assert.Equal(expectedSubtotal, summary.SubTotal);
            Assert.Equal(expectedTax, summary.Tax);
            Assert.Equal(expectedTotal, summary.Total);
        }

        [Fact]
        public async Task AddUnknownProduct_ShouldThrowException()
        {
            // Arrange
            _priceApiMock.Setup(p => p.GetPriceAsync("unknown"))
                               .ThrowsAsync(new KeyNotFoundException());

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                _cartManager.AddProductAsync("unknown", 1));
        }

    }
}