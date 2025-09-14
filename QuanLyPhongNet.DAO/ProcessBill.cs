namespace QuanLyPhongNet.DAO
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using QuanLyPhongNet.Common;
    using QuanLyPhongNet.DTO;
    using Microsoft.EntityFrameworkCore;

    public class ProcessBill
    {
        private readonly QuanLyPhongNetDbContext _dbContext;

        public ProcessBill(QuanLyPhongNetDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public int CreateNewBill(string userName, DateTime foundedDate, decimal priceTotal, int? clientID = null, string status = "Pending", decimal serviceTotal = 0, string paymentMethod = "Cash", string notes = "")
        {
            var bill = new Bill
            {
                UserName = userName,
                FoundedDate = foundedDate,
                PriceTotal = priceTotal,
                ClientID = clientID,
                Status = status,
                ServiceTotal = serviceTotal,
                PaymentMethod = paymentMethod,
                Notes = notes
            };
            _dbContext.Bills.Add(bill);
            _dbContext.SaveChanges();
            return bill.BillID; // Trả về BillID vừa tạo
        }

        public void CreateBillDetail(int billID, string productType, int productID, int quantity, decimal unitPrice, decimal totalPrice)
        {
            var billDetail = new BillDetail
            {
                BillID = billID,
                ProductType = productType,
                ProductID = productID,
                Quantity = quantity,
                UnitPrice = unitPrice,
                TotalPrice = totalPrice
            };
            _dbContext.BillDetails.Add(billDetail);
            _dbContext.SaveChanges();
        }
        public List<QuanLyPhongNet.DTO.Bill> LoadAllBills()
        {
            try
            {
                var bills = _dbContext.Bills.ToList();
                Console.WriteLine($"Debug: Loaded {bills.Count} Bills from database");
                return bills;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi load Bills: {ex.Message}");
                return new List<QuanLyPhongNet.DTO.Bill>();
            }
        }

        public List<BillDetail> LoadBillDetailsByBillID(int billID)
        {
            try
            {
                // Tạm thời trả về danh sách rỗng vì chưa có bảng BillDetails
                // Trong thực tế, cần tạo bảng BillDetails và map với BillDetail DTO
                return new List<BillDetail>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi load BillDetails: {ex.Message}");
                return new List<BillDetail>();
            }
        }
    }
}
