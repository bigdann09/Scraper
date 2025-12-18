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

            var firstPageToScrape = "https://www.scrapingcourse.com/ecommerce/page/1";

            var pagesDiscovered = new List<string> { firstPageToScrape }; // list to hold discovered pages
            var pagesToScrape = new Queue<string>(pagesDiscovered); // queue for pages to scrape

            pagesToScrape.Enqueue(firstPageToScrape); // enqueue the first page

            int i = 1; // current crawling iteration
            int limit = 12; // maximum number of pages to scrape

            var products = new List<Product>();
            while (pagesToScrape.Count > 0 && i < limit)
            {
                var currentPage = pagesToScrape.Dequeue(); // dequeue the next page to scrape

                Console.WriteLine($"Crawling page {i}: {currentPage}");
                var doc = web.Load(currentPage); // load the webpage

                var paginationElements = doc.DocumentNode.QuerySelectorAll("a.page-numbers");
                foreach (var pageElement in paginationElements)
                {
                    var paginationLink = pageElement.Attributes["href"]?.Value;
                    if (!pagesDiscovered.Contains(paginationLink))
                    {
                        if (!pagesToScrape.Contains(paginationLink))
                        {
                            pagesToScrape.Enqueue(paginationLink); // enqueue new page to scrape
                        }
                        pagesDiscovered.Add(paginationLink);
                    }
                }

                var productElements = doc.DocumentNode.QuerySelectorAll("li.product"); // select product elements
                products = GetScrapedProducts(productElements); // extract product data

                i++; // increment the crawling iteration
            }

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
