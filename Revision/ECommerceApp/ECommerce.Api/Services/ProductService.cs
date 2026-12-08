
namespace ECommerce.Api.Services;

public class ProductService
{
    public List<string> GetProducts()
    {
        return new List<string>
        {
            "Laptop",
            "Mobile",
            "Keyboard",
            "Mouse"
        };
    }
}
