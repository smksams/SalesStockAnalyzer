using SalesStockAnalyzer.Models;
using System.Globalization;
using System.Xml.Linq;

namespace SalesStockAnalyzer.Handlers
{
    public class XmlHandler
    {
        public XDocument ReadXml(string filePath)
        {
            return XDocument.Load(filePath);
        }

        public ProductsModel XmlDeserializer(XDocument xml)
        {
            var products = new ProductsModel();

            foreach (var element in xml.Root.Elements("Product"))
            {
                var product = new ProductModel 
                { 
                    Id = (int)element.Attribute("id"), 
                    Name = (string)element.Element("Name"),
                    Details = new DetailsModel
                    {
                        Description = (string)element.Element("Details")?
                                            .Element("Description"),

                        Price = (double)element.Element("Details")?
                                        .Element("Price")
                    },
                    SalesInformation = new SalesInformationModel
                    {
                        InStockQuantity = (int)element.Element("SalesInformation")?
                                               .Element("InStockQuantity"),

                        SoldQuantity = (int)element.Element("SalesInformation")?
                                            .Element("SoldQuantity")
                    },

                    ModificationDate = DateTime.ParseExact((string)element.Element("ModificationDate")!,"yyyyMMdd'T'HHmmss",CultureInfo.InvariantCulture)
                };

                products.Products.Add(product);
            }

            return products;
        }
    }
}
