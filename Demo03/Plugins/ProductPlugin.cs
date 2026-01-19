using Microsoft.SemanticKernel;
using System.ComponentModel;

namespace Demo03.Plugins
{
    public class ProductPlugin
    {
        private readonly List<Product> _products =
        [
            new Product(1, "Laptop", true, 50),
            new Product(2, "Smartphone", true, 200),
            new Product(3, "Tablet", false, 0),
            new Product(4, "Monitor", true, 75),
            new Product(5, "Keyboard", true, 150)
        ];

        [KernelFunction("get_products")]
        [Description("Gets a list of all products.")]
        public async Task<List<Product>> GetProductsAsync()
        {
            // Simulate async operation
            await Task.Delay(1);
            return _products;
        }

        [KernelFunction("get_product_by_id")]
        [Description("Gets a product by its ID.")]
        public async Task<Product?> GetStateAsync(int id)
        {
            await Task.Delay(1);
            return _products.FirstOrDefault(p => p.Id == id);
        }

        [KernelFunction("change_product_state")]
        [Description("Changes the state of a product.")]
        public async Task<Product?> ChangeStateAsync(int id, Product model)
        {
            await Task.Delay(1);
            var product = _products.FirstOrDefault(p => p.Id == id);

            if (product == null)
                return null;

            product = new Product(model.Id, model.Title, model.IsActive, model.QuantityOnHand);

            return product;
        }
    }

    public record Product(int Id, string Title, bool IsActive, int  QuantityOnHand);
}
