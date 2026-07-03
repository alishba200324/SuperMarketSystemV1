using System;
using System.Collections.Generic;
using System.Linq;
using SupermarketSystemV1.Data;
using SupermarketSystemV1.Models;

namespace SupermarketSystemV1.Services
{
    public class SaleService
    {
        public void CreateSale(List<SaleItem> items)
        {
            using (var db = new AppDbContext())
            {
                decimal total = 0;

                foreach (var item in items)
                {
                    var product = db.Products.FirstOrDefault(p => p.Id == item.ProductId);

                    if (product != null && product.Quantity >= item.Quantity)
                    {
                        product.Quantity -= item.Quantity;

                        item.Price = product.Price * item.Quantity;

                        total += item.Price;
                    }
                    else
                    {
                        throw new Exception("Not enough stock for product: " + product?.Name);
                    }
                }

                Sale sale = new Sale
                {
                    Date = DateTime.Now,
                    TotalAmount = total,
                    Items = items
                };

                db.Sales.Add(sale);
                db.SaveChanges();
            }
        }
    }
}
