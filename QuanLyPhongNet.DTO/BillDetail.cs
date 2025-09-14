namespace QuanLyPhongNet.DTO
{
    using System;

    public class BillDetail
    {
        private int billDetailID;
        private int billID;
        private string productType;
        private int productID;
        private int quantity;
        private decimal unitPrice;
        private decimal totalPrice;

        public int BillDetailID
        {
            get { return billDetailID; }
            set { billDetailID = value; }
        }

        public int BillID
        {
            get { return billID; }
            set { billID = value; }
        }

        public string ProductType
        {
            get { return productType; }
            set { productType = value; }
        }

        public int ProductID
        {
            get { return productID; }
            set { productID = value; }
        }

        public int Quantity
        {
            get { return quantity; }
            set { quantity = value; }
        }

        public decimal UnitPrice
        {
            get { return unitPrice; }
            set { unitPrice = value; }
        }

        public decimal TotalPrice
        {
            get { return totalPrice; }
            set { totalPrice = value; }
        }

        public BillDetail()
        {
            this.billDetailID = 0;
            this.billID = 0;
            this.productType = string.Empty;
            this.productID = 0;
            this.quantity = 0;
            this.unitPrice = 0;
            this.totalPrice = 0;
        }

        public BillDetail(int billID, string productType, int productID, int quantity, decimal unitPrice, decimal totalPrice)
        {
            this.billDetailID = 0;
            this.billID = billID;
            this.productType = productType;
            this.productID = productID;
            this.quantity = quantity;
            this.unitPrice = unitPrice;
            this.totalPrice = totalPrice;
        }

        public BillDetail(int billDetailID, int billID, string productType, int productID, int quantity, decimal unitPrice, decimal totalPrice)
        {
            this.billDetailID = billDetailID;
            this.billID = billID;
            this.productType = productType;
            this.productID = productID;
            this.quantity = quantity;
            this.unitPrice = unitPrice;
            this.totalPrice = totalPrice;
        }
    }
}
