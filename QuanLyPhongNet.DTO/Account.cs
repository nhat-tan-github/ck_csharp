using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyPhongNet.DTO
{
    public class Account
    {
        public string UserID { get; set; }
        public string Pass { get; set; }

        public Account() { }
        public Account(string userID, string pass)
        {
            UserID = userID;
            Pass = pass;
        }
    }
}
