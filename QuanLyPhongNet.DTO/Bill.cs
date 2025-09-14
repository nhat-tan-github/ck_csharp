namespace QuanLyPhongNet.DTO
{
    using System;

    public class Bill
    {
        private int billID;
        private string userName;
        private DateTime foundedDate;
        private decimal priceTotal;
        private int? clientID;
        private string status;
        private DateTime? startTime;
        private DateTime? endTime;
        private decimal playTimeHours;
        private decimal hourlyRate;
        private decimal serviceTotal;
        private string paymentMethod;
        private string notes;

        public int BillID
        {
            get { return billID; }
            set { billID = value; }
        }

        public string UserName
        {
            get { return userName; }
            set { userName = value; }
        }

        public DateTime FoundedDate
        {
            get { return foundedDate; }
            set { foundedDate = value; }
        }

        public decimal PriceTotal
        {
            get { return priceTotal; }
            set { priceTotal = value; }
        }

        public int? ClientID
        {
            get { return clientID; }
            set { clientID = value; }
        }

        public string Status
        {
            get { return status; }
            set { status = value; }
        }

        public DateTime? StartTime
        {
            get { return startTime; }
            set { startTime = value; }
        }

        public DateTime? EndTime
        {
            get { return endTime; }
            set { endTime = value; }
        }

        public decimal PlayTimeHours
        {
            get { return playTimeHours; }
            set { playTimeHours = value; }
        }

        public decimal HourlyRate
        {
            get { return hourlyRate; }
            set { hourlyRate = value; }
        }

        public decimal ServiceTotal
        {
            get { return serviceTotal; }
            set { serviceTotal = value; }
        }

        public string PaymentMethod
        {
            get { return paymentMethod; }
            set { paymentMethod = value; }
        }

        public string Notes
        {
            get { return notes; }
            set { notes = value; }
        }

        public Bill()
        {
            this.billID = 0;
            this.userName = string.Empty;
            this.foundedDate = DateTime.Now;
            this.priceTotal = 0;
            this.clientID = null;
            this.status = "Pending";
            this.startTime = null;
            this.endTime = null;
            this.playTimeHours = 0;
            this.hourlyRate = 0;
            this.serviceTotal = 0;
            this.paymentMethod = "Cash";
            this.notes = string.Empty;
        }

        public Bill(string userName, DateTime foundedDate, decimal priceTotal, int? clientID = null, string status = "Pending")
        {
            this.billID = 0;
            this.userName = userName;
            this.foundedDate = foundedDate;
            this.priceTotal = priceTotal;
            this.clientID = clientID;
            this.status = status;
            this.startTime = null;
            this.endTime = null;
            this.playTimeHours = 0;
            this.hourlyRate = 0;
            this.serviceTotal = 0;
            this.paymentMethod = "Cash";
            this.notes = string.Empty;
        }

        public Bill(int billID, string userName, DateTime foundedDate, decimal priceTotal, int? clientID = null, string status = "Pending")
        {
            this.billID = billID;
            this.userName = userName;
            this.foundedDate = foundedDate;
            this.priceTotal = priceTotal;
            this.clientID = clientID;
            this.status = status;
            this.startTime = null;
            this.endTime = null;
            this.playTimeHours = 0;
            this.hourlyRate = 0;
            this.serviceTotal = 0;
            this.paymentMethod = "Cash";
            this.notes = string.Empty;
        }
    }
}
