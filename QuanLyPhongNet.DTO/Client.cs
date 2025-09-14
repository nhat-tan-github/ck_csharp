namespace QuanLyPhongNet.DTO
{
    using System;

    public class Client
    {
        private int clientID;
        private string clientName;
        private string groupClientName;
        private string status;
        private string note;
        private DateTime? lastStartTime;
        private DateTime? lastEndTime;
        private decimal totalPlayTime;
        private decimal currentSessionTime;
        private string currentUserName;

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

        public string GroupClientName
        {
            get { return groupClientName; }
            set { groupClientName = value; }
        }

        public string Status
        {
            get { return status; }
            set { status = value; }
        }

        public string Note
        {
            get { return note; }
            set { note = value; }
        }

        public DateTime? LastStartTime
        {
            get { return lastStartTime; }
            set { lastStartTime = value; }
        }

        public DateTime? LastEndTime
        {
            get { return lastEndTime; }
            set { lastEndTime = value; }
        }

        public decimal TotalPlayTime
        {
            get { return totalPlayTime; }
            set { totalPlayTime = value; }
        }

        public decimal CurrentSessionTime
        {
            get { return currentSessionTime; }
            set { currentSessionTime = value; }
        }

        public string CurrentUserName
        {
            get { return currentUserName; }
            set { currentUserName = value; }
        }

        public Client()
        {
            this.clientID = 0;
            this.clientName = string.Empty;
            this.groupClientName = string.Empty;
            this.status = "OFFLINE"; // Mặc định là tắt
            this.note = string.Empty;
            this.lastStartTime = null;
            this.lastEndTime = null;
            this.totalPlayTime = 0;
            this.currentSessionTime = 0;
            this.currentUserName = string.Empty;
        }

        public Client(string clientName, string groupClientName, string status = "OFFLINE", string note = "")
        {
            this.clientID = 0;
            this.clientName = clientName;
            this.groupClientName = groupClientName;
            this.status = status;
            this.note = note;
            this.lastStartTime = null;
            this.lastEndTime = null;
            this.totalPlayTime = 0;
            this.currentSessionTime = 0;
            this.currentUserName = string.Empty;
        }

        public Client(int clientID, string clientName, string groupClientName, string status, string note)
        {
            this.clientID = clientID;
            this.clientName = clientName;
            this.groupClientName = groupClientName;
            this.status = status;
            this.note = note;
            this.lastStartTime = null;
            this.lastEndTime = null;
            this.totalPlayTime = 0;
            this.currentSessionTime = 0;
            this.currentUserName = string.Empty;
        }
    }
}
