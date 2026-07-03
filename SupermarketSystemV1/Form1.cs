using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using SupermarketSystemV1.Models;
using SupermarketSystemV1.Services;
using SupermarketSystemV1.Data;

namespace SupermarketSystemV1
{
    public partial class Form1 : Form
    {
        ProductService productService = new ProductService();
        SaleService saleService = new SaleService();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            RefreshList(productService.GetAllProducts());
        }

        // ================= ADD =================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtName.Text == "" || txtBarcode.Text == "" || txtPrice.Text == "" || txtQuantity.Text == "")
            {
                MessageBox.Show("Please fill all required fields.");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Price must be valid.");
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int qty))
            {
                MessageBox.Show("Quantity must be valid.");
                return;
            }

            Product product = new Product
            {
                Name = txtName.Text,
                Barcode = txtBarcode.Text,
                Price = price,
                Quantity = qty,
                Category = txtCategory.Text,
                Supplier = txtSupplier.Text
            };

            productService.AddProduct(product);

            CheckLowStock(product);
            ClearFields();

            RefreshList(productService.GetAllProducts());
        }

        // ================= SEARCH =================
        private void btnSearch_Click(object sender, EventArgs e)
        {
            IstProducts.Items.Clear();

            var products = productService.GetAllProducts();

            foreach (var product in products)
            {
                if (txtSearch.Text == "" ||
                    product.Name.ToLower().Contains(txtSearch.Text.ToLower()))
                {
                    IstProducts.Items.Add(FormatProduct(product));
                }
            }
        }

        // ================= DELETE =================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (IstProducts.SelectedIndex == -1)
            {
                MessageBox.Show("Select product to delete");
                return;
            }

            string selectedItem = IstProducts.SelectedItem.ToString();
            string productName = selectedItem.Split('|')[0].Trim();

            var products = productService.GetAllProducts();

            var found = products.FirstOrDefault(p => p.Name == productName);

            if (found != null)
            {
                productService.DeleteProduct(found.Id);
                RefreshList(productService.GetAllProducts());
            }
        }

        // ================= UPDATE =================
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (IstProducts.SelectedIndex == -1)
            {
                MessageBox.Show("Select product to update");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Price invalid");
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int qty))
            {
                MessageBox.Show("Quantity invalid");
                return;
            }

            string selectedItem = IstProducts.SelectedItem.ToString();
            string oldName = selectedItem.Split('|')[0].Trim();

            var products = productService.GetAllProducts();

            var product = products.FirstOrDefault(p => p.Name == oldName);

            if (product != null)
            {
                product.Name = txtName.Text;
                product.Barcode = txtBarcode.Text;
                product.Price = price;
                product.Quantity = qty;
                product.Category = txtCategory.Text;
                product.Supplier = txtSupplier.Text;

                productService.UpdateProduct(product);

                CheckLowStock(product);
            }

            RefreshList(productService.GetAllProducts());
        }

        // ================= CHECKOUT (NEW SALES FEATURE) =================
        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (IstProducts.SelectedIndex == -1)
            {
                MessageBox.Show("Select a product to sell");
                return;
            }

            string selectedItem = IstProducts.SelectedItem.ToString();
            string productName = selectedItem.Split('|')[0].Trim();

            var products = productService.GetAllProducts();
            var product = products.FirstOrDefault(p => p.Name == productName);

            if (product == null)
            {
                MessageBox.Show("Product not found");
                return;
            }

            if (product.Quantity <= 0)
            {
                MessageBox.Show("Out of stock");
                return;
            }

            // create sale item
            List<SaleItem> items = new List<SaleItem>
            {
                new SaleItem
                {
                    ProductId = product.Id,
                    Quantity = 1
                }
            };

            // process sale
            saleService.CreateSale(items);

            MessageBox.Show("Sale completed!");

            RefreshList(productService.GetAllProducts());
        }

        // ================= BARCODE SEARCH =================
        private void btnBarcodeSearch_Click(object sender, EventArgs e)
        {
            IstProducts.Items.Clear();

            var products = productService.GetAllProducts();

            bool found = false;

            foreach (var product in products)
            {
                if (product.Barcode == txtSearch.Text)
                {
                    IstProducts.Items.Add(FormatProduct(product));
                    found = true;
                }
            }

            if (!found)
            {
                MessageBox.Show("No product found with this barcode");
            }
        }

        // ================= HELPERS =================
        private void RefreshList(List<Product> products)
        {
            IstProducts.Items.Clear();

            foreach (var p in products)
            {
                IstProducts.Items.Add(FormatProduct(p));
            }
        }

        private string FormatProduct(Product p)
        {
            return p.Name +
                   " | £" + p.Price +
                   " | Qty: " + p.Quantity +
                   " | " + p.Category +
                   " | " + p.Supplier;
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtBarcode.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();
            txtCategory.Clear();
            txtSupplier.Clear();
            txtName.Focus();
        }

        private void CheckLowStock(Product product)
        {
            if (product.Quantity < 5)
            {
                MessageBox.Show("⚠ LOW STOCK: " + product.Name + " (Qty: " + product.Quantity + ")");
            }
        }

        private void btnSalesReport_Click(object sender, EventArgs e)
        {
            var db = new AppDbContext();

            var sales = db.Sales.ToList();

            IstProducts.Items.Clear();

            foreach (var sale in sales)
            {
                IstProducts.Items.Add(
                    "Sale ID: " + sale.Id +
                    " | Date: " + sale.Date +
                    " | Total: £" + sale.TotalAmount
                );
            }

            if (sales.Count == 0)
            {
                MessageBox.Show("No sales found");
            }
        }

        private void btnLowStockReport_Click(object sender, EventArgs e)
        {
            var products = productService.GetAllProducts();

            IstProducts.Items.Clear();

            var lowStock = products.Where(p => p.Quantity < 5).ToList();

            foreach (var p in lowStock)
            {
                IstProducts.Items.Add(
                    p.Name + " | Qty: " + p.Quantity +
                    " | Supplier: " + p.Supplier
                );
            }

            if (lowStock.Count == 0)
            {
                MessageBox.Show("No low stock items");
            }
        }

        private void btnCategoryReport_Click(object sender, EventArgs e)
        {
            var products = productService.GetAllProducts();

            IstProducts.Items.Clear();

            var grouped = products.GroupBy(p => p.Category);

            foreach (var group in grouped)
            {
                IstProducts.Items.Add("=== " + group.Key + " ===");

                foreach (var p in group)
                {
                    IstProducts.Items.Add(p.Name + " | Qty: " + p.Quantity);
                }
            }
        }
    }
    }


