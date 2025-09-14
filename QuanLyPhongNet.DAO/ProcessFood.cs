namespace QuanLyPhongNet.DAO
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using QuanLyPhongNet.Common;
    using QuanLyPhongNet.DTO;
    using Microsoft.EntityFrameworkCore;

    public class ProcessFood
    {
        private readonly QuanLyPhongNetDbContext _dbContext;

        public ProcessFood(QuanLyPhongNetDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public List<Food> LoadAllFoods()
        {
            return _dbContext.Foods.ToList();
        }

        public void InsertFood(string foodName, string foodCategory, decimal foodPrice, string unitLot, int inventoryNumber)
        {
            var food = new Food
            {
                Name = foodName,
                CategoryName = foodCategory,
                PriceUnit = foodPrice,
                UnitLot = unitLot,
                InventoryNumber = inventoryNumber
            };
            _dbContext.Foods.Add(food);
            _dbContext.SaveChanges();
        }

        public void UpdateFood(int foodID, string foodName, string foodCategory, decimal foodPrice, string unitLot, int inventoryNumber)
        {
            var food = _dbContext.Foods.FirstOrDefault(x => x.FoodID == foodID);
            if (food != null)
            {
                food.Name = foodName;
                food.CategoryName = foodCategory;
                food.PriceUnit = foodPrice;
                food.UnitLot = unitLot;
                food.InventoryNumber = inventoryNumber;
                _dbContext.SaveChanges();
            }
        }

        public void DeleteFood(int foodID)
        {
            var food = _dbContext.Foods.FirstOrDefault(x => x.FoodID == foodID);
            if (food != null)
            {
                _dbContext.Foods.Remove(food);
                _dbContext.SaveChanges();
            }
        }
    }
}
