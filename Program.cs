using System.Globalization;
using System.Text.Json;
using HtmlAgilityPack;
using CsvHelper;

namespace Scraper {
    class Program
    {
        static void Main()
        {
            var web = new HtmlWeb(); // initialize the HtmlWeb object
            var doc = web.Load("https://www.scrapingcourse.com/ecommerce"); // load the webpage

            var productElements = doc.DocumentNode.QuerySelectorAll("li.product"); // select product elements
            var products = GetScrapedProducts(productElements); // extract product data

            WriteProductsToCsv(products, "products.csv"); // write products to CSV
        }

        public static List<Product> GetScrapedProducts(IList<HtmlNode> elements)
        {
            var products = new List<Product>();
            foreach (var element in elements)
            {
                var url = HtmlEntity.DeEntitize(element.QuerySelector("a")?.Attributes["href"].Value);
                var image = HtmlEntity.DeEntitize(element.QuerySelector("img")?.Attributes["src"].Value);
                var price = HtmlEntity.DeEntitize(element.QuerySelector(".price")?.InnerText.Trim());
                var name = HtmlEntity.DeEntitize(element.QuerySelector("h2")?.InnerText.Trim());

                var product = new Product
                {
                    Name = name,
                    Price = price,
                    Image = image,
                    Url = url
                };
                products.Add(product);
            }
            return products;
        }

        public static void WriteProductsToCsv(List<Product> products, string filePath)
        {
            using (var writer = new StreamWriter(filePath))
            using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
            {
                csv.WriteRecords(products);
            }
        }
    }

    class Product
    {
        public string Name { get; set; }
        public string Price { get; set; }
        public string Image { get; set; }
        public string Url { get; set; }
    }
}
