namespace QuanLyPhongNet.DAO
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using QuanLyPhongNet.Common;
    using QuanLyPhongNet.DTO;
    using Microsoft.EntityFrameworkCore;

    public class ProcessHourPrice
    {
        private readonly QuanLyPhongNetDbContext _dbContext;

        public ProcessHourPrice(QuanLyPhongNetDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public List<HourPrice> LoadAllHourPrices()
        {
            try
            {
                return _dbContext.HourPrices
                    .Where(hp => hp.IsActive)
                    .OrderBy(hp => hp.MinTotalSpent)
                    .ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi tải danh sách giá giờ: {ex.Message}");
                return new List<HourPrice>();
            }
        }

        public HourPrice GetHourPriceByType(string customerType)
        {
            try
            {
                return _dbContext.HourPrices
                    .FirstOrDefault(hp => hp.CustomerType == customerType && hp.IsActive);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi lấy giá giờ theo loại {customerType}: {ex.Message}");
                return null;
            }
        }

        public HourPrice GetHourPriceByCriteria(decimal totalSpent, decimal totalPlayHours)
        {
            try
            {
                // Tìm loại khách phù hợp nhất dựa trên tiêu chí
                var hourPrices = _dbContext.HourPrices
                    .Where(hp => hp.IsActive)
                    .OrderByDescending(hp => hp.MinTotalSpent)
                    .ThenByDescending(hp => hp.MinPlayHours)
                    .ToList();

                foreach (var hp in hourPrices)
                {
                    if (totalSpent >= hp.MinTotalSpent && totalPlayHours >= hp.MinPlayHours)
                    {
                        return hp;
                    }
                }

                // Nếu không tìm thấy, trả về loại New (mặc định)
                return hourPrices.FirstOrDefault(hp => hp.CustomerType == "New");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi lấy giá giờ theo tiêu chí: {ex.Message}");
                return null;
            }
        }

        public void InsertHourPrice(string customerType, decimal minTotalSpent, int minPlayHours, 
                                  decimal pricePerHour, string description)
        {
            try
            {
                var hourPrice = new HourPrice
                {
                    CustomerType = customerType,
                    MinTotalSpent = minTotalSpent,
                    MinPlayHours = minPlayHours,
                    PricePerHour = pricePerHour,
                    Description = description,
                    IsActive = true,
                    CreatedDate = DateTime.Now,
                    UpdatedDate = DateTime.Now
                };

                _dbContext.HourPrices.Add(hourPrice);
                _dbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi thêm giá giờ: {ex.Message}");
                throw;
            }
        }

        public void UpdateHourPrice(int hourPriceID, string customerType, decimal minTotalSpent, 
                                  int minPlayHours, decimal pricePerHour, string description)
        {
            try
            {
                var hourPrice = _dbContext.HourPrices.FirstOrDefault(hp => hp.HourPriceID == hourPriceID);
                if (hourPrice != null)
                {
                    hourPrice.CustomerType = customerType;
                    hourPrice.MinTotalSpent = minTotalSpent;
                    hourPrice.MinPlayHours = minPlayHours;
                    hourPrice.PricePerHour = pricePerHour;
                    hourPrice.Description = description;
                    hourPrice.UpdatedDate = DateTime.Now;

                    _dbContext.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi cập nhật giá giờ: {ex.Message}");
                throw;
            }
        }

        public void DeleteHourPrice(int hourPriceID)
        {
            try
            {
                var hourPrice = _dbContext.HourPrices.FirstOrDefault(hp => hp.HourPriceID == hourPriceID);
                if (hourPrice != null)
                {
                    // Soft delete - chỉ đánh dấu không hoạt động
                    hourPrice.IsActive = false;
                    hourPrice.UpdatedDate = DateTime.Now;
                    _dbContext.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi xóa giá giờ: {ex.Message}");
                throw;
            }
        }

        public void ActivateHourPrice(int hourPriceID)
        {
            try
            {
                var hourPrice = _dbContext.HourPrices.FirstOrDefault(hp => hp.HourPriceID == hourPriceID);
                if (hourPrice != null)
                {
                    hourPrice.IsActive = true;
                    hourPrice.UpdatedDate = DateTime.Now;
                    _dbContext.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi kích hoạt giá giờ: {ex.Message}");
                throw;
            }
        }

        public decimal GetPricePerHourForClient(int clientID)
        {
            try
            {
                // Lấy thông tin cấp độ khách hàng
                var customerLevel = _dbContext.CustomerLevels
                    .FirstOrDefault(cl => cl.ClientID == clientID);

                if (customerLevel != null)
                {
                    var hourPrice = GetHourPriceByType(customerLevel.CustomerType);
                    return hourPrice?.PricePerHour ?? 30000; // Mặc định 30k/giờ
                }

                // Nếu chưa có cấp độ, trả về giá mặc định
                return 30000;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi lấy giá giờ cho khách hàng {clientID}: {ex.Message}");
                return 30000; // Giá mặc định
            }
        }
    }
}
