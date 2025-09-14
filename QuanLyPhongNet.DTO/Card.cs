namespace QuanLyPhongNet.DTO
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    public class Card
    {
        private int cardID;
        private string name;
        private string categoryName;
        private decimal priceUnit;
        private string unitLot;
        private int inventoryNumber;

        public int CardID
        {
            get { return cardID; }
            set { cardID = value; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string CategoryName
        {
            get { return categoryName; }
            set { categoryName = value; }
        }

        public decimal PriceUnit
        {
            get { return priceUnit; }
            set { priceUnit = value; }
        }

        public string UnitLot
        {
            get { return unitLot; }
            set { unitLot = value; }
        }

        public int InventoryNumber
        {
            get { return inventoryNumber; }
            set { inventoryNumber = value; }
        }

        public Card()
        {
            this.cardID = 0;
            this.name = string.Empty;
            this.categoryName = string.Empty;
            this.priceUnit = 0;
            this.unitLot = string.Empty;
            this.inventoryNumber = 0;
        }

        public Card(string name, string categoryName, decimal priceUnit, string unitLot, int inventoryNumber)
        {
            this.cardID = 0;
            this.name = name;
            this.categoryName = categoryName;
            this.priceUnit = priceUnit;
            this.unitLot = unitLot;
            this.inventoryNumber = inventoryNumber;
        }

        public Card(int cardID, string name, string categoryName, decimal priceUnit, string unitLot, int inventoryNumber)
        {
            this.cardID = cardID;
            this.name = name;
            this.categoryName = categoryName;
            this.priceUnit = priceUnit;
            this.unitLot = unitLot;
            this.inventoryNumber = inventoryNumber;
        }
    }
}
