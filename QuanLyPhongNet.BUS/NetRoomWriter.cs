namespace QuanLyPhongNet.BUS
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using QuanLyPhongNet.DTO;
    using QuanLyPhongNet.DAO;
    using QuanLyPhongNet.Common;

    public class NetRoomWriter
    {
        private readonly QuanLyPhongNetDbContext _dbContext;
        private ProcessFood foodObjectWriter;
        private ProcessDrink drinkObjectWriter;
        private ProcessCard cardObjectWriter;
        private ProcessCategory categoryObjectWriter;
        private ProcessClient clientObjectWriter;
        private ProcessMember memberObjectWriter;
        private ProcessGroupClient groupClientObjectWriter;
        private ProcessGroupUser groupUserObjectWriter;
        private ProcessUser userObjectWriter;
        private ProcessBill billObjectWriter;

        public NetRoomWriter(QuanLyPhongNetDbContext dbContext)
        {
            _dbContext = dbContext;
            foodObjectWriter = new ProcessFood(_dbContext);
            drinkObjectWriter = new ProcessDrink(_dbContext);
            cardObjectWriter = new ProcessCard(_dbContext);
            categoryObjectWriter = new ProcessCategory(_dbContext);
            clientObjectWriter = new ProcessClient(_dbContext);
            memberObjectWriter = new ProcessMember(_dbContext);
            groupClientObjectWriter = new ProcessGroupClient(_dbContext);
            groupUserObjectWriter = new ProcessGroupUser(_dbContext);
            userObjectWriter = new ProcessUser(_dbContext);
            billObjectWriter = new ProcessBill(_dbContext);
        }

        public void InsertMember(string account, string pass, string groupUser, TimeSpan time, decimal money, string status)
        {
            memberObjectWriter.InsertMember(account, pass, groupUser, time, money, status);
        }

        public void InsertFood(string name, string categoryName, decimal priceUnit, string unitLot, int inventoryNumber)
        {
            foodObjectWriter.InsertFood(name, categoryName, priceUnit, unitLot, inventoryNumber);
        }

        public void InsertDrink(string name, string categoryName, decimal priceUnit, string unitLot, int inventoryNumber)
        {
            drinkObjectWriter.InsertDrink(name, categoryName, priceUnit, unitLot, inventoryNumber);
        }

        public void InsertCard(string name, string categoryName, decimal priceUnit, string unitLot, int inventoryNumber)
        {
            cardObjectWriter.InsertCard(name, categoryName, priceUnit, unitLot, inventoryNumber);
        }

        public void InsertCategory(string name, string unitLot)
        {
            categoryObjectWriter.InsertCategory(name, unitLot);
        }

        public void UpdateMember(int memberID, string account, string pass, string groupUser, TimeSpan time, decimal money, string status)
        {
            memberObjectWriter.UpdateMember(memberID, account, pass, groupUser, time, money, status);
        }

        public void UpdateFood(int foodID, string name, string categoryName, decimal priceUnit, string unitLot, int inventoryNumber)
        {
            foodObjectWriter.UpdateFood(foodID, name, categoryName, priceUnit, unitLot, inventoryNumber);
        }

        public void UpdateDrink(int drinkID, string name, string categoryName, decimal priceUnit, string unitLot, int inventoryNumber)
        {
            drinkObjectWriter.UpdateDrink(drinkID, name, categoryName, priceUnit, unitLot, inventoryNumber);
        }

        public void UpdateCard(int cardID, string name, string categoryName, decimal priceUnit, string unitLot, int inventoryNumber)
        {
            cardObjectWriter.UpdateCard(cardID, name, categoryName, priceUnit, unitLot, inventoryNumber);
        }

        public void UpdateCategory(int categoryID, string categoryName, string unitLot)
        {
            categoryObjectWriter.UpdateCategory(categoryID, categoryName, unitLot);
        }

        public void UpdateClient(int clientID, string name, string groupClientName, string status, string note = "")
        {
            clientObjectWriter.UpdateClient(clientID, name, groupClientName, status, note);
        }

        public void UpdateGroupClient(int groupClientID, string groupClientName, string description)
        {
            groupClientObjectWriter.UpdateGroupClient(groupClientID, groupClientName, description);
        }

        public void UpdateGroupUser(int groupUserID, string groupUserName, string typeName)
        {
            groupUserObjectWriter.UpdateGroupUser(groupUserID, groupUserName, typeName);
        }

        public void UpdateUser(string name, string password, string type, string groupUser, string phone, string email)
        {
            userObjectWriter.UpdateUser(name, password, type, groupUser, phone, email);
        }

        public void DeleteMember(int memberID)
        {
            memberObjectWriter.DeleteMember(memberID);
        }

        public void DeleteFood(int foodID)
        {
            foodObjectWriter.DeleteFood(foodID);
        }

        public void DeleteDrink(int drinkID)
        {
            drinkObjectWriter.DeleteDrink(drinkID);
        }

        public void DeleteCard(int cardID)
        {
            cardObjectWriter.DeleteCard(cardID);
        }

        public void DeleteCategory(int categoryID)
        {
            categoryObjectWriter.DeleteCategory(categoryID);
        }

        public void DeleteClient(int clientID)
        {
            clientObjectWriter.DeleteClient(clientID);
        }

        public void DeleteGroupClient(int groupClientID)
        {
            groupClientObjectWriter.DeleteGroupClient(groupClientID);
        }

        public void DeleteGroupUser(int groupUserID)
        {
            groupUserObjectWriter.DeleteGroupUser(groupUserID);
        }

        public void DeleteUser(string userName)
        {
            userObjectWriter.DeleteUser(userName);
        }       
    }
}
