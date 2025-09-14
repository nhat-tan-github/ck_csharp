namespace QuanLyPhongNet.DAO
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using QuanLyPhongNet.Common;
    using QuanLyPhongNet.DTO;
    using Microsoft.EntityFrameworkCore;

    public class ProcessDrink
    {
        private readonly QuanLyPhongNetDbContext _dbContext;

        public ProcessDrink(QuanLyPhongNetDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public List<Drink> LoadAllDrinks()
        {
            return _dbContext.Drinks.ToList();
        }

        public void InsertDrink(string drinkName, string drinkCategory, decimal drinkPrice, string unitLot, int inventoryNumber)
        {
            var drink = new Drink
            {
                Name = drinkName,
                CategoryName = drinkCategory,
                PriceUnit = drinkPrice,
                UnitLot = unitLot,
                InventoryNumber = inventoryNumber
            };
            _dbContext.Drinks.Add(drink);
            _dbContext.SaveChanges();
        }

        public void UpdateDrink(int drinkID, string drinkName, string drinkCategory, decimal drinkPrice, string unitLot, int inventoryNumber)
        {
            var drink = _dbContext.Drinks.FirstOrDefault(x => x.DrinkID == drinkID);
            if (drink != null)
            {
                drink.Name = drinkName;
                drink.CategoryName = drinkCategory;
                drink.PriceUnit = drinkPrice;
                drink.UnitLot = unitLot;
                drink.InventoryNumber = inventoryNumber;
                _dbContext.SaveChanges();
            }
        }

        public void DeleteDrink(int drinkID)
        {
            var drink = _dbContext.Drinks.FirstOrDefault(x => x.DrinkID == drinkID);
            if (drink != null)
            {
                _dbContext.Drinks.Remove(drink);
                _dbContext.SaveChanges();
            }
        }
    }
}
