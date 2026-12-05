# Overview

The Inventory Management System is a web application developed using C#, .NET 10, and ASP.NET Core Razor Pages that allows users to manage and monitor inventory information through a web browser. The web application extends my existing console-based inventory management system by providing a responsive graphical interface connected to a shared SQLite relational database.

The web application provides four main pages: an inventory dashboard, an inventory listing, an interactive form for adding products, and a low-stock report. Users can view inventory information, register new products, monitor stock levels, and calculate the total inventory value. The information displayed on these pages is dynamically generated using data retrieved from the SQLite database.

Both the console and web applications share the same database and C# database management logic. This allows inventory changes made through either application to be available in the other application. The web application also automatically creates and initializes the database if it does not already exist.

## Running the Web Application

To run the web application locally, make sure the .NET 10 SDK is installed on your computer.

Clone the repository using the following command:

    git clone https://github.com/juanmartinezd7/InventoryManagementSystem.git

Navigate to the project directory:

    cd InventoryManagementSystem

Restore the required dependencies:

    dotnet restore InventoryWebApp/InventoryWebApp.csproj

Start the local web server:

    dotnet run --project InventoryWebApp/InventoryWebApp.csproj

Once the server starts, open the following address in a web browser:

[http://localhost:5158](http://localhost:5158)

If the terminal displays a different address, use the address provided by the server.

The first page displayed is the Inventory Dashboard, which provides a summary of the current inventory. If the application is running for the first time, it automatically creates an empty SQLite database named `inventory.db` in the main project directory. Users can then add products through the web application.

To stop the local web server, press `Ctrl+C` in the terminal.

## Purpose

I developed this software to strengthen my skills as a software engineer by learning how to design and implement dynamic web applications using ASP.NET Core Razor Pages. My goal was to understand how server-side programming, HTML, CSS, user input, and relational databases work together to create interactive web applications.

I also wanted to gain practical experience with HTTP requests, Razor syntax, page models, form submission, server-side validation, responsive web design, and database integration. By extending my existing console application, I learned how to reuse application logic and provide different user interfaces while maintaining a shared data source.

[Software Demo Video](https://youtu.be/3cCSOVPqzII)

# Web Pages

The Inventory Management System contains four main web pages developed using ASP.NET Core Razor Pages. Each page uses HTML and Razor syntax to present information and C# page models to process requests, retrieve database information, and handle user input.

## 1. Home - Inventory Dashboard

The Home page is the first page displayed when the user opens the web application. It provides a summary of the current inventory through four dashboard cards:

- **Active Products:** Displays the total number of active products in the inventory.
- **Low-Stock Products:** Displays the number of products that need replenishment.
- **Total Units:** Displays the total quantity of all active products.
- **Total Inventory Value:** Displays the combined monetary value of the available inventory.

These values are dynamically calculated using information retrieved from the SQLite database whenever the page is loaded or refreshed. The page also dynamically displays the current server date and time.

The dashboard provides three Quick Actions buttons that allow users to navigate directly to the Inventory, Add Product, and Low Stock pages.

## 2. Inventory

The Inventory page displays all active products stored in the SQLite database. The information is presented in a dynamically generated HTML table containing the following columns:

- Product ID
- SKU
- Product name
- Category
- Price
- Quantity
- Reorder level

The C# page model retrieves the product records from the database, and Razor syntax generates the corresponding table rows.

When a product is added through the web application or inventory information is modified through the console application, the updated information becomes visible when the Inventory page is loaded or refreshed.

## 3. Add Product

The Add Product page provides an interactive HTML form that allows users to register new products in the inventory.

The form collects the following information:

- SKU
- Product name
- Category
- Price
- Initial quantity
- Reorder level

When the user submits the form, the application processes the information through an HTTP POST request. The C# page model performs server-side validation to prevent missing required information, negative numerical values, and prices with more than two decimal places. Duplicate SKUs are rejected through a database uniqueness constraint, and the page model displays an appropriate validation message.

If the submitted information is invalid, the page dynamically displays validation messages and preserves the user's submitted information so that corrections can be made.

If the information is valid, the application inserts the new product into the SQLite database and redirects the user to the Inventory page, where the newly created product is displayed.

The page also provides a Cancel button that allows the user to return to the Inventory page without saving a product.

## 4. Low Stock

The Low Stock page helps users identify products that need inventory replenishment. The application retrieves active products whose available quantity is less than or equal to their reorder level.

The page dynamically displays the total number of low-stock products and uses conditional rendering to determine what information should be presented.

If low-stock products exist, the page displays a warning message and an HTML table containing the affected products, their available quantities, reorder levels, and low-stock status.

If no low-stock products exist, the page displays a success message indicating that all products have sufficient stock.

The page also provides a Back to Inventory button that allows users to return to the Inventory page.

## Navigation and Dynamic Content

All four pages share a responsive navigation bar that allows users to transition between the Home, Inventory, Add Product, and Low Stock pages.

I used a shared Razor layout to maintain consistent application branding, navigation, and presentation throughout the web application. Bootstrap provides responsive styling that allows the interface to adapt to different screen sizes.

The application uses server-side rendering to generate HTML based on database information and user input. Razor Pages handles HTTP GET requests to retrieve and display information and HTTP POST requests to process product creation.

Because the console and web applications share the same SQLite database, changes made through either interface are reflected in the web application when the corresponding pages are loaded or refreshed.

# Development Environment

I developed this software using **Visual Studio Code** as my code editor and the **.NET 10 SDK** to build, run, and test both the console and web applications. I used the terminal to execute commands, restore project dependencies, build the applications, and start the local web server.

I developed and tested the software on both macOS and Windows to gain practical experience with cross-platform application development. I also used Git and GitHub for version control, source code management, and transferring the project between development environments.

The primary programming language used is **C#**, an object-oriented programming language developed by Microsoft. I used **ASP.NET Core Razor Pages** as the web application framework to create dynamic and interactive web pages using C# and HTML.

I used the following technologies and libraries:

- **C#:** To implement application logic, page models, input validation, inventory calculations, and database operations.
- **.NET 10:** To build and execute both the console and web applications.
- **ASP.NET Core Razor Pages:** To develop dynamic web pages, process HTTP requests, handle form submissions, and connect the user interface with the application logic.
- **Razor Syntax:** To combine C# code with HTML and dynamically generate web page content.
- **HTML:** To define the structure of web pages, forms, tables, and navigation elements.
- **CSS:** To control the visual presentation and layout of the web application.
- **Bootstrap:** To create a responsive user interface using navigation bars, dashboard cards, buttons, tables, forms, and alert messages.
- **SQLite:** To provide persistent relational database storage shared by the console and web applications.
- **Microsoft.Data.Sqlite:** To establish database connections and execute SQL commands from C#.
- **System.Collections.Generic:** To work with collections of product objects retrieved from the database.
- **System.Linq:** To perform operations on product collections and calculate inventory metrics.
- **Kestrel:** To host and test the ASP.NET Core web application locally.
- **Git and GitHub:** To track source code changes, maintain the project repository, and manage development across multiple computers.

I used a web browser to test navigation, form submissions, input validation, responsive layouts, and dynamically generated content. I also tested database persistence, automatic database initialization, and interoperability between the console and web applications.

# Useful Websites

- [Microsoft Learn - C# Documentation](https://learn.microsoft.com/en-us/dotnet/csharp/)
- [Microsoft Learn - .NET Documentation](https://learn.microsoft.com/en-us/dotnet/)
- [Microsoft Learn - Introduction to Razor Pages in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/razor-pages/)
- [Microsoft Learn - Razor Syntax Reference](https://learn.microsoft.com/en-us/aspnet/core/mvc/views/razor)
- [Microsoft Learn - Model Binding in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/mvc/models/model-binding)
- [Microsoft Learn - Model Validation in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/mvc/models/validation)
- [Microsoft Learn - Kestrel Web Server in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/kestrel)
- [Microsoft Learn - Microsoft.Data.Sqlite](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/)
- [SQLite Documentation](https://www.sqlite.org/docs.html)
- [Bootstrap Documentation](https://getbootstrap.com/docs/5.3/getting-started/introduction/)
- [MDN Web Docs - HTML](https://developer.mozilla.org/en-US/docs/Web/HTML)
- [MDN Web Docs - CSS](https://developer.mozilla.org/en-US/docs/Web/CSS)
- [Git Documentation](https://git-scm.com/doc)

# Future Work

- **Expand web-based product management:** Implement additional web pages that allow users to update, delete, and search products directly through the browser without using the console application.
- **Implement web-based stock management:** Allow users to add and remove inventory quantities through the web interface and view the corresponding stock transaction history.
- **Improve reporting and analytics:** Add interactive reports, charts, product category analysis, inventory movement summaries, and historical stock trends to support inventory management decisions.
- **Add user authentication and authorization:** Implement user accounts, secure login functionality, and role-based permissions to control access to inventory information and operations.
- **Enhance the user interface:** Improve the inventory table by adding search filters, column sorting, pagination, and additional responsive design features.
- **Improve database management and error handling:** Implement database schema migrations, automated backups, application logging, and more comprehensive handling of unexpected database errors.
- **Implement automated testing:** Develop unit and integration tests to verify application logic, database operations, form validation, and web page functionality.
- **Deploy the web application:** Learn how to configure and deploy an ASP.NET Core web application to a cloud hosting environment, making it accessible beyond the local development computer.