using System.Collections.Generic;
using System.Linq;
using SupermarketSystemV1.Data;
using SupermarketSystemV1.Models;

namespace SupermarketSystemV1.Services
{
    public class ProductService
    {
        public void AddProduct(Product product)
        {
            using (var db = new AppDbContext())
            {
                db.Products.Add(product);
                db.SaveChanges();
            }
        }

        public List<Product> GetAllProducts()
        {
            using (var db = new AppDbContext())
            {
                return db.Products.ToList();
            }
        }

        public void UpdateProduct(Product updatedProduct)
        {
            using (var db = new AppDbContext())
            {
                var product = db.Products.FirstOrDefault(p => p.Id == updatedProduct.Id);

                if (product != null)
                {
                    product.Name = updatedProduct.Name;
                    product.Barcode = updatedProduct.Barcode;
                    product.Price = updatedProduct.Price;
                    product.Quantity = updatedProduct.Quantity;
                    product.Category = updatedProduct.Category;
                    product.Supplier = updatedProduct.Supplier;

                    db.SaveChanges();
                }
            }
        }

        public void DeleteProduct(int id)
        {
            using (var db = new AppDbContext())
            {
                var product = db.Products.FirstOrDefault(p => p.Id == id);

                if (product != null)
                {
                    db.Products.Remove(product);
                    db.SaveChanges();
                }
            }
        }

        public Product GetByBarcode(string barcode)
        {
            using (var db = new AppDbContext())
            {
                return db.Products.FirstOrDefault(p => p.Barcode == barcode);
            }
        }
    }
}