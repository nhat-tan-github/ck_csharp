namespace QuanLyPhongNet.DAO
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using QuanLyPhongNet.Common;
    using QuanLyPhongNet.DTO;
    using Microsoft.EntityFrameworkCore;

    public class ProcessGroupClient
    {
        private readonly QuanLyPhongNetDbContext _dbContext;

        public ProcessGroupClient(QuanLyPhongNetDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public List<GroupClient> LoadAllGroupClients()
        {
            return _dbContext.GroupClients.ToList();
        }

        public void InsertGroupClient(string groupClientName, string groupClientStatus)
        {
            var groupClient = new GroupClient
            {
                GroupClientName = groupClientName,
                Description = groupClientStatus
            };
            _dbContext.GroupClients.Add(groupClient);
            _dbContext.SaveChanges();
        }

        public void UpdateGroupClient(int groupClientID, string groupClientName, string groupClientStatus)
        {
            var groupClient = _dbContext.GroupClients.FirstOrDefault(x => x.GroupClientID == groupClientID);
            if (groupClient != null)
            {
                groupClient.GroupClientName = groupClientName;
                groupClient.Description = groupClientStatus;
                _dbContext.SaveChanges();
            }
        }

        public void DeleteGroupClient(int groupClientID)
        {
            var groupClient = _dbContext.GroupClients.FirstOrDefault(x => x.GroupClientID == groupClientID);
            if (groupClient != null)
            {
                _dbContext.GroupClients.Remove(groupClient);
                _dbContext.SaveChanges();
            }
        }
    }
}
