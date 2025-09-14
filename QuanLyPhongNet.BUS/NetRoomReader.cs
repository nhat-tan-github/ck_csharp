namespace QuanLyPhongNet.BUS
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using QuanLyPhongNet.DAO;
    using QuanLyPhongNet.Common;

    public class NetRoomReader
    {
        private readonly QuanLyPhongNetDbContext _dbContext;
        private ProcessFood foodObjectReader;
        private ProcessDrink drinkObjectReader;
        private ProcessCard cardObjectReader;
        private ProcessCategory categoryObjectReader;
        private ProcessClient clientObjectReader;
        private ProcessMember memberObjectReader;
        private ProcessGroupClient groupClientObjectReader;
        private ProcessGroupUser groupUserObjectReader;
        private ProcessUser userObjectReader;
        private ProcessBill billObjectReader;
        private ProcessHourPrice hourPriceObjectReader;

        public NetRoomReader(QuanLyPhongNetDbContext dbContext)
        {
            _dbContext = dbContext;
            foodObjectReader = new ProcessFood(_dbContext);
            drinkObjectReader = new ProcessDrink(_dbContext);
            cardObjectReader = new ProcessCard(_dbContext);
            categoryObjectReader = new ProcessCategory(_dbContext);
            clientObjectReader = new ProcessClient(_dbContext);
            memberObjectReader = new ProcessMember(_dbContext);
            groupClientObjectReader = new ProcessGroupClient(_dbContext);
            groupUserObjectReader = new ProcessGroupUser(_dbContext);
            userObjectReader = new ProcessUser(_dbContext);
            billObjectReader = new ProcessBill(_dbContext);
            hourPriceObjectReader = new ProcessHourPrice(_dbContext);
        }

        public List<QuanLyPhongNet.DTO.Food> GetAllFoods()
        {
            return foodObjectReader.LoadAllFoods();
        }

        public List<QuanLyPhongNet.DTO.Drink> GetAllDrinks()
        {
            return drinkObjectReader.LoadAllDrinks();
        }

        public List<QuanLyPhongNet.DTO.Card> GetAllCards()
        {
            return cardObjectReader.LoadAllCards();
        }

        public List<QuanLyPhongNet.DTO.Client> GetAllClient()
        {
            return clientObjectReader.LoadAllClients();
        }

        public List<QuanLyPhongNet.DTO.Category> GetAllCategories()
        {
            return categoryObjectReader.LoadAllCategories();
        }

        public List<QuanLyPhongNet.DTO.GroupClient> GetAllGroupClients()
        {
            return groupClientObjectReader.LoadAllGroupClients();
        }

        public List<QuanLyPhongNet.DTO.GroupUser> GetAllGroupUsers()
        {
            return groupUserObjectReader.LoadAllGroupUsers();
        }

        public List<QuanLyPhongNet.DTO.Member> GetAllMembers()
        {
            return memberObjectReader.LoadAllMembers();
        }

        public List<QuanLyPhongNet.DTO.User> GetAllUsers()
        {
            return userObjectReader.LoadAllUsers();
        }

        public List<QuanLyPhongNet.DTO.Bill> GetAllBills()
        {
            return billObjectReader.LoadAllBills();
        }

        public List<QuanLyPhongNet.DTO.HourPrice> GetAllHourPrices()
        {
            return hourPriceObjectReader.LoadAllHourPrices();
        }
    }
}
