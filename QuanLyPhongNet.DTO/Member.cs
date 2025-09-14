namespace QuanLyPhongNet.DTO
{
    using System;

    public class Member
    {
        private int memberID;
        private string accountName;
        private string password;
        private string groupUserName;
        private TimeSpan timeInAccount;
        private decimal currentMoney;
        private string status;

        public int MemberID
        {
            get { return memberID; }
            set { memberID = value; }
        }

        public string AccountName
        {
            get { return accountName; }
            set { accountName = value; }
        }

        public string Password
        {
            get { return password; }
            set { password = value; }
        }

        public string GroupUserName
        {
            get { return groupUserName; }
            set { groupUserName = value; }
        }

        public TimeSpan TimeInAccount
        {
            get { return timeInAccount; }
            set { timeInAccount = value; }
        }

        public decimal CurrentMoney
        {
            get { return currentMoney; }
            set { currentMoney = value; }
        }

        public string Status
        {
            get { return status; }
            set { status = value; }
        }

        public Member()
        {
            this.memberID = 0;
            this.accountName = string.Empty;
            this.password = string.Empty;
            this.groupUserName = string.Empty;
            this.timeInAccount = TimeSpan.Zero;
            this.currentMoney = 0;
            this.status = "Active";
        }

        public Member(string accountName, string password, string groupUserName, TimeSpan timeInAccount, decimal currentMoney, string status = "Active")
        {
            this.memberID = 0;
            this.accountName = accountName;
            this.password = password;
            this.groupUserName = groupUserName;
            this.timeInAccount = timeInAccount;
            this.currentMoney = currentMoney;
            this.status = status;
        }

        public Member(int memberID, string accountName, string password, string groupUserName, TimeSpan timeInAccount, decimal currentMoney, string status)
        {
            this.memberID = memberID;
            this.accountName = accountName;
            this.password = password;
            this.groupUserName = groupUserName;
            this.timeInAccount = timeInAccount;
            this.currentMoney = currentMoney;
            this.status = status;
        }
    }
}
