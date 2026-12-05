var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

var app = builder.Build();

// Locate the shared SQLite database in the parent directory.
string databasePath = Path.GetFullPath(
    Path.Combine(
        app.Environment.ContentRootPath,
        "..",
        "inventory.db"
    )
);

// Configure SQLite to allow reading, writing,
// and creating the inventory database.
DatabaseManager.ConfigureDatabase(databasePath, readOnly: false);

// Initialize the database and create any missing tables.
DatabaseManager.InitializeDatabase();

// Display the database location in the terminal.
app.Logger.LogInformation(
    "Inventory database: {DatabasePath}",
    databasePath
);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();
