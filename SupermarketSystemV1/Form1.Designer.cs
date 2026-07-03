namespace SupermarketSystemV1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtName = new TextBox();
            txtBarcode = new TextBox();
            txtPrice = new TextBox();
            label2 = new Label();
            label3 = new Label();
            btnAdd = new Button();
            IstProducts = new ListBox();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            txtQuantity = new MaskedTextBox();
            txtSupplier = new MaskedTextBox();
            txtCategory = new MaskedTextBox();
            label5 = new Label();
            label6 = new Label();
            label4 = new Label();
            btnBarcodeSearch = new Button();
            btnCheckout = new Button();
            btnSalesReport = new Button();
            btnLowStockReport = new Button();
            btnCategoryReport = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 39);
            label1.Name = "label1";
            label1.Size = new Size(59, 25);
            label1.TabIndex = 0;
            label1.Text = "Name";
            // 
            // txtName
            // 
            txtName.Location = new Point(91, 39);
            txtName.Name = "txtName";
            txtName.Size = new Size(150, 31);
            txtName.TabIndex = 1;
            // 
            // txtBarcode
            // 
            txtBarcode.Location = new Point(341, 42);
            txtBarcode.Name = "txtBarcode";
            txtBarcode.Size = new Size(150, 31);
            txtBarcode.TabIndex = 2;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(571, 42);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(150, 31);
            txtPrice.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(508, 45);
            label2.Name = "label2";
            label2.Size = new Size(49, 25);
            label2.TabIndex = 4;
            label2.Text = "Price";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(259, 45);
            label3.Name = "label3";
            label3.Size = new Size(76, 25);
            label3.TabIndex = 5;
            label3.Text = "Barcode";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(182, 147);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(177, 34);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "Add Product";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // IstProducts
            // 
            IstProducts.FormattingEnabled = true;
            IstProducts.Location = new Point(26, 197);
            IstProducts.Name = "IstProducts";
            IstProducts.Size = new Size(441, 129);
            IstProducts.TabIndex = 7;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(600, 149);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(150, 31);
            txtSearch.TabIndex = 8;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(473, 146);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(112, 34);
            btnSearch.TabIndex = 9;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(600, 241);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 34);
            btnDelete.TabIndex = 10;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(473, 241);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(112, 34);
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(98, 91);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(150, 31);
            txtQuantity.TabIndex = 12;
            // 
            // txtSupplier
            // 
            txtSupplier.Location = new Point(591, 100);
            txtSupplier.Name = "txtSupplier";
            txtSupplier.Size = new Size(150, 31);
            txtSupplier.TabIndex = 13;
            // 
            // txtCategory
            // 
            txtCategory.Location = new Point(341, 94);
            txtCategory.Name = "txtCategory";
            txtCategory.Size = new Size(150, 31);
            txtCategory.TabIndex = 14;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(259, 94);
            label5.Name = "label5";
            label5.Size = new Size(84, 25);
            label5.TabIndex = 16;
            label5.Text = "Category";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(508, 100);
            label6.Name = "label6";
            label6.Size = new Size(77, 25);
            label6.TabIndex = 17;
            label6.Text = "Supplier";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 91);
            label4.Name = "label4";
            label4.Size = new Size(80, 25);
            label4.TabIndex = 18;
            label4.Text = "Quantity";
            // 
            // btnBarcodeSearch
            // 
            btnBarcodeSearch.Location = new Point(508, 186);
            btnBarcodeSearch.Name = "btnBarcodeSearch";
            btnBarcodeSearch.Size = new Size(185, 34);
            btnBarcodeSearch.TabIndex = 19;
            btnBarcodeSearch.Text = "Search Barcode";
            btnBarcodeSearch.UseVisualStyleBackColor = true;
            btnBarcodeSearch.Click += btnBarcodeSearch_Click;
            // 
            // btnCheckout
            // 
            btnCheckout.Location = new Point(544, 292);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.Size = new Size(112, 34);
            btnCheckout.TabIndex = 20;
            btnCheckout.Text = "Checkout";
            btnCheckout.UseVisualStyleBackColor = true;
            // 
            // btnSalesReport
            // 
            btnSalesReport.Location = new Point(356, 385);
            btnSalesReport.Name = "btnSalesReport";
            btnSalesReport.Size = new Size(135, 34);
            btnSalesReport.TabIndex = 21;
            btnSalesReport.Text = "Sales Report";
            btnSalesReport.UseVisualStyleBackColor = true;
            btnSalesReport.Click += btnSalesReport_Click;
            // 
            // btnLowStockReport
            // 
            btnLowStockReport.Location = new Point(557, 385);
            btnLowStockReport.Name = "btnLowStockReport";
            btnLowStockReport.Size = new Size(184, 34);
            btnLowStockReport.TabIndex = 22;
            btnLowStockReport.Text = "Low Stock Report";
            btnLowStockReport.UseVisualStyleBackColor = true;
            btnLowStockReport.Click += btnLowStockReport_Click;
            // 
            // btnCategoryReport
            // 
            btnCategoryReport.Location = new Point(84, 385);
            btnCategoryReport.Name = "btnCategoryReport";
            btnCategoryReport.Size = new Size(157, 34);
            btnCategoryReport.TabIndex = 23;
            btnCategoryReport.Text = "Category Report";
            btnCategoryReport.UseVisualStyleBackColor = true;
            btnCategoryReport.Click += btnCategoryReport_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCategoryReport);
            Controls.Add(btnLowStockReport);
            Controls.Add(btnSalesReport);
            Controls.Add(btnCheckout);
            Controls.Add(btnBarcodeSearch);
            Controls.Add(label4);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(txtCategory);
            Controls.Add(txtSupplier);
            Controls.Add(txtQuantity);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(IstProducts);
            Controls.Add(btnAdd);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtPrice);
            Controls.Add(txtBarcode);
            Controls.Add(txtName);
            Controls.Add(label1);
            Name = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtName;
        private TextBox txtBarcode;
        private TextBox txtPrice;
        private Label label2;
        private Label label3;
        private Button btnAdd;
        private ListBox IstProducts;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnDelete;
        private Button btnUpdate;
        private MaskedTextBox txtQuantity;
        private MaskedTextBox txtSupplier;
        private MaskedTextBox txtCategory;
        private Label label5;
        private Label label6;
        private Label label4;
        private Button btnBarcodeSearch;
        private Button btnCheckout;
        private Button btnSalesReport;
        private Button btnLowStockReport;
        private Button btnCategoryReport;
    }
}
