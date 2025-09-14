# BÁO CÁO PHÂN CHIA CÔNG VIỆC
## HỆ THỐNG QUẢN LÝ PHÒNG NET

---

### **THÔNG TIN DỰ ÁN**
- **Tên dự án:** Hệ thống Quản lý Phòng Net
- **Công nghệ:** C# WinForms, .NET 9.0, Entity Framework Core
- **Kiến trúc:** 3-Layer Architecture (Presentation, Business, Data Access)
- **Số thành viên:** 3 người
- **Thời gian dự kiến:** 4-6 tuần

---

## **PHÂN CHIA CÔNG VIỆC CHO 3 THÀNH VIÊN**

### **👨‍💻 THÀNH VIÊN 1: FRONTEND & USER INTERFACE**
**Trách nhiệm chính:** Phát triển giao diện người dùng và tương tác

#### **Công việc cụ thể:**

**1. Giao diện chính (HomeGUI)**
- Thiết kế và phát triển màn hình chính
- Quản lý trạng thái máy tính (ONLINE/OFFLINE/USING)
- Hiển thị thông tin real-time
- Xử lý sự kiện click, double-click trên máy tính

**2. Giao diện quản lý máy tính**
- `ComputerManageGUI.cs` - Quản lý danh sách máy
- `AddComputerGUI.cs` - Thêm máy tính mới
- Hiển thị trạng thái, thông tin máy tính
- Xử lý bật/tắt/tạm dừng máy

**3. Giao diện đăng nhập và xác thực**
- `LoginGUI.cs` - Đăng nhập admin
- `MemberLoginGUI.cs` - Đăng nhập thành viên
- `LoadingGUI.cs` - Màn hình loading
- Xử lý phân quyền người dùng

**4. Giao diện cấu hình hệ thống**
- `DatabaseConfigurationGUI.cs` - Cấu hình database
- `OptionGUI.cs` - Cài đặt hệ thống
- `HourPriceManageGUI.cs` - Quản lý giá giờ

**5. Tài nguyên và hình ảnh**
- Quản lý thư mục `Resources/` (52 file hình ảnh)
- Thiết kế icon, button, layout
- Responsive design cho các màn hình khác nhau

#### **File cần phát triển:**
```
QuanLyPhongNet/
├── HomeGUI.cs + Designer.cs
├── ComputerManageGUI.cs + Designer.cs  
├── AddComputerGUI.cs + Designer.cs
├── LoginGUI.cs + Designer.cs
├── MemberLoginGUI.cs + Designer.cs
├── LoadingGUI.cs + Designer.cs
├── DatabaseConfigurationGUI.cs + Designer.cs
├── OptionGUI.cs + Designer.cs
├── HourPriceManageGUI.cs + Designer.cs
└── Resources/ (52 files)
```

#### **Kỹ năng yêu cầu:**
- Windows Forms, C# UI Development
- Event handling, Data binding
- UI/UX Design
- Image processing, Icon design

---

### **👨‍💻 THÀNH VIÊN 2: BUSINESS LOGIC & NETWORKING**
**Trách nhiệm chính:** Logic nghiệp vụ và giao tiếp mạng

#### **Công việc cụ thể:**

**1. Quản lý server và networking**
- `ServerManager.cs` - Quản lý server socket
- `NetRoomReader.cs` - Đọc dữ liệu từ client
- `NetRoomWriter.cs` - Ghi dữ liệu đến client
- Xử lý kết nối đa client, port management

**2. Logic tính tiền và thanh toán**
- Tính tiền theo giờ chơi
- Quản lý phiên chơi (GameSession)
- Xử lý hóa đơn và chi tiết hóa đơn
- Logic tạm dừng/tiếp tục phiên chơi

**3. Quản lý dịch vụ**
- `OrderServiceGUI.cs` - Giao diện đặt dịch vụ
- Quản lý thức ăn, nước uống, thẻ game
- Tính toán giá dịch vụ
- Xử lý đơn hàng

**4. Quản lý thành viên và người dùng**
- `AddMember.cs` - Thêm thành viên
- `AddTimeMemberGUI.cs` - Nạp thời gian cho thành viên
- `MemberHomeGUI.cs` - Giao diện thành viên
- Logic phân quyền, xác thực

**5. Quản lý nhóm và phân loại**
- `GroupClientManageGUI2.cs` - Quản lý nhóm máy
- `GroupUserManageGUI2.cs` - Quản lý nhóm người dùng
- `AddGroupClientGUI.cs` - Thêm nhóm máy
- `AddGroupUserGUI.cs` - Thêm nhóm người dùng

#### **File cần phát triển:**
```
QuanLyPhongNet.BUS/
├── ServerManager.cs
├── NetRoomReader.cs
└── NetRoomWriter.cs

QuanLyPhongNet/
├── OrderServiceGUI.cs + Designer.cs
├── AddMember.cs + Designer.cs
├── AddTimeMemberGUI.cs + Designer.cs
├── MemberHomeGUI.cs + Designer.cs
├── GroupClientManageGUI2.cs + Designer.cs
├── GroupUserManageGUI2.cs + Designer.cs
├── AddGroupClientGUI.cs + Designer.cs
└── AddGroupUserGUI.cs + Designer.cs
```

#### **Kỹ năng yêu cầu:**
- Socket Programming, TCP/IP
- Multi-threading, Async programming
- Business logic design
- Network protocols

---

### **👨‍💻 THÀNH VIÊN 3: DATABASE & REPORTING**
**Trách nhiệm chính:** Cơ sở dữ liệu và báo cáo

#### **Công việc cụ thể:**

**1. Data Access Layer (DAO)**
- `ProcessClient.cs` - Xử lý dữ liệu máy tính
- `ProcessBill.cs` - Xử lý hóa đơn
- `ProcessGameSession.cs` - Xử lý phiên chơi
- `ProcessFood.cs`, `ProcessDrink.cs`, `ProcessCard.cs` - Dịch vụ
- `ProcessUser.cs`, `ProcessMember.cs` - Người dùng
- `ProcessCategory.cs` - Danh mục
- `ProcessGroupClient.cs`, `ProcessGroupUser.cs` - Nhóm
- `ProcessHourPrice.cs` - Giá giờ
- `ProcessCustomerLevel.cs` - Cấp độ khách hàng

**2. Database Context và Migration**
- `QuanLyPhongNetDbContext.cs` - Entity Framework context
- `QuanLyPhongNetDbContextFactory.cs` - Factory pattern
- Database migrations và schema
- Connection string management

**3. Data Transfer Objects (DTO)**
- `Client.cs`, `Bill.cs`, `BillDetail.cs`
- `GameSession.cs`, `Food.cs`, `Drink.cs`, `Card.cs`
- `User.cs`, `Member.cs`, `Category.cs`
- `GroupClient.cs`, `GroupUser.cs`, `HourPrice.cs`
- `CustomerLevel.cs`, `InfoClient.cs`, `Account.cs`

**4. Hệ thống báo cáo**
- `ReportGUI.cs` - Giao diện báo cáo
- Báo cáo theo máy tính, ngày, tháng
- Xuất Excel/CSV
- In báo cáo
- Thống kê doanh thu

**5. Common utilities**
- `Parameters.cs` - Tham số hệ thống
- `Settings.cs` - Cài đặt
- `SqlData.cs` - Utilities SQL
- Logging và error handling

#### **File cần phát triển:**
```
QuanLyPhongNet.DAO/
├── ProcessClient.cs
├── ProcessBill.cs
├── ProcessGameSession.cs
├── ProcessFood.cs
├── ProcessDrink.cs
├── ProcessCard.cs
├── ProcessUser.cs
├── ProcessMember.cs
├── ProcessCategory.cs
├── ProcessGroupClient.cs
├── ProcessGroupUser.cs
├── ProcessHourPrice.cs
└── ProcessCustomerLevel.cs

QuanLyPhongNet.DTO/
├── Client.cs
├── Bill.cs
├── BillDetail.cs
├── GameSession.cs
├── Food.cs
├── Drink.cs
├── Card.cs
├── User.cs
├── Member.cs
├── Category.cs
├── GroupClient.cs
├── GroupUser.cs
├── HourPrice.cs
├── CustomerLevel.cs
├── InfoClient.cs
└── Account.cs

QuanLyPhongNet.Common/
├── QuanLyPhongNetDbContext.cs
├── QuanLyPhongNetDbContextFactory.cs
├── Parameters.cs
├── Settings.cs
└── SqlData.cs

QuanLyPhongNet/
├── ReportGUI.cs + Designer.cs
└── LogViewerGUI.cs + Designer.cs
```

#### **Kỹ năng yêu cầu:**
- Entity Framework Core
- SQL Server, Database design
- LINQ, Data modeling
- Report generation, Excel export

---

## **TIMELINE VÀ MILESTONE**

### **Tuần 1-2: Setup và Foundation**
- **Thành viên 1:** Thiết kế UI/UX, tạo layout cơ bản
- **Thành viên 2:** Setup server, networking cơ bản
- **Thành viên 3:** Database design, tạo DTO và DAO cơ bản

### **Tuần 3-4: Core Features**
- **Thành viên 1:** Hoàn thiện giao diện chính, đăng nhập
- **Thành viên 2:** Logic tính tiền, quản lý phiên chơi
- **Thành viên 3:** CRUD operations, data validation

### **Tuần 5-6: Advanced Features & Testing**
- **Thành viên 1:** Giao diện báo cáo, cấu hình
- **Thành viên 2:** Networking hoàn thiện, error handling
- **Thành viên 3:** Báo cáo, export, performance optimization

---

## **DEPENDENCIES VÀ INTEGRATION**

### **Thứ tự phát triển:**
1. **Database Layer** (Thành viên 3) → **Business Layer** (Thành viên 2) → **UI Layer** (Thành viên 1)
2. **Integration points:** API contracts giữa các layer
3. **Testing:** Mỗi thành viên test module của mình trước khi integrate

### **Communication Protocol:**
- **Daily standup:** 15 phút mỗi ngày
- **Weekly review:** 1 giờ mỗi tuần
- **Integration meeting:** Khi cần merge code

---

## **DELIVERABLES**

### **Thành viên 1:**
- [ ] 10+ GUI forms hoàn chỉnh
- [ ] UI/UX design document
- [ ] User manual
- [ ] Screenshots và demo video

### **Thành viên 2:**
- [ ] Server architecture document
- [ ] Network protocol specification
- [ ] Business logic documentation
- [ ] Performance test results

### **Thành viên 3:**
- [ ] Database schema và ERD
- [ ] API documentation
- [ ] Report templates
- [ ] Data migration scripts

---

## **RISK MANAGEMENT**

### **Risks và Mitigation:**
1. **Technical risks:** Code conflicts → Git branching strategy
2. **Timeline risks:** Scope creep → Clear requirements
3. **Quality risks:** Bug integration → Unit testing
4. **Communication risks:** Misunderstanding → Regular meetings

---

## **TOOLS VÀ RESOURCES**

### **Development Tools:**
- **IDE:** Visual Studio 2022
- **Version Control:** Git/GitHub
- **Database:** SQL Server Management Studio
- **Design:** Figma/Adobe XD (UI mockups)

### **Documentation:**
- **API Docs:** Swagger/Postman
- **Database:** ERD diagrams
- **Architecture:** UML diagrams
- **User Guide:** Markdown/Word

---

## **SUCCESS CRITERIA**

### **Technical:**
- [ ] Application builds without errors
- [ ] All features work as specified
- [ ] Database operations are efficient
- [ ] Network communication is stable

### **Business:**
- [ ] User can manage computers effectively
- [ ] Billing system is accurate
- [ ] Reports provide valuable insights
- [ ] System is user-friendly

### **Quality:**
- [ ] Code is well-documented
- [ ] Error handling is comprehensive
- [ ] Performance meets requirements
- [ ] Security best practices followed

---

**📅 Ngày tạo:** $(Get-Date -Format "dd/MM/yyyy")  
**👥 Nhóm:** 3 thành viên  
**📋 Trạng thái:** Ready for development  
**🎯 Mục tiêu:** Hoàn thành trong 4-6 tuần
