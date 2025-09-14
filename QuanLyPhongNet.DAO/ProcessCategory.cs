namespace QuanLyPhongNet.DAO
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using QuanLyPhongNet.Common;
    using QuanLyPhongNet.DTO;
    using Microsoft.EntityFrameworkCore;

    public class ProcessCategory
    {
        private readonly QuanLyPhongNetDbContext _dbContext;

        public ProcessCategory(QuanLyPhongNetDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public List<Category> LoadAllCategories()
        {
            return _dbContext.Categories.ToList();
        }

        public void InsertCategory(string categoryName, string unitLot)
        {
            var category = new Category
            {
                CategoryName = categoryName,
                UnitLot = unitLot
            };
            _dbContext.Categories.Add(category);
            _dbContext.SaveChanges();
        }

        public void UpdateCategory(int categoryID, string categoryName, string unitLot)
        {
            var category = _dbContext.Categories.FirstOrDefault(x => x.CategoryID == categoryID);
            if (category != null)
            {
                category.CategoryName = categoryName;
                category.UnitLot = unitLot;
                _dbContext.SaveChanges();
            }
        }

        public void DeleteCategory(int categoryID)
        {
            var category = _dbContext.Categories.FirstOrDefault(x => x.CategoryID == categoryID);
            if (category != null)
            {
                _dbContext.Categories.Remove(category);
                _dbContext.SaveChanges();
            }
        }
    }
}
