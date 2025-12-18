# Web Scraper Project

This is a simple web scraper built in C# using the HtmlAgilityPack library. The scraper extracts product information from a webpage and saves it to a CSV file.

## Features
- Scrapes product data from a webpage
- Extracts product name, price, image URL, and product URL
- Saves the scraped data to a CSV file

## Requirements
- .NET SDK (version 8.0 or later)
- HtmlAgilityPack library
- CsvHelper library

## How to Run
1. Clone the repository or download the project files.
2. Navigate to the `Scraper` directory.
3. Run the following command to restore dependencies:
   ```bash
   dotnet restore
   ```
4. Build the project:
   ```bash
   dotnet build
   ```
5. Run the scraper:
   ```bash
   dotnet run
   ```

## Output
The scraper will generate a `products.csv` file in the `Scraper` directory containing the extracted product data in CSV format.

## Code Overview
- `Program.cs`: Contains the main logic for scraping the webpage and extracting product data.
- `Product` class: Defines the structure for storing product information.
- `GetScrapedProducts` method: Processes the HTML elements and extracts product details.
- `WriteProductsToCsv` method: Writes the extracted product data to a CSV file.

## Example Output
The `products.csv` file will contain the following columns:
- `Name`: The name of the product
- `Price`: The price of the product
- `Image`: The URL of the product image
- `Url`: The URL of the product page

## License
This project is for educational purposes and does not include a specific license.
