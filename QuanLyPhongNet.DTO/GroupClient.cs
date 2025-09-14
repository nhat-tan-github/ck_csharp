namespace QuanLyPhongNet.DTO
{
    using System;

    public class GroupClient
    {
        private int groupClientID;
        private string groupClientName;
        private string description;

        public int GroupClientID
        {
            get { return groupClientID; }
            set { groupClientID = value; }
        }

        public string GroupClientName
        {
            get { return groupClientName; }
            set { groupClientName = value; }
        }

        public string Description
        {
            get { return description; }
            set { description = value; }
        }

        public GroupClient()
        {
            this.groupClientID = 0;
            this.groupClientName = string.Empty;
            this.description = string.Empty;
        }

        public GroupClient(string groupClientName, string description)
        {
            this.groupClientID = 0;
            this.groupClientName = groupClientName;
            this.description = description;
        }

        public GroupClient(int groupClientID, string groupClientName, string description)
        {
            this.groupClientID = groupClientID;
            this.groupClientName = groupClientName;
            this.description = description;
        }
    }
}
