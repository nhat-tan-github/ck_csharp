namespace QuanLyPhongNet.DTO
{
    using System;

    public class User
    {
        private int userID;
        private string userName;
        private string password;
        private string type;
        private string groupUserName;
        private string phoneNumber;
        private string email;

        public int UserID
        {
            get { return userID; }
            set { userID = value; }
        }

        public string UserName
        {
            get { return userName; }
            set { userName = value; }
        }

        public string Password
        {
            get { return password; }
            set { password = value; }
        }

        public string Type
        {
            get { return type; }
            set { type = value; }
        }

        public string GroupUserName
        {
            get { return groupUserName; }
            set { groupUserName = value; }
        }

        public string PhoneNumber
        {
            get { return phoneNumber; }
            set { phoneNumber = value; }
        }

        public string Email
        {
            get { return email; }
            set { email = value; }
        }

        public User()
        {
            this.userID = 0;
            this.userName = string.Empty;
            this.password = string.Empty;
            this.type = string.Empty;
            this.groupUserName = string.Empty;
            this.phoneNumber = string.Empty;
            this.email = string.Empty;
        }

        public User(string userName, string password, string type, string groupUserName, string phoneNumber = "", string email = "")
        {
            this.userID = 0;
            this.userName = userName;
            this.password = password;
            this.type = type;
            this.groupUserName = groupUserName;
            this.phoneNumber = phoneNumber;
            this.email = email;
        }

        public User(int userID, string userName, string password, string type, string groupUserName, string phoneNumber, string email)
        {
            this.userID = userID;
            this.userName = userName;
            this.password = password;
            this.type = type;
            this.groupUserName = groupUserName;
            this.phoneNumber = phoneNumber;
            this.email = email;
        }
    }
}
