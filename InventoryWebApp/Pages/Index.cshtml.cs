
// Licensed to the .NET Foundation under one or more agreements.
// Licensed under the MIT license.

using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Linq;

namespace InventoryWebApp.Pages;

// Represents the page model for the inventory dashboard.
public class IndexModel : PageModel
{
    // Dashboard welcome message and server timestamp.
    public string WelcomeMessage { get; private set; } = string.Empty;
    public DateTime CurrentDateTime { get; private set; } = DateTime.Now;

    // Stores the number of active products in the database.
    public int ProductCount { get; private set; }

    // Stores the number of products requiring replenishment.
    public int LowStockCount { get; private set; }

    // Stores the total number of units in inventory.
    public long TotalUnits { get; private set; }

    // Stores the total monetary value of the inventory.
    public decimal TotalInventoryValue { get; private set; }

    // Called when the Index page is accessed via a GET request.
    public void OnGet()
    {
        WelcomeMessage = "Welcome to your web-based inventory management system.";
        CurrentDateTime = DateTime.Now;

        // Retrieve active products from SQLite.
        List<Product> products = DatabaseManager.LoadProducts();

        // Count the number of active products.
        ProductCount = products.Count;

        // Count products that require inventory replenishment.
        LowStockCount = DatabaseManager.GetLowStockProducts().Count;

        // Calculate the total number of units in inventory.
        TotalUnits = products.Sum(product => (long)product.Quantity);

        // Retrieve the total monetary value of the inventory.
        TotalInventoryValue = DatabaseManager.GetTotalInventoryValue();
    }
}


