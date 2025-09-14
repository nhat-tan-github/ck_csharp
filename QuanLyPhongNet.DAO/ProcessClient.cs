namespace QuanLyPhongNet.DAO
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using QuanLyPhongNet.Common;
    using QuanLyPhongNet.DTO;
    using Microsoft.EntityFrameworkCore;

    public class ProcessClient
    {
        private readonly QuanLyPhongNetDbContext _dbContext;

        public ProcessClient(QuanLyPhongNetDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public List<Client> LoadAllClients()
        {
            return _dbContext.Clients.ToList();
        }

        public void InsertClient(string clientName, string clientGroup, string clientStatus, string note = "")
        {
            var client = new Client
            {
                ClientName = clientName,
                GroupClientName = clientGroup,
                Status = clientStatus,
                Note = note
            };
            _dbContext.Clients.Add(client);
            _dbContext.SaveChanges();
        }

        public void UpdateClient(int clientID, string clientName, string clientGroup, string clientStatus, string note)
        {
            var client = _dbContext.Clients.FirstOrDefault(x => x.ClientID == clientID);
            if (client != null) 
            {
                client.ClientName = clientName;
                client.GroupClientName = clientGroup;
                client.Status = clientStatus;
                client.Note = note;
                _dbContext.SaveChanges();
            }
        }

        public void DeleteClient(int clientID)
        {
            var client = _dbContext.Clients.FirstOrDefault(x => x.ClientID == clientID);
            if (client != null)
            {
                _dbContext.Clients.Remove(client);
                _dbContext.SaveChanges();
            }
        }
    }
}
