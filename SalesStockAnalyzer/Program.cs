using SalesStockAnalyzer.Handlers;
using System.Globalization;
using System.Xml.Linq;
using Microsoft.Extensions.Configuration;

namespace SalesStockAnalyzer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("AppSettings.json")
            .Build();

            var configurationHandler = new ConfigurationHandler();
            configurationHandler.GetXmlFilePath(configuration);


            var xmlHandler = new XmlHandler();
            var doc = xmlHandler.ReadXml(configurationHandler.XmlFilePath);
            var xml = xmlHandler.XmlDeserializer(doc);
            foreach(var product in xml.Products){
                Console.WriteLine($"ID: {product.Id}");
                Console.WriteLine($"Name: {product.Name}");
                Console.WriteLine($"Description: {product.Details.Description}");
                Console.WriteLine($"Price: {product.Details.Price}");
                Console.WriteLine($"In Stock: {product.SalesInformation.InStockQuantity}");
                Console.WriteLine($"Sold: {product.SalesInformation.SoldQuantity}");
                Console.WriteLine($"Modification Date: {product.ModificationDate}");
                Console.WriteLine("-------------------------------");
            }
        }
    }
}
