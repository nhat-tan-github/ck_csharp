namespace QuanLyPhongNet.DAO
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using QuanLyPhongNet.Common;
    using QuanLyPhongNet.DTO;
    using Microsoft.EntityFrameworkCore;

    public class ProcessCustomerLevel
    {
        private readonly QuanLyPhongNetDbContext _dbContext;

        public ProcessCustomerLevel(QuanLyPhongNetDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public List<CustomerLevel> LoadAllCustomerLevels()
        {
            try
            {
                return _dbContext.CustomerLevels
                    .OrderBy(cl => cl.ClientID)
                    .ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi tải danh sách cấp độ khách hàng: {ex.Message}");
                return new List<CustomerLevel>();
            }
        }

        public CustomerLevel GetCustomerLevelByClientID(int clientID)
        {
            try
            {
                return _dbContext.CustomerLevels
                    .FirstOrDefault(cl => cl.ClientID == clientID);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi lấy cấp độ khách hàng cho ClientID {clientID}: {ex.Message}");
                return null;
            }
        }

        public void InsertCustomerLevel(int clientID, string customerType, decimal totalSpent, 
                                      decimal totalPlayHours, string currentLevel)
        {
            try
            {
                var customerLevel = new CustomerLevel
                {
                    ClientID = clientID,
                    LevelName = currentLevel,
                    MinSpent = totalSpent,
                    DiscountPercent = 0, // Mặc định không giảm giá
                    Description = $"Tự động tạo cho client {clientID}",
                    IsActive = true
                };

                _dbContext.CustomerLevels.Add(customerLevel);
                _dbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi thêm cấp độ khách hàng: {ex.Message}");
                throw;
            }
        }

        public void UpdateCustomerLevel(int customerLevelID, string customerType, decimal totalSpent, 
                                      decimal totalPlayHours, string currentLevel)
        {
            try
            {
                var customerLevel = _dbContext.CustomerLevels
                    .FirstOrDefault(cl => cl.CustomerLevelID == customerLevelID);
                
                if (customerLevel != null)
                {
                    customerLevel.LevelName = currentLevel;
                    customerLevel.MinSpent = totalSpent;
                    customerLevel.Description = $"Cập nhật tự động - Tổng tiêu: {totalSpent:N0} VNĐ";
                    
                    _dbContext.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi cập nhật cấp độ khách hàng: {ex.Message}");
                throw;
            }
        }

        public void UpdateCustomerLevelByClientID(int clientID, string customerType, decimal totalSpent, 
                                                decimal totalPlayHours, string currentLevel)
        {
            try
            {
                var customerLevel = _dbContext.CustomerLevels
                    .FirstOrDefault(cl => cl.ClientID == clientID);
                
                if (customerLevel != null)
                {
                    customerLevel.LevelName = currentLevel;
                    customerLevel.MinSpent = totalSpent;
                    customerLevel.Description = $"Cập nhật tự động - Tổng tiêu: {totalSpent:N0} VNĐ";
                }
                else
                {
                    // Nếu chưa có, tạo mới
                    InsertCustomerLevel(clientID, customerType, totalSpent, totalPlayHours, currentLevel);
                    return;
                }

                _dbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi cập nhật cấp độ khách hàng theo ClientID: {ex.Message}");
                throw;
            }
        }

        public void DeleteCustomerLevel(int customerLevelID)
        {
            try
            {
                var customerLevel = _dbContext.CustomerLevels
                    .FirstOrDefault(cl => cl.CustomerLevelID == customerLevelID);
                
                if (customerLevel != null)
                {
                    _dbContext.CustomerLevels.Remove(customerLevel);
                    _dbContext.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi xóa cấp độ khách hàng: {ex.Message}");
                throw;
            }
        }

        public void CalculateAndUpdateCustomerLevel(int clientID)
        {
            try
            {
                // Tính tổng tiền đã tiêu từ bảng Bills
                var totalSpent = _dbContext.Bills
                    .Where(b => b.ClientID == clientID && b.Status == "Paid")
                    .Sum(b => b.PriceTotal);

                // Tính tổng giờ đã chơi (cần implement logic tính giờ)
                var totalPlayHours = CalculateTotalPlayHours(clientID);

                // Xác định loại khách hàng dựa trên tiêu chí
                var customerType = DetermineCustomerType(totalSpent, totalPlayHours);

                // Cập nhật hoặc tạo mới cấp độ khách hàng
                UpdateCustomerLevelByClientID(clientID, customerType, totalSpent, totalPlayHours, customerType);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi tính toán và cập nhật cấp độ khách hàng: {ex.Message}");
                throw;
            }
        }

        private decimal CalculateTotalPlayHours(int clientID)
        {
            try
            {
                // Logic tính tổng giờ chơi
                // Có thể dựa vào thời gian sử dụng máy tính hoặc các bảng khác
                // Tạm thời trả về 0, cần implement sau
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi tính tổng giờ chơi: {ex.Message}");
                return 0;
            }
        }

        private string DetermineCustomerType(decimal totalSpent, decimal totalPlayHours)
        {
            try
            {
                // Lấy danh sách tiêu chí từ bảng HourPrice
                var hourPrices = _dbContext.HourPrices
                    .Where(hp => hp.IsActive)
                    .OrderByDescending(hp => hp.MinTotalSpent)
                    .ThenByDescending(hp => hp.MinPlayHours)
                    .ToList();

                foreach (var hp in hourPrices)
                {
                    if (totalSpent >= hp.MinTotalSpent && totalPlayHours >= hp.MinPlayHours)
                    {
                        return hp.CustomerType;
                    }
                }

                // Mặc định là khách mới
                return "New";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi xác định loại khách hàng: {ex.Message}");
                return "New";
            }
        }

        public List<CustomerLevel> GetCustomerLevelsByType(string customerType)
        {
            try
            {
                return _dbContext.CustomerLevels
                    .Where(cl => cl.CustomerType == customerType)
                    .OrderBy(cl => cl.TotalSpent)
                    .ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi lấy danh sách khách hàng theo loại {customerType}: {ex.Message}");
                return new List<CustomerLevel>();
            }
        }

        public void UpdateCustomerLevelAfterBill(int clientID, decimal billAmount)
        {
            try
            {
                // Cập nhật cấp độ khách hàng sau khi có hóa đơn mới
                CalculateAndUpdateCustomerLevel(clientID);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi cập nhật cấp độ khách hàng sau hóa đơn: {ex.Message}");
                throw;
            }
        }
    }
}
