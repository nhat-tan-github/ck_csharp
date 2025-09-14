namespace QuanLyPhongNet.DTO
{
    using System;
    using System.Collections.Generic;
    using System.Linq; // Added for .Sum()

    public class GameSession
    {
        private int sessionID;
        private int clientID;
        private string clientName;
        private string userName;
        private DateTime startTime;
        private DateTime? endTime;
        private string status;
        private decimal totalAmount;
        private decimal hourlyRate;
        private List<ServiceOrder> serviceOrders;
        private string notes;

        public int SessionID
        {
            get { return sessionID; }
            set { sessionID = value; }
        }

        public int ClientID
        {
            get { return clientID; }
            set { clientID = value; }
        }

        public string ClientName
        {
            get { return clientName; }
            set { clientName = value; }
        }

        public string UserName
        {
            get { return userName; }
            set { userName = value; }
        }

        public DateTime StartTime
        {
            get { return startTime; }
            set { startTime = value; }
        }

        public DateTime? EndTime
        {
            get { return endTime; }
            set { endTime = value; }
        }

        public string Status
        {
            get { return status; }
            set { status = value; }
        }

        public decimal TotalAmount
        {
            get { return totalAmount; }
            set { totalAmount = value; }
        }

        public decimal HourlyRate
        {
            get { return hourlyRate; }
            set { hourlyRate = value; }
        }

        public List<ServiceOrder> ServiceOrders
        {
            get { return serviceOrders; }
            set { serviceOrders = value; }
        }

        public string Notes
        {
            get { return notes; }
            set { notes = value; }
        }

        public GameSession()
        {
            this.sessionID = 0;
            this.clientID = 0;
            this.clientName = string.Empty;
            this.userName = string.Empty;
            this.startTime = DateTime.Now;
            this.endTime = null;
            this.status = "ACTIVE";
            this.totalAmount = 0;
            this.hourlyRate = 0;
            this.serviceOrders = new List<ServiceOrder>();
            this.notes = string.Empty;
        }

        public GameSession(int clientID, string clientName, string userName, decimal hourlyRate)
        {
            this.sessionID = 0;
            this.clientID = clientID;
            this.clientName = clientName;
            this.userName = userName;
            this.startTime = DateTime.Now;
            this.endTime = null;
            this.status = "ACTIVE";
            this.totalAmount = 0;
            this.hourlyRate = hourlyRate;
            this.serviceOrders = new List<ServiceOrder>();
            this.notes = string.Empty;
        }

        public decimal CalculatePlayTime()
        {
            if (endTime.HasValue)
            {
                return (decimal)(endTime.Value - startTime).TotalHours;
            }
            return (decimal)(DateTime.Now - startTime).TotalHours;
        }

        public decimal CalculateGameFee()
        {
            return CalculatePlayTime() * hourlyRate;
        }

        public decimal CalculateServiceFee()
        {
            return serviceOrders.Sum(so => so.TotalPrice);
        }

        public decimal CalculateTotalFee()
        {
            return CalculateGameFee() + CalculateServiceFee();
        }

        public void EndSession()
        {
            this.endTime = DateTime.Now;
            this.status = "COMPLETED";
            this.totalAmount = CalculateTotalFee();
        }

        public void AddServiceOrder(ServiceOrder order)
        {
            serviceOrders.Add(order);
        }
    }

    public class ServiceOrder
    {
        public int OrderID { get; set; }
        public string ProductType { get; set; } // "FOOD", "DRINK", "CARD"
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime OrderTime { get; set; }
        public string UserName { get; set; }
        public int? ClientID { get; set; }
        public string Status { get; set; }

        public ServiceOrder()
        {
            OrderTime = DateTime.Now;
            Status = "PENDING";
        }

        public ServiceOrder(string productType, int productID, string productName, int quantity, decimal unitPrice)
        {
            ProductType = productType;
            ProductID = productID;
            ProductName = productName;
            Quantity = quantity;
            UnitPrice = unitPrice;
            TotalPrice = quantity * unitPrice;
            OrderTime = DateTime.Now;
            Status = "PENDING";
        }

        public ServiceOrder(string productType, int productID, string productName, int quantity, decimal unitPrice, string userName, int? clientID)
        {
            ProductType = productType;
            ProductID = productID;
            ProductName = productName;
            Quantity = quantity;
            UnitPrice = unitPrice;
            TotalPrice = quantity * unitPrice;
            OrderTime = DateTime.Now;
            UserName = userName;
            ClientID = clientID;
            Status = "PENDING";
        }
    }
}
