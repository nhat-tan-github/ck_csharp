namespace QuanLyPhongNet.DTO
{
    using System;

    public class GroupUser
    {
        private int groupUserID;
        private string groupUserName;
        private string typeName;

        public int GroupUserID
        {
            get { return groupUserID; }
            set { groupUserID = value; }
        }

        public string GroupUserName
        {
            get { return groupUserName; }
            set { groupUserName = value; }
        }

        public string TypeName
        {
            get { return typeName; }
            set { typeName = value; }
        }

        public GroupUser()
        {
            this.groupUserID = 0;
            this.groupUserName = string.Empty;
            this.typeName = string.Empty;
        }

        public GroupUser(string groupUserName, string typeName)
        {
            this.groupUserID = 0;
            this.groupUserName = groupUserName;
            this.typeName = typeName;
        }

        public GroupUser(int groupUserID, string groupUserName, string typeName)
        {
            this.groupUserID = groupUserID;
            this.groupUserName = groupUserName;
            this.typeName = typeName;
        }
    }
}
