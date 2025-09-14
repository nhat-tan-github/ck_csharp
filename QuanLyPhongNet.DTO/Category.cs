namespace QuanLyPhongNet.DTO
{
    using System;

    public class Category
    {
        private int categoryID;
        private string categoryName;
        private string unitLot;

        public int CategoryID
        {
            get { return categoryID; }
            set { categoryID = value; }
        }

        public string CategoryName
        {
            get { return categoryName; }
            set { categoryName = value; }
        }

        public string UnitLot
        {
            get { return unitLot; }
            set { unitLot = value; }
        }

        public Category()
        {
            this.CategoryID = 0;
            this.CategoryName = string.Empty;
            this.UnitLot = string.Empty;
        }

        public Category(string categoryName, string unitLot)
        {
            this.CategoryID = 0;
            this.CategoryName = categoryName;
            this.UnitLot = unitLot;
        }

        public Category(int categoryID, string categoryName, string unitLot)
        {
            this.CategoryID = categoryID;
            this.CategoryName = categoryName;
            this.UnitLot = unitLot;
        }
    }
}
