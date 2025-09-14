namespace QuanLyPhongNet.DAO
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using QuanLyPhongNet.Common;
    using QuanLyPhongNet.DTO;
    using Microsoft.EntityFrameworkCore;

    public class ProcessMember
    {
        private readonly QuanLyPhongNetDbContext _dbContext;
        

        public ProcessMember(QuanLyPhongNetDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public List<QuanLyPhongNet.DTO.Member> LoadAllMembers()
        {
            return _dbContext.Members.ToList();
        }

        public void InsertMember(string account, string pass, string groupUser, TimeSpan time, decimal money, string status)
        {
            var member = new Member
            {
                AccountName = account,
                Password = pass,
                GroupUserName = groupUser,
                TimeInAccount = time,
                CurrentMoney = money,
                Status = status
            };
            _dbContext.Members.Add(member);
            _dbContext.SaveChanges();
        }

        public void UpdateMember(int memberID, string account, string pass, string groupUser, TimeSpan time, decimal money, string status)
        {
            var member = _dbContext.Members.FirstOrDefault(x => x.MemberID == memberID);
            if (member != null)
            {
                member.AccountName = account;
                member.Password = pass;
                member.GroupUserName = groupUser;
                member.TimeInAccount = time;
                member.CurrentMoney = money;
                member.Status = status;
                _dbContext.SaveChanges();
            }
        }

        public void DeleteMember(int memberID)
        {
            var member = _dbContext.Members.FirstOrDefault(x => x.MemberID == memberID);
            if (member != null)
            {
                _dbContext.Members.Remove(member);
                _dbContext.SaveChanges();
            }
        }
    }
}



