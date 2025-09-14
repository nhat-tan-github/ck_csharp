namespace QuanLyPhongNet.DTO
{
    using System;

    public class CustomerLevel
    {
        private int customerLevelID;
        private string levelName;
        private decimal minSpent;
        private decimal discountPercent;
        private string description;
        private bool isActive;
        private int? clientID; // Nullable để hỗ trợ cả 2 cách sử dụng

        public int CustomerLevelID
        {
            get { return customerLevelID; }
            set { customerLevelID = value; }
        }

        public string LevelName
        {
            get { return levelName; }
            set { levelName = value; }
        }

        public decimal MinSpent
        {
            get { return minSpent; }
            set { minSpent = value; }
        }

        public decimal DiscountPercent
        {
            get { return discountPercent; }
            set { discountPercent = value; }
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

        // Thuộc tính để tương thích với code cũ
        public int? ClientID
        {
            get { return clientID; }
            set { clientID = value; }
        }

        // Thuộc tính để tương thích với code cũ
        public string CustomerType
        {
            get { return levelName; }
            set { levelName = value; }
        }

        // Thuộc tính để tương thích với code cũ
        public decimal TotalSpent
        {
            get { return minSpent; }
            set { minSpent = value; }
        }

        public CustomerLevel()
        {
            this.customerLevelID = 0;
            this.levelName = "Khách mới";
            this.minSpent = 0;
            this.discountPercent = 0;
            this.description = "";
            this.isActive = true;
            this.clientID = null;
        }

        public CustomerLevel(string levelName, decimal minSpent, decimal discountPercent, string description, bool isActive = true)
        {
            this.customerLevelID = 0;
            this.levelName = levelName;
            this.minSpent = minSpent;
            this.discountPercent = discountPercent;
            this.description = description;
            this.isActive = isActive;
            this.clientID = null;
        }

        public CustomerLevel(int customerLevelID, string levelName, decimal minSpent, decimal discountPercent, 
                           string description, bool isActive, int? clientID = null)
        {
            this.customerLevelID = customerLevelID;
            this.levelName = levelName;
            this.minSpent = minSpent;
            this.discountPercent = discountPercent;
            this.description = description;
            this.isActive = isActive;
            this.clientID = clientID;
        }

        // Constructor để tương thích với code cũ
        public CustomerLevel(int clientID, string customerType, decimal totalSpent, decimal totalPlayHours, string currentLevel)
        {
            this.customerLevelID = 0;
            this.clientID = clientID;
            this.levelName = currentLevel;
            this.minSpent = totalSpent;
            this.discountPercent = 0; // Mặc định không giảm giá
            this.description = $"Tự động tạo cho client {clientID}";
            this.isActive = true;
        }
    }
}
