
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InventoryWebApp.Pages;
// Represents the page model for displaying low-stock products.
public class LowStockModel : PageModel
{
    // Stores products that have reached their reorder level.
    public List<Product> Products { get; private set; } = new();

    public void OnGet()
    {
        // Retrieve low-stock products from SQLite.
        Products = DatabaseManager.GetLowStockProducts();
    }
}
