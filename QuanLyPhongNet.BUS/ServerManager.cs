using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using QuanLyPhongNet.DTO;
using System.IO;
using System.Threading;
using QuanLyPhongNet.BUS;
using QuanLyPhongNet.Common;

namespace QuanLyPhongNet.BUS
{
    public class ServerManager
    {
        private readonly QuanLyPhongNetDbContext _dbContext;
        IPEndPoint iP;
        Socket socketServer;
        public List<InfoClient> arrClient;
        public List<GameSession> activeSessions;
        const int portCode = 9999;
        const int maxGetByte = 1024 * 5000;
        public static int refreshClient = -1;
        public const int change = -1;
        const int request = 0;
        const string wait = "WAITING";
        const string USING = "USING";
        const string OFFLINE = "OFFLINE";
        public TimeSpan totalTime;

        public ServerManager(QuanLyPhongNetDbContext dbContext)
        {
            _dbContext = dbContext;
            arrClient = new List<InfoClient>();
            activeSessions = new List<GameSession>();
            
            try
            {
                // Thử bind vào port với tùy chọn ReuseAddress
                iP = new IPEndPoint(IPAddress.Any, portCode);
                socketServer = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.IP);
                
                // Đặt tùy chọn để có thể reuse address
                socketServer.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
                
                // Thử bind
                socketServer.Bind(iP);
                
                Thread OkeFine = new Thread(StartAceptClient);
                OkeFine.IsBackground = true;
                OkeFine.Start();
                
                Console.WriteLine($"Server đã khởi động thành công trên port {portCode}");
                
                // Tự động tạo các máy tính mô phỏng
                CreateMockClients();
            }
            catch (SocketException ex)
            {
                Console.WriteLine($"Lỗi khi khởi động server: {ex.Message}");
                Console.WriteLine($"Error Code: {ex.SocketErrorCode}");
                
                // Nếu port đã được sử dụng, thử port khác
                if (ex.SocketErrorCode == SocketError.AddressAlreadyInUse)
                {
                    try
                    {
                        // Thử port khác
                        int alternativePort = portCode + 1;
                        iP = new IPEndPoint(IPAddress.Any, alternativePort);
                        socketServer = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.IP);
                        socketServer.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
                        socketServer.Bind(iP);
                        
                        Thread OkeFine = new Thread(StartAceptClient);
                        OkeFine.IsBackground = true;
                        OkeFine.Start();
                        
                        Console.WriteLine($"Server đã khởi động thành công trên port thay thế {alternativePort}");
                        
                        // Tự động tạo các máy tính mô phỏng
                        CreateMockClients();
                    }
                    catch (Exception ex2)
                    {
                        Console.WriteLine($"Không thể khởi động server trên port thay thế: {ex2.Message}");
                        // Tạo mock clients ngay cả khi server không chạy được
                        CreateMockClients();
                    }
                }
                else
                {
                    // Tạo mock clients ngay cả khi server không chạy được
                    CreateMockClients();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi không xác định khi khởi động server: {ex.Message}");
                // Tạo mock clients ngay cả khi server không chạy được
                CreateMockClients();
            }
        }

        public void StartAceptClient()
        {
            try
            {
                while (true)
                {
                    socketServer.Listen(100);
                    Socket newClient = socketServer.Accept();
                    Thread listenClient = new Thread(ReceiveDataFromClient);
                    listenClient.IsBackground = true;
                    listenClient.Start(newClient);
                }
            }
            catch
            {
                // Xử lý lỗi
            }
        }

        public void ReceiveDataFromClient(object obj)
        {
            Socket currentClient = obj as Socket;
            try
            {
                while (true)
                {
                    byte[] messegeFromClient = new byte[1024 * 5000];
                    currentClient.Receive(messegeFromClient);
                    string messege = (string)CovertToMessege(messegeFromClient);
                    List<string> lstMessege = messege.Split('|').ToList();
                    
                    if (lstMessege[request].Equals("ConnectWithMePls!!"))
                    {
                        arrClient.Add(
                        new InfoClient()
                        {
                            stateClient = OFFLINE, // Mặc định là tắt
                            client = currentClient,
                            nameClient = lstMessege[1]
                        });
                        refreshClient = change;
                    }
                    
                    if (lstMessege[request].Equals("AllowToLogInPls!!"))
                    {
                        if (CheckLogin(lstMessege[1], lstMessege[2]))
                        {
                            currentClient.Send(ConvertToByte("OkePlayGo|" + lstMessege[1] + "|" + totalTime + "|"));
                            ChangeStateClient(currentClient, "MEMBER USING", lstMessege[1]);
                        }
                        else
                        {
                            currentClient.Send(ConvertToByte("Acount not exist !! Or Wrong Username, Password"));
                            ChangeStateClient(currentClient, "WAITING", lstMessege[1]);
                        }
                    }
                    
                    if (lstMessege[request].Equals("LogOutPls!!"))
                    {
                        UpdateRemainTime(lstMessege[1], TimeSpan.Parse(lstMessege[2]));
                    }
                }
            }
            catch
            {
                // Xử lý lỗi
            }
        }

        public void UpdateRemainTime(string userName, TimeSpan remainTime)
        {
            userName = userName.ToUpper();
            List<Member> lstMember = new NetRoomReader(_dbContext).GetAllMembers();

            foreach (Member m in lstMember)
            {
                m.AccountName = m.AccountName.ToUpper();
                if (m.AccountName.Equals(userName))
                {
                    decimal money = m.CurrentMoney - ChangeUseTimeToMinutes(remainTime.ToString()) * 100;
                    new NetRoomWriter(_dbContext).UpdateMember(1, m.AccountName, m.Password, m.GroupUserName, remainTime, money, m.Status);
                }
            }
        }

        private bool CheckLogin(string userName, string pass)
        {
            userName = userName.ToUpper();
            List<Member> lstMember = new NetRoomReader(_dbContext).GetAllMembers();
            foreach (Member m in lstMember)
            {
                m.AccountName = m.AccountName.ToUpper();
                if (m.AccountName.Equals(userName) && m.Password.Equals(pass))
                {
                    if (ChangeUseTimeToMinutes(m.TimeInAccount.ToString()) > 0)
                    {
                        totalTime = m.TimeInAccount;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            return false;
        }

        private int ChangeUseTimeToMinutes(String useTime)
        {
            int minutes = 0;
            string[] arrListStr = useTime.Split(':');
            if (int.Parse(arrListStr[1]) > 0)
            {
                minutes = minutes + int.Parse(arrListStr[1]);
            }
            if (int.Parse(arrListStr[0]) > 0)
            {
                minutes = minutes + int.Parse(arrListStr[0]) * 60;
            }
            return minutes;
        }

        // Phương thức mới để bật máy và bắt đầu phiên chơi
        public bool StartGameSession(string computerName, string userName = "")
        {
            try
            {
                var client = arrClient.FirstOrDefault(c => c.nameClient == computerName);
                if (client == null) 
                {
                    Console.WriteLine($"Không tìm thấy client: {computerName}");
                    return false;
                }

                // Kiểm tra trạng thái máy
                if (client.stateClient == USING)
                {
                    Console.WriteLine($"Máy {computerName} đang được sử dụng");
                    return false;
                }

                // Lấy giá giờ từ database
                decimal hourlyRate = GetHourlyRate();
                
                // Tạo phiên chơi mới
                var session = new GameSession(
                    GetClientID(computerName), 
                    computerName, 
                    userName, 
                    hourlyRate
                );
                
                activeSessions.Add(session);
                
                // Cập nhật trạng thái máy trong memory
                client.stateClient = USING;
                client.startTime = DateTime.Now;
                client.nameCustomer = userName;
                
                // Cập nhật trạng thái máy vào database
                UpdateClientStatusInDatabase(computerName, "USING", userName);
                
                // Gửi lệnh bật máy đến client (nếu có socket)
                if (client.client != null)
                {
                    client.client.Send(ConvertToByte("START_GAME"));
                }
                
                Console.WriteLine($"Đã bật máy {computerName} cho user {userName}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi bắt đầu phiên chơi: {ex.Message}");
                return false;
            }
        }

        // Phương thức mới để tắt máy và kết thúc phiên chơi
        public bool EndGameSession(string computerName)
        {
            try
            {
                var client = arrClient.FirstOrDefault(c => c.nameClient == computerName);
                if (client == null) return false;

                // Tìm và kết thúc phiên chơi
                var session = activeSessions.FirstOrDefault(s => s.ClientName == computerName && s.Status == "ACTIVE");
                if (session != null)
                {
                    session.EndSession();
                    
                    // Tính giảm giá dựa trên cấp độ khách hàng
                    decimal discountAmount = CalculateCustomerDiscount(session.UserName, session.TotalAmount);
                    decimal finalAmount = session.TotalAmount - discountAmount;
                    
                    // Lưu phiên chơi vào database
                    SaveGameSession(session);
                    
                    // Tạo bill với thông tin giảm giá
                    var bill = new Bill(
                        session.UserName,
                        DateTime.Now,
                        finalAmount,
                        session.ClientID,
                        "PAID"
                    );
                    
                    bill.StartTime = session.StartTime;
                    bill.EndTime = session.EndTime;
                    bill.PlayTimeHours = session.CalculatePlayTime();
                    bill.HourlyRate = session.HourlyRate;
                    bill.ServiceTotal = session.CalculateServiceFee();
                    bill.Notes = discountAmount > 0 ? $"Đã giảm giá: {discountAmount:N0} VNĐ" : "";
                    
                    // Lưu bill vào database
                    SaveBill(bill);
                    
                    // Cập nhật cấp độ khách hàng sau khi thanh toán
                    UpdateCustomerLevelAfterPayment(session.UserName, finalAmount);
                    
                    // Xóa phiên chơi khỏi danh sách active
                    activeSessions.Remove(session);
                    
                    Console.WriteLine($"Đã tạo bill cho phiên chơi {computerName}: {finalAmount:N0} VNĐ");
                }

                // Cập nhật trạng thái máy trong memory
                client.stateClient = OFFLINE;
                client.startTime = new DateTime();
                client.nameCustomer = "";
                
                // Cập nhật trạng thái máy vào database
                UpdateClientStatusInDatabase(computerName, "OFFLINE", "");
                
                // Gửi lệnh tắt máy đến client (nếu có socket)
                if (client.client != null)
                {
                    client.client.Send(ConvertToByte("SHUTDOWN"));
                }
                
                Console.WriteLine($"Đã tắt máy {computerName}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi kết thúc phiên chơi: {ex.Message}");
                return false;
            }
        }

        // Phương thức để tính tiền phiên chơi (chỉ tính toán, không tạo Bill)
        public decimal CalculateSessionBill(string computerName)
        {
            try
            {
                var session = activeSessions.FirstOrDefault(s => s.ClientName == computerName && s.Status == "ACTIVE");
                if (session == null) return 0;

                // Tính giảm giá dựa trên cấp độ khách hàng
                decimal discountAmount = CalculateCustomerDiscount(session.UserName, session.TotalAmount);
                decimal finalAmount = session.TotalAmount - discountAmount;
                
                Console.WriteLine($"Tính tiền phiên chơi {computerName}: {finalAmount:N0} VNĐ (giảm giá: {discountAmount:N0} VNĐ)");
                return finalAmount;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi tính tiền: {ex.Message}");
                return 0;
            }
        }

        // Phương thức để lấy giá giờ từ database
        private decimal GetHourlyRate()
        {
            try
            {
                var hourPrice = _dbContext.HourPrices.FirstOrDefault(hp => hp.IsActive);
                return hourPrice?.PricePerHour ?? 10000; // Mặc định 10,000 VND/giờ
            }
            catch
            {
                return 10000; // Giá mặc định nếu có lỗi
            }
        }

        // Phương thức để lấy ClientID từ tên máy
        private int GetClientID(string computerName)
        {
            try
            {
                var client = _dbContext.Clients.FirstOrDefault(c => c.ClientName == computerName);
                return client?.ClientID ?? 0;
            }
            catch
            {
                return 0;
            }
        }

        // Phương thức để lưu phiên chơi vào database
        private void SaveGameSession(GameSession session)
        {
            try
            {
                // Đảm bảo SessionID = 0 để Entity Framework tự động tạo ID mới
                if (session.SessionID != 0)
                {
                    session.SessionID = 0;
                }
                
                _dbContext.GameSessions.Add(session);
                _dbContext.SaveChanges();
                Console.WriteLine($"Đã lưu GameSession vào database: {session.ClientName} - {session.UserName} - {session.TotalAmount:N0} VNĐ");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi lưu phiên chơi: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }

        // Phương thức để lưu bill vào database
        private void SaveBill(Bill bill)
        {
            try
            {
                // Đảm bảo BillID = 0 để Entity Framework tự động tạo ID mới
                if (bill.BillID != 0)
                {
                    bill.BillID = 0;
                }
                
                _dbContext.Bills.Add(bill);
                _dbContext.SaveChanges();
                Console.WriteLine($"Đã lưu Bill vào database: {bill.UserName} - {bill.PriceTotal:N0} VNĐ");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi lưu bill: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }

        // Phương thức cập nhật trạng thái máy vào database
        private void UpdateClientStatusInDatabase(string computerName, string status, string userName)
        {
            try
            {
                var client = _dbContext.Clients.FirstOrDefault(c => c.ClientName == computerName);
                if (client != null)
                {
                    client.Status = status;
                    client.CurrentUserName = userName;
                    
                    // Cập nhật thời gian bắt đầu/kết thúc tùy theo trạng thái
                    if (status == "USING")
                    {
                        client.LastStartTime = DateTime.Now;
                    }
                    else if (status == "OFFLINE")
                    {
                        client.LastEndTime = DateTime.Now;
                    }
                    
                    _dbContext.SaveChanges();
                    Console.WriteLine($"Đã cập nhật trạng thái máy {computerName} thành {status} trong database");
                }
                else
                {
                    Console.WriteLine($"Không tìm thấy máy {computerName} trong database");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi cập nhật trạng thái máy trong database: {ex.Message}");
            }
        }

        // Phương thức tính giảm giá dựa trên cấp độ khách hàng
        private decimal CalculateCustomerDiscount(string userName, decimal totalAmount)
        {
            try
            {
                // Lấy thông tin member
                var member = _dbContext.Members.FirstOrDefault(m => m.AccountName == userName);
                if (member == null) return 0;

                // Tính tổng tiền đã tiêu của member
                var totalSpent = _dbContext.Bills
                    .Where(b => b.UserName == userName && b.Status == "PAID")
                    .Sum(b => b.PriceTotal);

                // Lấy cấp độ khách hàng dựa trên tổng tiền đã tiêu
                var customerLevel = _dbContext.CustomerLevels
                    .Where(cl => cl.MinSpent <= totalSpent && cl.IsActive)
                    .OrderByDescending(cl => cl.MinSpent)
                    .FirstOrDefault();

                if (customerLevel != null && customerLevel.DiscountPercent > 0)
                {
                    decimal discountAmount = totalAmount * (customerLevel.DiscountPercent / 100);
                    Console.WriteLine($"Áp dụng giảm giá {customerLevel.DiscountPercent}% cho {userName}: {discountAmount:N0} VNĐ");
                    return discountAmount;
                }

                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi tính giảm giá: {ex.Message}");
                return 0;
            }
        }

        // Phương thức cập nhật cấp độ khách hàng sau khi thanh toán
        private void UpdateCustomerLevelAfterPayment(string userName, decimal paymentAmount)
        {
            try
            {
                // Tính tổng tiền đã tiêu sau khi thanh toán
                var totalSpent = _dbContext.Bills
                    .Where(b => b.UserName == userName && b.Status == "PAID")
                    .Sum(b => b.PriceTotal);

                // Lấy member
                var member = _dbContext.Members.FirstOrDefault(m => m.AccountName == userName);
                if (member == null) return;

                // Xác định cấp độ mới dựa trên tổng tiền đã tiêu
                var newLevel = _dbContext.CustomerLevels
                    .Where(cl => cl.MinSpent <= totalSpent && cl.IsActive)
                    .OrderByDescending(cl => cl.MinSpent)
                    .FirstOrDefault();

                if (newLevel != null)
                {
                    // Cập nhật hoặc tạo mới customer level cho member
                    var existingLevel = _dbContext.CustomerLevels
                        .FirstOrDefault(cl => cl.ClientID == member.MemberID);

                    if (existingLevel != null)
                    {
                        existingLevel.LevelName = newLevel.LevelName;
                        existingLevel.MinSpent = totalSpent;
                        existingLevel.DiscountPercent = newLevel.DiscountPercent;
                        existingLevel.Description = $"Cập nhật tự động - Tổng tiêu: {totalSpent:N0} VNĐ";
                    }
                    else
                    {
                        var customerLevel = new CustomerLevel
                        {
                            ClientID = member.MemberID,
                            LevelName = newLevel.LevelName,
                            MinSpent = totalSpent,
                            DiscountPercent = newLevel.DiscountPercent,
                            Description = $"Tự động tạo - Tổng tiêu: {totalSpent:N0} VNĐ",
                            IsActive = true
                        };
                        _dbContext.CustomerLevels.Add(customerLevel);
                    }

                    _dbContext.SaveChanges();
                    Console.WriteLine($"Đã cập nhật cấp độ khách hàng cho {userName}: {newLevel.LevelName} ({newLevel.DiscountPercent}% giảm giá)");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi cập nhật cấp độ khách hàng: {ex.Message}");
            }
        }

        // Phương thức tạo các máy tính mô phỏng
        private void CreateMockClients()
        {
            try
            {
                // Lấy danh sách máy tính từ database
                var clients = _dbContext.Clients.ToList();
                
                foreach (var client in clients)
                {
                    var mockClient = new InfoClient
                    {
                        nameClient = client.ClientName,
                        // Đồng bộ trạng thái từ database
                        stateClient = client.Status ?? OFFLINE,
                        startTime = client.LastStartTime ?? new DateTime(),
                        remainTime = "00:00",
                        client = null, // Không có socket thật
                        nameCustomer = client.CurrentUserName ?? ""
                    };
                    
                    arrClient.Add(mockClient);
                    Console.WriteLine($"Đã tạo mock client: {client.ClientName} - Trạng thái: {mockClient.stateClient}");
                }
                
                Console.WriteLine($"Đã tạo {arrClient.Count} máy tính mô phỏng và đồng bộ trạng thái từ database");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi tạo mock clients: {ex.Message}");
                
                // Tạo một số máy tính mặc định nếu không thể đọc từ database
                var defaultClients = new[] { "PC001", "PC002", "PC003", "PC004", "PC005" };
                
                foreach (var clientName in defaultClients)
                {
                    var mockClient = new InfoClient
                    {
                        nameClient = clientName,
                        stateClient = OFFLINE,
                        startTime = new DateTime(),
                        remainTime = "00:00",
                        client = null, // Không có socket thật
                        nameCustomer = ""
                    };
                    
                    arrClient.Add(mockClient);
                }
                
                Console.WriteLine($"Đã tạo {arrClient.Count} máy tính mặc định");
            }
        }

        // Phương thức cũ để tương thích
        public decimal TotalPrice(int index)
        {
            InfoClient client = arrClient[index];
            if (client.stateClient == "MEMBER USING")
            {
                return 0;
            }
            TimeSpan time = DateTime.Now.Subtract(client.startTime);
            client.stateClient = "WAITING";
            client.client.Send(ConvertToByte("PAYMENT"));
            decimal total = 0;
            string useTime = time.ToString();
            decimal priceperminutes = 100;
            int minutes = ChangeUseTimeToMinutes(useTime);
            if (minutes == 0 || minutes < 20)
                return 2000;
            total = total + minutes * priceperminutes;
            return total;
        }

        public void LockClient(int index)
        {
            InfoClient client = arrClient[index];
            client.stateClient = "WAITING";
            client.client.Send(ConvertToByte("LockClient!"));
        }

        public void ShutdownClient(int index)
        {
            InfoClient client = arrClient[index];
            try
            {
                // Gửi lệnh tắt máy đến client
                client.client.Send(ConvertToByte("SHUTDOWN"));
                client.stateClient = OFFLINE;
                client.startTime = new DateTime();
            }
            catch (Exception ex)
            {
                // Xử lý lỗi nếu client đã ngắt kết nối
                throw new Exception($"Không thể tắt máy {client.nameClient}: {ex.Message}");
            }
        }

        public void ChangeStateClient(Socket client, string state, string userName)
        {
            foreach (InfoClient cli in arrClient)
            {
                if (cli.client == client)
                {
                    cli.stateClient = state;
                    cli.nameCustomer = userName;
                }
            }
        }

        byte[] ConvertToByte(string message)
        {
            return Encoding.UTF8.GetBytes(message);
        }
        
        string CovertToMessege(byte[] messageBytes)
        {
            return Encoding.UTF8.GetString(messageBytes).TrimEnd('\0');
        }

        public InfoClient GetInfoClient(string nameClient, string contraint)
        {
            foreach (InfoClient infoClient in arrClient)
            {
                if (infoClient.nameClient.Equals(nameClient) && infoClient.stateClient.Equals(contraint))
                {
                    return infoClient;
                }
            }
            return null;
        }

        public bool UsingWithGuess(string nameClient)
        {
            InfoClient currentClient = GetInfoClient(nameClient, wait);
            if (currentClient == null)
                return false;
            try
            {
                currentClient.client.Send(ConvertToByte("UseClient"));
                currentClient.stateClient = USING;
                currentClient.startTime = DateTime.Now;
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool PaymentNetFee(string nameClient)
        {
            InfoClient currentClient = GetInfoClient(nameClient, USING);
            if (currentClient == null)
                return false;
            try
            {
                currentClient.client.Send(ConvertToByte("Payment"));
                currentClient.stateClient = wait;
                currentClient.startTime = new DateTime();
                return true;
            }
            catch
            {
                return false;
            }
        }
        
        // Thêm phương thức để đóng server đúng cách
        public void Dispose()
        {
            try
            {
                if (socketServer != null && socketServer.IsBound)
                {
                    // Đóng tất cả client connections
                    foreach (var client in arrClient)
                    {
                        try
                        {
                            if (client.client != null && client.client.Connected)
                            {
                                client.client.Shutdown(SocketShutdown.Both);
                                client.client.Close();
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Lỗi khi đóng client {client.nameClient}: {ex.Message}");
                        }
                    }
                    
                    // Đóng server socket
                    socketServer.Shutdown(SocketShutdown.Both);
                    socketServer.Close();
                    
                    Console.WriteLine("Server đã được đóng thành công");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi đóng server: {ex.Message}");
            }
        }
    }
}
