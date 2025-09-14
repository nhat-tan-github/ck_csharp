namespace QuanLyPhongNet.DAO
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using QuanLyPhongNet.Common;
    using QuanLyPhongNet.DTO;
    using Microsoft.EntityFrameworkCore;

    public class ProcessUser
    {
        private readonly QuanLyPhongNetDbContext _dbContext;

        public ProcessUser(QuanLyPhongNetDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public List<QuanLyPhongNet.DTO.User> LoadAllUsers()
        {
            return _dbContext.Users.ToList();
        }

        public List<QuanLyPhongNet.DTO.Member> LoadAllMembers()
        {
            return _dbContext.Members.ToList();
        }

        public void UpdateUser(string name, string password, string type, string groupUser, string phone, string email)
        {
            var existingUser = _dbContext.Users.FirstOrDefault(x => x.UserName == name);
            if (existingUser == null)
            {
                var newUser = new User
                {
                    UserName = name,
                    Password = password ?? "123456", // Mật khẩu mặc định nếu không có
                    Type = type,
                    GroupUserName = groupUser,
                    PhoneNumber = phone,
                    Email = email
                };
                _dbContext.Users.Add(newUser);
            }
            else
            {
                existingUser.UserName = name;
                if (!string.IsNullOrEmpty(password))
                {
                    existingUser.Password = password;
                }
                existingUser.Type = type;
                existingUser.GroupUserName = groupUser;
                existingUser.PhoneNumber = phone;
                existingUser.Email = email;
            }
            _dbContext.SaveChanges();
        }

        public void DeleteUser(string userName)
        {
            var userToDelete = _dbContext.Users.FirstOrDefault(x => x.UserName == userName);
            if (userToDelete != null)
            {
                _dbContext.Users.Remove(userToDelete);
                _dbContext.SaveChanges();
            }
        }
    }
}
