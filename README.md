# Hệ Thống Quản Lý Phòng Net

## Mô tả
Hệ thống quản lý phòng net được xây dựng bằng C# WinForms với Entity Framework Core, cung cấp đầy đủ chức năng quản lý máy tính, tính tiền theo giờ, và báo cáo chi tiết.

## Tính năng chính

### 1. Quản lý máy tính
- **Thêm máy tính mới**: Mặc định trạng thái "OFFLINE"
- **Bật máy**: Bắt đầu phiên chơi và tính tiền theo giờ
- **Tạm dừng**: Khóa máy tạm thời (phiên chơi vẫn được lưu)
- **Tắt máy**: Kết thúc phiên chơi và tính tiền cuối cùng

### 2. Hệ thống tính tiền
- **Tính tiền theo giờ**: Dựa trên thời gian thực tế sử dụng
- **Dịch vụ bổ sung**: Thức ăn, nước uống, thẻ game
- **Tổng tiền**: Tiền chơi game + Tiền dịch vụ
- **Lưu trữ phiên chơi**: Theo dõi chi tiết từng phiên

### 3. Báo cáo chi tiết
- **Báo cáo theo máy tính**: Chi tiết từng máy
- **Báo cáo theo ngày**: Tổng hợp theo ngày
- **Báo cáo theo tháng**: Tổng hợp theo tháng
- **Báo cáo tổng hợp**: Thống kê tổng quan
- **Xuất Excel**: Xuất dữ liệu ra file CSV
- **In báo cáo**: In trực tiếp từ ứng dụng

## Cấu trúc database

### Bảng chính
- **Clients**: Thông tin máy tính
- **Bills**: Hóa đơn thanh toán
- **BillDetails**: Chi tiết hóa đơn
- **GameSessions**: Phiên chơi game
- **Foods/Drinks/Cards**: Sản phẩm dịch vụ
- **Categories**: Danh mục sản phẩm
- **Users/Members**: Người dùng hệ thống
- **HourPrices**: Cấu hình giá giờ

### Quan hệ dữ liệu
- Mỗi máy tính có thể có nhiều phiên chơi
- Mỗi phiên chơi tạo ra một hóa đơn
- Hóa đơn có thể có nhiều chi tiết dịch vụ
- Giá giờ được cấu hình linh hoạt

## Hướng dẫn sử dụng

### 1. Khởi động hệ thống
1. Chạy file `QuanLyPhongNet.exe`
2. Đăng nhập với tài khoản quản trị
3. Hệ thống sẽ tự động khởi động server

### 2. Quản lý máy tính
1. **Thêm máy**: Click nút "Thêm máy tính" → Nhập thông tin → Lưu
2. **Bật máy**: Chọn máy → Click "Bật máy" → Nhập tên người chơi → Xác nhận
3. **Tạm dừng**: Chọn máy đang chơi → Click "Khóa máy" → Xác nhận
4. **Tắt máy**: Chọn máy → Click "Tắt máy" → Xác nhận

### 3. Tính tiền
1. Chọn máy đang chơi
2. Click "Tính tiền"
3. Xác nhận kết thúc phiên chơi
4. Hệ thống tự động tính:
   - Thời gian chơi × Giá giờ
   - Tổng tiền dịch vụ
   - Tổng cộng

### 4. Tạo báo cáo
1. Click nút "Báo cáo" hoặc menu "Báo cáo"
2. Chọn loại báo cáo:
   - Theo máy tính
   - Theo ngày
   - Theo tháng
   - Tổng hợp
3. Chọn khoảng thời gian
4. Chọn máy tính cụ thể (nếu cần)
5. Click "Tạo báo cáo"
6. Xuất Excel hoặc In báo cáo

## Cấu hình hệ thống

### 1. Giá giờ
- Vào "Quản lý giá giờ"
- Thiết lập giá theo giờ cho từng loại khách hàng
- Có thể cấu hình giá khác nhau cho giờ cao điểm

### 2. Nhóm máy tính
- Tạo nhóm máy để quản lý dễ dàng
- Mỗi nhóm có thể có cấu hình riêng

### 3. Nhóm người dùng
- Phân quyền người dùng hệ thống
- Quản lý quyền truy cập

## Lưu ý kỹ thuật

### 1. Yêu cầu hệ thống
- Windows 10 trở lên
- .NET 9.0 Runtime
- SQL Server hoặc SQLite
- RAM: 4GB trở lên

### 2. Cấu hình mạng
- Port mặc định: 9999
- Hỗ trợ nhiều client kết nối đồng thời
- Tự động tìm port thay thế nếu port chính bị chiếm

### 3. Bảo mật
- Mã hóa mật khẩu
- Phân quyền người dùng
- Log hoạt động hệ thống

## Xử lý sự cố

### 1. Máy không kết nối được
- Kiểm tra kết nối mạng
- Kiểm tra firewall
- Khởi động lại server

### 2. Lỗi tính tiền
- Kiểm tra cấu hình giá giờ
- Kiểm tra dữ liệu phiên chơi
- Xem log lỗi

### 3. Báo cáo không hiển thị
- Kiểm tra kết nối database
- Kiểm tra quyền truy cập
- Xác nhận có dữ liệu trong khoảng thời gian

## Phát triển

### 1. Cấu trúc project
```
QuanLyPhongNet/
├── QuanLyPhongNet/          # Main application
├── QuanLyPhongNet.BUS/      # Business logic
├── QuanLyPhongNet.DAO/      # Data access
├── QuanLyPhongNet.DTO/      # Data transfer objects
└── QuanLyPhongNet.Common/   # Common utilities
```

### 2. Công nghệ sử dụng
- **Frontend**: Windows Forms (.NET 9.0)
- **Backend**: C# với Entity Framework Core
- **Database**: SQL Server / SQLite
- **Networking**: Socket programming
- **Architecture**: 3-layer architecture

### 3. Mở rộng tính năng
- Thêm giao diện web
- Tích hợp thanh toán online
- Thêm báo cáo real-time
- Tích hợp camera giám sát

## Liên hệ hỗ trợ
- Email: quandinh.09022003@gmail.com
- Hotline: 0963****73
- LinkedIn: https://www.linkedin.com/in/%C4%91inh-xu%C3%A2n-h%E1%BB%93ng-qu%C3%A2n-1003a1365/

## Phiên bản
- **Version**: 2.0.0
- **Release Date**: 2024
- **Compatibility**: Windows 10+, .NET 9.0
