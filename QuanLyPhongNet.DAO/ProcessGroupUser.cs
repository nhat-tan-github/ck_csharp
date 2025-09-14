namespace QuanLyPhongNet.DAO
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using QuanLyPhongNet.Common;
    using QuanLyPhongNet.DTO;
    using Microsoft.EntityFrameworkCore;

    public class ProcessGroupUser
    {
        private readonly QuanLyPhongNetDbContext _dbContext;

        public ProcessGroupUser(QuanLyPhongNetDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public List<GroupUser> LoadAllGroupUsers()
        {
            return _dbContext.GroupUsers.ToList();
        }

        public void InsertGroupUser(string groupUserName, string groupUserStatus)
        {
            var groupUser = new GroupUser
            {
                GroupUserName = groupUserName,
                TypeName = groupUserStatus
            };
            _dbContext.GroupUsers.Add(groupUser);
            _dbContext.SaveChanges();
        }

        public void UpdateGroupUser(int groupUserID, string groupUserName, string groupUserStatus)
        {
            var groupUser = _dbContext.GroupUsers.FirstOrDefault(x => x.GroupUserID == groupUserID);
            if (groupUser != null)
            {
                groupUser.GroupUserName = groupUserName;
                groupUser.TypeName = groupUserStatus;
                _dbContext.SaveChanges();
            }
        }

        public void DeleteGroupUser(int groupUserID)
        {
            var groupUser = _dbContext.GroupUsers.FirstOrDefault(x => x.GroupUserID == groupUserID);
            if (groupUser != null)
            {
                _dbContext.GroupUsers.Remove(groupUser);
                _dbContext.SaveChanges();
            }
        }
    }
}
