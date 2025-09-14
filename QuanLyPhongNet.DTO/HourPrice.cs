namespace QuanLyPhongNet.DTO
{
    using System;

    public class HourPrice
    {
        private int hourPriceID;
        private string customerType;
        private decimal minTotalSpent;
        private int minPlayHours;
        private decimal pricePerHour;
        private string description;
        private bool isActive;
        private DateTime createdDate;
        private DateTime updatedDate;

        public int HourPriceID
        {
            get { return hourPriceID; }
            set { hourPriceID = value; }
        }

        public string CustomerType
        {
            get { return customerType; }
            set { customerType = value; }
        }

        public decimal MinTotalSpent
        {
            get { return minTotalSpent; }
            set { minTotalSpent = value; }
        }

        public int MinPlayHours
        {
            get { return minPlayHours; }
            set { minPlayHours = value; }
        }

        public decimal PricePerHour
        {
            get { return pricePerHour; }
            set { pricePerHour = value; }
        }

        public string Description
        {
            get { return description; }
            set { description = value; }
        }

        public bool IsActive
        {
            get { return isActive; }
            set { isActive = value; }
        }

        public DateTime CreatedDate
        {
            get { return createdDate; }
            set { createdDate = value; }
        }

        public DateTime UpdatedDate
        {
            get { return updatedDate; }
            set { updatedDate = value; }
        }

        public HourPrice()
        {
            this.hourPriceID = 0;
            this.customerType = string.Empty;
            this.minTotalSpent = 0;
            this.minPlayHours = 0;
            this.pricePerHour = 0;
            this.description = string.Empty;
            this.isActive = true;
            this.createdDate = DateTime.Now;
            this.updatedDate = DateTime.Now;
        }

        public HourPrice(int hourPriceID, string customerType, decimal minTotalSpent, int minPlayHours, 
                        decimal pricePerHour, string description, bool isActive)
        {
            this.hourPriceID = hourPriceID;
            this.customerType = customerType;
            this.minTotalSpent = minTotalSpent;
            this.minPlayHours = minPlayHours;
            this.pricePerHour = pricePerHour;
            this.description = description;
            this.isActive = isActive;
            this.createdDate = DateTime.Now;
            this.updatedDate = DateTime.Now;
        }
    }
}
