using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyPhongNet.DTO;
using QuanLyPhongNet.BUS;
using QuanLyPhongNet.DAO;
using System.Threading;

namespace QuanLyPhongNet
{
    public partial class HomeGUI : Form
    {
        private ServerManager serverManager;
        private NetRoomReader objReader;
        private NetRoomWriter objWriter;
        private bool isInitialized = false;

        public HomeGUI()
        {
            InitializeComponent();
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            try
            {
                // Khởi tạo các đối tượng cần thiết
                serverManager = new ServerManager(Program.DbContext);
                objReader = new NetRoomReader(Program.DbContext);
                objWriter = new NetRoomWriter(Program.DbContext);

                // Cấu hình timer
                CheckForIllegalCrossThreadCalls = false;
                timerHome.Interval = 1000;
                timerHome.Enabled = true;
                timerHome.Start();

                isInitialized = true;
            }
            catch (Exception ex)
            {
                // Ghi log lỗi nhưng không hiển thị thông báo
                Console.WriteLine($"Lỗi khởi tạo: {ex.Message}");
            }
        }

        private void HomeGUILoadEventHandler(object sender, EventArgs e)
        {
            try
            {
                this.Location = new Point(0, 0);
                
                // Tải dữ liệu vào các DataGridView
                LoadAllData();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi load form: {ex.Message}");
            }
        }
        
        private void HomeGUIFormClosingEventHandler(object sender, FormClosingEventArgs e)
        {
            try
            {
                // Dừng timer
                if (timerHome != null)
                {
                    timerHome.Stop();
                    timerHome.Enabled = false;
                }
                
                // Đóng server
                if (serverManager != null)
                {
                    serverManager.Dispose();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi đóng form: {ex.Message}");
            }
        }

        private void LoadAllData()
        {
            try
            {
                // Tải dữ liệu thức ăn
                LoadFoodData();
                
                // Tải dữ liệu nước uống
                LoadDrinkData();
                
                // Tải dữ liệu thẻ game
                LoadCardData();
                
                // Tải dữ liệu thành viên
                LoadMemberData();
                
                // Tải dữ liệu nhân viên
                LoadStaffData();
                
                // Tải dữ liệu nhóm khách hàng
                LoadClientGroupData();
                
                // Tải dữ liệu nhóm người dùng
                LoadUserGroupData();
                
                // Tải dữ liệu giá giờ
                LoadHourPriceData();
                
                // Tải dữ liệu Bills và GameSessions
                LoadBillsData();
                LoadGameSessionsData();
                
                // Tải dữ liệu máy tính (cuối cùng)
                LoadClientData();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi tải dữ liệu: {ex.Message}");
            }
        }

        private void LoadFoodData()
        {
            try
            {
                var foods = objReader.GetAllFoods();
                if (foods != null && foods.Count > 0)
                {
                    drgvFood.DataSource = foods;
                    ConfigureDataGridViewColumns(drgvFood, new string[] 
                    { 
                        "Mã Định Danh", "Tên Món Ăn", "Thuộc Loại", 
                        "Đơn Giá", "Đơn Vị Tính", "Số Lượng Tồn" 
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi tải dữ liệu thức ăn: {ex.Message}");
            }
        }

        private void LoadDrinkData()
        {
            try
            {
                var drinks = objReader.GetAllDrinks();
                if (drinks != null && drinks.Count > 0)
                {
                    drgvDrink.DataSource = drinks;
                    ConfigureDataGridViewColumns(drgvDrink, new string[] 
                    { 
                        "Mã Định Danh", "Tên Nước Uống", "Thuộc Loại", 
                        "Đơn Giá", "Đơn Vị Tính", "Số Lượng Tồn" 
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi tải dữ liệu nước uống: {ex.Message}");
            }
        }

        private void LoadCardData()
        {
            try
            {
                var cards = objReader.GetAllCards();
                if (cards != null && cards.Count > 0)
                {
                    drgvCard.DataSource = cards;
                    ConfigureDataGridViewColumns(drgvCard, new string[] 
                    { 
                        "Mã Định Danh", "Tên Thẻ Game", "Thuộc Loại", 
                        "Đơn Giá", "Đơn Vị Tính", "Số Lượng Tồn" 
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi tải dữ liệu thẻ game: {ex.Message}");
            }
        }

        private void LoadMemberData()
        {
            try
            {
                var members = objReader.GetAllMembers();
                if (members != null && members.Count > 0)
                {
                    drgvMember.DataSource = members;
                    ConfigureDataGridViewColumns(drgvMember, new string[] 
                    { 
                        "Tên Tài Khoản", "Mật Khẩu", "Thuộc Nhóm", 
                        "Thời Gian Hiện Có", "Số Tiền Hiện Có", "Trạng Thái" 
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi tải dữ liệu thành viên: {ex.Message}");
            }
        }

        private void LoadStaffData()
        {
            try
            {
                var users = objReader.GetAllUsers();
                if (users != null && users.Count > 0)
                {
                    drgvStaff.DataSource = users;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi tải dữ liệu nhân viên: {ex.Message}");
            }
        }

        private void LoadClientGroupData()
        {
            try
            {
                var groups = objReader.GetAllGroupClients();
                if (groups != null && groups.Count > 0)
                {
                    drgvClientGroup.DataSource = groups;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi tải dữ liệu nhóm khách hàng: {ex.Message}");
            }
        }

        private void LoadUserGroupData()
        {
            try
            {
                var groups = objReader.GetAllGroupUsers();
                if (groups != null && groups.Count > 0)
                {
                    drgvUserGroup.DataSource = groups;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi tải dữ liệu nhóm người dùng: {ex.Message}");
            }
        }

        private void LoadHourPriceData()
        {
            try
            {
                var hourPrices = objReader.GetAllHourPrices();
                if (hourPrices != null && hourPrices.Count > 0)
                {
                    drgvHourPrice.DataSource = hourPrices;
                    ConfigureDataGridViewColumns(drgvHourPrice, new string[] 
                    { 
                        "Mã ID", "Loại Khách", "Tổng Tiền Tối Thiểu", 
                        "Giờ Chơi Tối Thiểu", "Giá Mỗi Giờ", "Mô Tả", "Trạng Thái" 
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi tải dữ liệu giá giờ: {ex.Message}");
            }
        }

        private void LoadBillsData()
        {
            try
            {
                // Sử dụng ProcessBill thông qua NetRoomReader
                var processBill = new ProcessBill(Program.DbContext);
                var bills = processBill.LoadAllBills();

                if (bills != null && bills.Count > 0)
                {
                    // Chỉ hiển thị 50 bill gần nhất
                    var recentBills = bills.OrderByDescending(b => b.FoundedDate).Take(50).ToList();
                    
                    // Tạo dữ liệu hiển thị với thông tin chi tiết
                    var displayData = recentBills.Select(b => new
                    {
                        BillID = b.BillID,
                        UserName = b.UserName ?? "Khách vãng lai",
                        FoundedDate = b.FoundedDate.ToString("dd/MM/yyyy HH:mm"),
                        PriceTotal = b.PriceTotal.ToString("N0") + " VNĐ",
                        Status = GetBillStatusText(b.Status),
                        ClientName = GetClientName(b.ClientID),
                        PlayTime = b.PlayTimeHours.ToString("F2") + " giờ",
                        PaymentMethod = b.PaymentMethod ?? "Tiền mặt",
                        Notes = b.Notes ?? ""
                    }).ToList();

                    dataGridView3.DataSource = displayData;
                    Console.WriteLine($"Debug: Hiển thị {displayData.Count} Bills trên giao diện");
                }
                else
                {
                    // Nếu không có dữ liệu, hiển thị DataGridView rỗng
                    dataGridView3.DataSource = null;
                    Console.WriteLine("Debug: Không có Bills nào để hiển thị");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi tải dữ liệu bills: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                
                // Hiển thị DataGridView rỗng khi có lỗi
                dataGridView3.DataSource = null;
            }
        }

        private void LoadGameSessionsData()
        {
            try
            {
                // Sử dụng ProcessGameSession thông qua NetRoomReader
                var processGameSession = new ProcessGameSession(Program.DbContext);
                var sessions = processGameSession.LoadAllGameSessions();

                if (sessions != null && sessions.Count > 0)
                {
                    // Chỉ hiển thị 50 session gần nhất
                    var recentSessions = sessions.Take(50).ToList();
                    
                    // Tạo dữ liệu hiển thị với thông tin chi tiết
                    var displayData = recentSessions.Select(gs => new
                    {
                        SessionID = gs.SessionID,
                        ClientName = gs.ClientName ?? "Không xác định",
                        UserName = gs.UserName ?? "Khách vãng lai",
                        StartTime = gs.StartTime.ToString("dd/MM/yyyy HH:mm"),
                        EndTime = gs.EndTime?.ToString("dd/MM/yyyy HH:mm") ?? "Đang chơi",
                        Status = GetSessionStatusText(gs.Status),
                        TotalAmount = gs.TotalAmount.ToString("N0") + " VNĐ",
                        HourlyRate = gs.HourlyRate.ToString("N0") + " VNĐ/giờ",
                        PlayTime = CalculateSessionPlayTime(gs.StartTime, gs.EndTime),
                        Notes = gs.Notes ?? ""
                    }).ToList();

                    dataGridView2.DataSource = displayData;
                    
                    Console.WriteLine($"Debug: Hiển thị {displayData.Count} GameSessions trên giao diện");
                }
                else
                {
                    // Nếu không có dữ liệu, hiển thị DataGridView rỗng
                    dataGridView2.DataSource = null;
                    Console.WriteLine("Debug: Không có GameSessions nào để hiển thị");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi tải dữ liệu game sessions: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                
                // Hiển thị DataGridView rỗng khi có lỗi
                dataGridView2.DataSource = null;
            }
        }

        private string GetBillStatusText(string status)
        {
            switch (status?.ToUpper())
            {
                case "PENDING": return "Chờ thanh toán";
                case "PAID": return "Đã thanh toán";
                case "CANCELLED": return "Đã hủy";
                default: return status ?? "Không xác định";
            }
        }

        private string GetSessionStatusText(string status)
        {
            switch (status?.ToUpper())
            {
                case "ACTIVE": return "Đang chơi";
                case "COMPLETED": return "Hoàn thành";
                case "CANCELLED": return "Đã hủy";
                default: return status ?? "Không xác định";
            }
        }

        private string GetClientName(int? clientID)
        {
            if (clientID == null) return "Không xác định";
            
            try
            {
                var client = Program.DbContext.Clients.FirstOrDefault(c => c.ClientID == clientID);
                return client?.ClientName ?? "Không tìm thấy";
            }
            catch
            {
                return "Lỗi";
            }
        }

        private string CalculateSessionPlayTime(DateTime startTime, DateTime? endTime)
        {
            try
            {
                DateTime end = endTime ?? DateTime.Now;
                TimeSpan duration = end - startTime;
                
                if (duration.TotalHours >= 1)
                {
                    return $"{duration.TotalHours:F2} giờ";
                }
                else
                {
                    return $"{duration.TotalMinutes:F0} phút";
                }
            }
            catch
            {
                return "0 giờ";
            }
        }

        private void LoadClientData()
        {
            try
            {
                if (drgvClient == null) return;

                var clients = objReader.GetAllClient();
                if (clients != null && clients.Count > 0)
                {
                    // Tạo danh sách hiển thị với đầy đủ thông tin
                    var displayData = clients.Select(c => new
                    {
                        ClientID = c.ClientID,
                        ClientName = c.ClientName ?? "",
                        GroupClientName = c.GroupClientName ?? "Không có nhóm",
                        Status = GetClientStatus(c.ClientName), // Lấy trạng thái từ server
                        Note = c.Note ?? "Không có ghi chú",
                        CurrentSession = GetCurrentSessionInfo(c.ClientName)
                    }).ToList();

                    drgvClient.DataSource = displayData;
                    ConfigureDataGridViewColumns(drgvClient, new string[] 
                    { 
                        "ID Máy Tính", "Tên Máy Tính", "Nhóm Máy", 
                        "Trạng Thái", "Ghi Chú", "Phiên Chơi Hiện Tại" 
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi tải dữ liệu máy tính: {ex.Message}");
            }
        }

        // Phương thức mới để lấy trạng thái máy từ database (ưu tiên) hoặc server
        private string GetClientStatus(string computerName)
        {
            try
            {
                // Ưu tiên lấy từ database trước
                var dbClient = Program.DbContext.Clients.FirstOrDefault(c => c.ClientName == computerName);
                if (dbClient != null && !string.IsNullOrEmpty(dbClient.Status))
                {
                    return dbClient.Status;
                }
                
                // Nếu không có trong database, lấy từ server memory
                if (serverManager?.arrClient != null)
                {
                    var client = serverManager.arrClient.FirstOrDefault(c => c.nameClient == computerName);
                    if (client != null)
                    {
                        return client.stateClient;
                    }
                }
                return "OFFLINE";
            }
            catch
            {
                return "OFFLINE";
            }
        }

        // Phương thức mới để lấy thông tin phiên chơi hiện tại từ database (ưu tiên) hoặc server
        private string GetCurrentSessionInfo(string computerName)
        {
            try
            {
                // Ưu tiên lấy từ database trước
                var dbClient = Program.DbContext.Clients.FirstOrDefault(c => c.ClientName == computerName);
                if (dbClient != null && !string.IsNullOrEmpty(dbClient.CurrentUserName) && dbClient.Status == "USING")
                {
                    return $"Đang chơi - {dbClient.CurrentUserName}";
                }
                
                // Nếu không có trong database, lấy từ server memory
                if (serverManager?.activeSessions != null)
                {
                    var session = serverManager.activeSessions.FirstOrDefault(s => s.ClientName == computerName && s.Status == "ACTIVE");
                    if (session != null)
                    {
                        var playTime = session.CalculatePlayTime();
                        return $"Đang chơi: {playTime:F2} giờ - {session.UserName}";
                    }
                }
                return "Không có phiên chơi";
            }
            catch
            {
                return "Không có phiên chơi";
            }
        }

        private void ConfigureDataGridViewColumns(DataGridView dgv, string[] headers)
        {
            if (dgv == null || headers == null) return;

            try
            {
                for (int i = 0; i < Math.Min(headers.Length, dgv.Columns.Count); i++)
                {
                    dgv.Columns[i].HeaderText = headers[i];
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi cấu hình cột: {ex.Message}");
            }
        }

        private void TimeHomeTickEventHandler(object sender, EventArgs e)
        {
            try
            {
                if (serverManager != null && ServerManager.refreshClient != serverManager.arrClient.Count)
                {
                    ServerManager.refreshClient = serverManager.arrClient.Count;
                    LoadClientData();
                }
                
                // Refresh Bills và GameSessions mỗi 5 giây
                if (DateTime.Now.Second % 5 == 0)
                {
                    LoadBillsData();
                    LoadGameSessionsData();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi trong timer: {ex.Message}");
            }
        }

        private void LinkLabelLinkClickedEventHandler(object sender, LinkLabelLinkClickedEventArgs e)
        {
            LoginGUI frmLogin = new LoginGUI();
            this.Hide();
            frmLogin.ShowDialog();
        }

        private void PicCalculateMoneyMouseHoverEventHandler(object sender, EventArgs e)
        {
            picCalculateMoney.BorderStyle = BorderStyle.Fixed3D;
        }

        private void PicCalculateMoneyMouseLeaveEventHandler(object sender, EventArgs e)
        {
            picCalculateMoney.BorderStyle = BorderStyle.None;
        }

        private void PicOpenClientMouseHoverEventHandler(object sender, EventArgs e)
        {
            picOpenClient.BorderStyle = BorderStyle.Fixed3D;
        }

        private void PicOpenClientMouseLeaveEventHandler(object sender, EventArgs e)
        {
            picOpenClient.BorderStyle = BorderStyle.None;
        }

        // Phương thức mới để bật máy và bắt đầu phiên chơi
        private void PicOpenClientEventHandler(object sender, EventArgs e)
        {
            if (drgvClient.SelectedRows.Count < 1)
            {
                MessageBox.Show("Vui lòng chọn một máy để bật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            int index = drgvClient.SelectedRows[0].Index;
            string computerName = drgvClient.Rows[index].Cells["ClientName"].Value?.ToString();
            
            if (string.IsNullOrEmpty(computerName))
            {
                MessageBox.Show("Không thể xác định tên máy tính!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            
            try
            {
                if (serverManager?.arrClient == null)
                {
                    MessageBox.Show("Server chưa sẵn sàng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var connectedClient = serverManager.arrClient.FirstOrDefault(c => c.nameClient == computerName);
                
                if (connectedClient == null)
                {
                    MessageBox.Show($"Máy {computerName} chưa kết nối với server!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Kiểm tra trạng thái máy
                if (connectedClient.stateClient == "USING")
                {
                    MessageBox.Show($"Máy {computerName} đang được sử dụng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Hỏi tên người chơi (phải là member có trong database)
                string userName = Microsoft.VisualBasic.Interaction.InputBox(
                    $"Nhập tên người chơi máy {computerName} (phải là member có trong database):", 
                    "Bắt đầu phiên chơi", 
                    "");

                // Kiểm tra username có tồn tại trong database không
                if (!string.IsNullOrEmpty(userName))
                {
                    var member = Program.DbContext.Members.FirstOrDefault(m => m.AccountName == userName);
                    if (member == null)
                    {
                        MessageBox.Show($"Username '{userName}' không tồn tại trong database!\nVui lòng nhập username đúng hoặc để trống cho khách vãng lai.", 
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                // Bắt đầu phiên chơi
                bool success = serverManager.StartGameSession(computerName, userName);
                
                if (success)
                {
                    MessageBox.Show($"Đã bật máy {computerName} và bắt đầu phiên chơi!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadClientData();
                }
                else
                {
                    MessageBox.Show($"Không thể bật máy {computerName}!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi bật máy: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Phương thức mới để tính tiền phiên chơi
        private void PicCalculateMoneyEventhandler(object sender, EventArgs e)
        {
            if (drgvClient.SelectedRows.Count < 1)
            {
                MessageBox.Show("Vui lòng chọn một máy để tính tiền!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            int index = drgvClient.SelectedRows[0].Index;
            string computerName = drgvClient.Rows[index].Cells["ClientName"].Value?.ToString();
            
            if (string.IsNullOrEmpty(computerName))
            {
                MessageBox.Show("Không thể xác định tên máy tính!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            
            try
            {
                if (serverManager?.arrClient == null)
                {
                    MessageBox.Show("Server chưa sẵn sàng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var connectedClient = serverManager.arrClient.FirstOrDefault(c => c.nameClient == computerName);
                
                if (connectedClient == null)
                {
                    MessageBox.Show($"Máy {computerName} chưa kết nối với server!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                if (connectedClient.stateClient != "USING")
                {
                    MessageBox.Show($"Máy {computerName} không đang được sử dụng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                // Xác nhận tính tiền
                DialogResult result = MessageBox.Show(
                    $"Bạn có chắc chắn muốn tính tiền và kết thúc phiên chơi máy {computerName}?", 
                    "Xác nhận tính tiền", 
                    MessageBoxButtons.YesNo, 
                    MessageBoxIcon.Question);
                    
                if (result == DialogResult.Yes)
                {
                    // Tính tiền phiên chơi
                    decimal totalAmount = serverManager.CalculateSessionBill(computerName);
                    
                    if (totalAmount > 0)
                    {
                        txtTotalPrice.Text = totalAmount.ToString("N0") + " VNĐ";
                        MessageBox.Show($"Tổng tiền: {totalAmount:N0} VNĐ\nPhiên chơi đã được kết thúc!", "Tính tiền thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Không có phiên chơi nào để tính tiền!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    
                    LoadClientData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tính tiền: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void picOrder_MouseHover(object sender, EventArgs e)
        {
            picOrder.BorderStyle = BorderStyle.Fixed3D;
        }

        private void picOrder_MouseLeave(object sender, EventArgs e)
        {
            picOrder.BorderStyle = BorderStyle.None;
        }

        private void picOrderEventHandler(object sender, EventArgs e)
        {
            OrderServiceGUI frmOrder = new OrderServiceGUI();
            frmOrder.ShowDialog();
        }
		
        private void drgvFood_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            OrderServiceGUI frmOrder = new OrderServiceGUI();
            frmOrder.ShowDialog();
        }
		
        private void drgvCard_CellDoubleClick(object sender, EventArgs e)
        {
            OrderServiceGUI frmOrder = new OrderServiceGUI();
            frmOrder.ShowDialog();
        }
		
        private void picAddMember_Click(object sender, EventArgs e)
        {
            AddMemberGUI frmAddMember = new AddMemberGUI();
            var result = frmAddMember.ShowDialog();
            if (result == DialogResult.OK)
            {
                LoadMemberData();
            }
        }
		
        private void drgvMember_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = drgvMember.Rows[e.RowIndex];
                var memberID = Convert.ToInt32(row.Cells[0].Value);
                AddTimeMemberGUI frmAddTime = new AddTimeMemberGUI(memberID);
                var result = frmAddTime.ShowDialog();
                if (result == DialogResult.OK)
                {
                    LoadMemberData();
                }
            }
        }
		
        private void picUpdateMember_Click(object sender, EventArgs e)
        {
            if (drgvMember.SelectedRows.Count > 0)
            {
                var row = drgvMember.SelectedRows[0];
                var memberID = Convert.ToInt32(row.Cells[0].Value);
                AddTimeMemberGUI frmAddTime = new AddTimeMemberGUI(memberID);
                var result = frmAddTime.ShowDialog();
                if (result == DialogResult.OK)
                {
                    LoadMemberData();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một thành viên để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
		
        private void picAddMember_MouseHover(object sender, EventArgs e)
        {
            picAddMember.BorderStyle = BorderStyle.Fixed3D;
        }

        private void picAddMember_MouseLeave(object sender, EventArgs e)
        {
            picAddMember.BorderStyle = BorderStyle.None;
        }

        private void picUpdateMember_MouseHover(object sender, EventArgs e)
        {
            picUpdateMember.BorderStyle = BorderStyle.Fixed3D;
        }

        private void picUpdateMember_MouseLeave(object sender, EventArgs e)
        {
            picUpdateMember.BorderStyle = BorderStyle.None;
        }

        private void picDeleteMember_MouseHover(object sender, EventArgs e)
        {
            picDeleteMember.BorderStyle = BorderStyle.Fixed3D;
        }

        private void picDeleteMember_MouseLeave(object sender, EventArgs e)
        {
            picDeleteMember.BorderStyle = BorderStyle.None;
        }


        private void drgvCard_CellDoubleClick_1(object sender, DataGridViewCellEventArgs e)
        {
            OrderServiceGUI frmOrder = new OrderServiceGUI();
            frmOrder.ShowDialog();
        }

        private void drgvDrink_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            OrderServiceGUI frmOrder = new OrderServiceGUI();
            frmOrder.ShowDialog();
        }

        private void picDeletememberEventHandler(object sender, EventArgs e)
        {
            if (drgvMember.SelectedRows.Count > 0)
            {
                var row = drgvMember.SelectedRows[0];
                var memberID = Convert.ToInt32(row.Cells[0].Value);
                var memberName = row.Cells[0].Value?.ToString() ?? "";

                DialogResult result = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa thành viên '{memberName}'?", 
                    "Xác nhận xóa", 
                    MessageBoxButtons.YesNo, 
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        // Xóa thành viên
                        var netRoomWriter = new NetRoomWriter(Program.DbContext);
                        netRoomWriter.DeleteMember(memberID);
                        
                        MessageBox.Show($"Đã xóa thành viên '{memberName}' thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        // Reload dữ liệu
                        LoadMemberData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi xóa thành viên: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một thành viên để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Phương thức mới để tắt máy và kết thúc phiên chơi
        private void PicShutdownClientClickEventHandler(object sender, EventArgs e)
        {
            if (drgvClient.SelectedRows.Count < 1)
            {
                MessageBox.Show("Vui lòng chọn một máy để tắt!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            int index = drgvClient.SelectedRows[0].Index;
            string computerName = drgvClient.Rows[index].Cells["ClientName"].Value?.ToString();
            
            if (string.IsNullOrEmpty(computerName))
            {
                MessageBox.Show("Không thể xác định tên máy tính!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            
            try
            {
                if (serverManager?.arrClient == null)
                {
                    MessageBox.Show("Server chưa sẵn sàng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var connectedClient = serverManager.arrClient.FirstOrDefault(c => c.nameClient == computerName);
                
                if (connectedClient == null)
                {
                    MessageBox.Show($"Máy {computerName} chưa kết nối với server!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                DialogResult result = MessageBox.Show(
                    $"Bạn có chắc chắn muốn tắt máy {computerName}? (Phiên chơi sẽ kết thúc)", 
                    "Xác nhận tắt máy", 
                    MessageBoxButtons.YesNo, 
                    MessageBoxIcon.Question);
                    
                if (result == DialogResult.Yes)
                {
                    // Tính tiền phiên chơi trước khi tắt máy (chỉ để hiển thị)
                    decimal totalAmount = serverManager.CalculateSessionBill(computerName);
                    
                    // Tắt máy và kết thúc phiên chơi (tự động tạo Bill)
                    bool success = serverManager.EndGameSession(computerName);
                    
                    if (success && totalAmount > 0)
                    {
                        // Hiển thị thông tin bill
                        string billInfo = $"Máy: {computerName}\n" +
                                        $"Tổng tiền: {totalAmount:N0} VNĐ\n" +
                                        $"Thời gian: {DateTime.Now:dd/MM/yyyy HH:mm:ss}";
                        
                        DialogResult billResult = MessageBox.Show(
                            $"{billInfo}\n\nBạn có muốn in bill không?", 
                            "Thông tin thanh toán", 
                            MessageBoxButtons.YesNo, 
                            MessageBoxIcon.Question);
                        
                        // In bill nếu người dùng chọn
                        if (billResult == DialogResult.Yes)
                        {
                            PrintBill(computerName, totalAmount);
                        }
                        
                        // Cập nhật tổng tiền trên giao diện
                        txtTotalPrice.Text = totalAmount.ToString("N0") + " VNĐ";
                    }
                    
                    if (success)
                    {
                        // Lưu bill và nhật ký giao dịch
                        if (totalAmount > 0)
                        {
                            SaveBillAndTransactionLog(computerName, totalAmount);
                        }
                        
                        MessageBox.Show($"Đã tắt máy {computerName} và kết thúc phiên chơi!\nTổng tiền: {totalAmount:N0} VNĐ", 
                                      "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show($"Không thể tắt máy {computerName}!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    
                    LoadClientData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tắt máy: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PicShutdownClientMouseHoverEventHandler(object sender, EventArgs e)
        {
            picShutdownClient.BorderStyle = BorderStyle.Fixed3D;
        }

        private void PicShutdownClientMouseLeaveEventHandler(object sender, EventArgs e)
        {
            picShutdownClient.BorderStyle = BorderStyle.None;
        }

        private void PicAddComputerClickEventHandler(object sender, EventArgs e)
        {
            try
            {
                AddComputerGUI frmAddComputer = new AddComputerGUI();
                var result = frmAddComputer.ShowDialog();
                
                if (result == DialogResult.OK || result == DialogResult.None)
                {
                    LoadClientData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở form thêm máy tính: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PicAddComputerMouseHoverEventHandler(object sender, EventArgs e)
        {
            picAddComputer.BorderStyle = BorderStyle.Fixed3D;
        }

        private void PicAddComputerMouseLeaveEventHandler(object sender, EventArgs e)
        {
            picAddComputer.BorderStyle = BorderStyle.None;
        }

        // Phương thức public để reload dữ liệu từ bên ngoài
        public void ReloadAllData()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(ReloadAllData));
                return;
            }
            
            LoadAllData();
        }

        // Phương thức public để reload chỉ dữ liệu máy tính
        public void ReloadClientData()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(ReloadClientData));
                return;
            }
            
            LoadClientData();
        }

        // Phương thức để mở form quản lý nhóm máy
        private void OpenGroupClientManager()
        {
            try
            {
                GroupClientManageGUI2 frmGroupClient = new GroupClientManageGUI2();
                frmGroupClient.ShowDialog();
                // Reload dữ liệu sau khi đóng form
                LoadClientGroupData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở form quản lý nhóm máy: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            OptionGUI frmOption = new OptionGUI();
            this.Hide();
            frmOption.ShowDialog();
            this.Close();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            OpenGroupClientManager();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            OpenGroupClientManager();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            OpenGroupClientManager();
        }

        // Phương thức để mở form quản lý máy trạm
        private void OpenComputerManager()
        {
            try
            {
                ComputerManageGUI frmComputer = new ComputerManageGUI();
                frmComputer.ShowDialog();
                // Reload dữ liệu sau khi đóng form
                LoadClientData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở form quản lý máy trạm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void picManageComputer_Click(object sender, EventArgs e)
        {
            OpenComputerManager();
        }

        private void picManageComputer_MouseHover(object sender, EventArgs e)
        {
            picManageComputer.BorderStyle = BorderStyle.Fixed3D;
        }

        private void picManageComputer_MouseLeave(object sender, EventArgs e)
        {
            picManageComputer.BorderStyle = BorderStyle.None;
        }


        // Phương thức để mở form quản lý nhóm người dùng
        private void OpenGroupUserManager()
        {
            try
            {
                GroupUserManageGUI2 frmGroupUser = new GroupUserManageGUI2();
                frmGroupUser.ShowDialog();
                // Reload dữ liệu sau khi đóng form
                LoadUserGroupData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở form quản lý nhóm người dùng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Phương thức để mở form quản lý giá giờ
        private void OpenHourPriceManager()
        {
            try
            {
                HourPriceManageGUI frmHourPrice = new HourPriceManageGUI();
                frmHourPrice.ShowDialog();
                // Reload dữ liệu sau khi đóng form
                LoadAllData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở form quản lý giá giờ: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Event handlers cho các nút trong tab Nhóm Người Sử Dụng
        private void pictureBox14_Click(object sender, EventArgs e)
        {
            OpenGroupUserManager();
        }

        private void pictureBox13_Click(object sender, EventArgs e)
        {
            OpenGroupUserManager();
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            OpenGroupUserManager();
        }

        // Event handler để mở form quản lý giá giờ
        // Note: Cần thêm control picHourPrice vào Designer để sử dụng event handlers này

        // Phương thức để mở form báo cáo
        private void OpenReportManager()
        {
            try
            {
                ReportGUI frmReport = new ReportGUI();
                frmReport.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở form báo cáo: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Phương thức chuyển đổi string thành byte array
        private byte[] ConvertToByte(string message)
        {
            return Encoding.UTF8.GetBytes(message);
        }

        // Phương thức in bill
        private void PrintBill(string computerName, decimal totalAmount)
        {
            try
            {
                PrintDialog printDialog = new PrintDialog();
                PrintDocument printDocument = new PrintDocument();
                
                printDocument.PrintPage += (sender, e) =>
                {
                    // Font cho bill
                    Font titleFont = new Font("Arial", 16, FontStyle.Bold);
                    Font headerFont = new Font("Arial", 12, FontStyle.Bold);
                    Font dataFont = new Font("Arial", 10);
                    
                    float yPosition = 50;
                    float leftMargin = 50;
                    
                    // Tiêu đề
                    e.Graphics.DrawString("HÓA ĐƠN THANH TOÁN", titleFont, Brushes.Black, leftMargin, yPosition);
                    yPosition += 40;
                    
                    // Thông tin bill
                    e.Graphics.DrawString($"Máy tính: {computerName}", dataFont, Brushes.Black, leftMargin, yPosition);
                    yPosition += 25;
                    e.Graphics.DrawString($"Thời gian: {DateTime.Now:dd/MM/yyyy HH:mm:ss}", dataFont, Brushes.Black, leftMargin, yPosition);
                    yPosition += 25;
                    e.Graphics.DrawString($"Tổng tiền: {totalAmount:N0} VNĐ", headerFont, Brushes.Black, leftMargin, yPosition);
                    yPosition += 40;
                    
                    // Chân trang
                    e.Graphics.DrawString("Cảm ơn quý khách!", dataFont, Brushes.Black, leftMargin, yPosition);
                };
                
                if (printDialog.ShowDialog() == DialogResult.OK)
                {
                    printDocument.Print();
                    MessageBox.Show("Bill đã được in thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi in bill: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Phương thức lưu bill và nhật ký giao dịch
        private void SaveBillAndTransactionLog(string computerName, decimal totalAmount)
        {
            try
            {
                // Lưu bill vào database
                var bill = new Bill(
                    "Staff", // Tên user hiện tại
                    DateTime.Now,
                    totalAmount,
                    GetClientID(computerName),
                    "PAID"
                );
                
                // Lấy thông tin phiên chơi để lưu vào bill
                var session = serverManager.activeSessions.FirstOrDefault(s => s.ClientName == computerName);
                if (session != null)
                {
                    bill.StartTime = session.StartTime;
                    bill.EndTime = session.EndTime;
                    bill.PlayTimeHours = session.CalculatePlayTime();
                    bill.HourlyRate = session.HourlyRate;
                    bill.ServiceTotal = session.CalculateServiceFee();
                }
                
                // Lưu bill
                SaveBill(bill);
                
                // Lưu nhật ký giao dịch
                SaveTransactionLog(computerName, totalAmount, "PAYMENT");
                
                MessageBox.Show("Bill và nhật ký giao dịch đã được lưu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lưu bill: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Phương thức lưu bill vào database
        private void SaveBill(Bill bill)
        {
            try
            {
                Program.DbContext.Bills.Add(bill);
                Program.DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception($"Không thể lưu bill: {ex.Message}");
            }
        }

        // Phương thức lưu nhật ký giao dịch
        private void SaveTransactionLog(string computerName, decimal amount, string transactionType)
        {
            try
            {
                // Tạo nhật ký giao dịch (có thể tạo bảng TransactionLog nếu cần)
                string logMessage = $"{DateTime.Now:dd/MM/yyyy HH:mm:ss} - {transactionType} - Máy: {computerName} - Số tiền: {amount:N0} VNĐ";
                
                // Ghi vào file log hoặc database
                string logPath = Path.Combine(Application.StartupPath, "TransactionLog.txt");
                File.AppendAllText(logPath, logMessage + Environment.NewLine);
            }
            catch (Exception ex)
            {
                throw new Exception($"Không thể lưu nhật ký: {ex.Message}");
            }
        }

        // Phương thức lấy ClientID từ tên máy
        private int? GetClientID(string computerName)
        {
            try
            {
                var client = Program.DbContext.Clients.FirstOrDefault(c => c.ClientName == computerName);
                return client?.ClientID;
            }
            catch
            {
                return null;
            }
        }

        // Event handler cho button Xem Bills
        private void BtnViewBills_Click(object sender, EventArgs e)
        {
            try
            {
                LogViewerGUI logViewer = new LogViewerGUI("BILLS");
                logViewer.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở nhật ký giao dịch: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Event handler cho button Xem Game Sessions
        private void BtnViewGameSessions_Click(object sender, EventArgs e)
        {
            try
            {
                LogViewerGUI logViewer = new LogViewerGUI("GAMESESSIONS");
                logViewer.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở nhật ký hệ thống: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Event handler cho việc chuyển tab
        private void TabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                TabControl tabControl = sender as TabControl;
                if (tabControl == null) return;

                // Kiểm tra tab hiện tại và load dữ liệu tương ứng
                switch (tabControl.SelectedIndex)
                {
                    case 2: // tabSystemDiary - Nhật Ký Hệ Thống
                        LoadGameSessionsData();
                        break;
                    case 3: // tabTransactionDiary - Nhật Ký Giao Dịch
                        LoadBillsData();
                        break;
                    case 7: // tabHourPrice - Quản Lý Giá Giờ
                        LoadHourPriceData();
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi chuyển tab: {ex.Message}");
            }
        }

        // Event handlers cho tab HourPrice
        private void picAddHourPrice_Click(object sender, EventArgs e)
        {
            try
            {
                HourPriceManageGUI frmHourPrice = new HourPriceManageGUI();
                var result = frmHourPrice.ShowDialog();
                if (result == DialogResult.OK)
                {
                    LoadHourPriceData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở form quản lý giá giờ: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void picUpdateHourPrice_Click(object sender, EventArgs e)
        {
            try
            {
                HourPriceManageGUI frmHourPrice = new HourPriceManageGUI();
                var result = frmHourPrice.ShowDialog();
                if (result == DialogResult.OK)
                {
                    LoadHourPriceData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở form quản lý giá giờ: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void picDeleteHourPrice_Click(object sender, EventArgs e)
        {
            try
            {
                HourPriceManageGUI frmHourPrice = new HourPriceManageGUI();
                var result = frmHourPrice.ShowDialog();
                if (result == DialogResult.OK)
                {
                    LoadHourPriceData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở form quản lý giá giờ: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void picManageHourPrice_Click(object sender, EventArgs e)
        {
            try
            {
                HourPriceManageGUI frmHourPrice = new HourPriceManageGUI();
                var result = frmHourPrice.ShowDialog();
                if (result == DialogResult.OK)
                {
                    LoadHourPriceData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở form quản lý giá giờ: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void drgvHourPrice_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                HourPriceManageGUI frmHourPrice = new HourPriceManageGUI();
                var result = frmHourPrice.ShowDialog();
                if (result == DialogResult.OK)
                {
                    LoadHourPriceData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở form quản lý giá giờ: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Mouse hover events cho tab HourPrice
        private void picAddHourPrice_MouseHover(object sender, EventArgs e)
        {
            picAddHourPrice.BorderStyle = BorderStyle.Fixed3D;
        }

        private void picAddHourPrice_MouseLeave(object sender, EventArgs e)
        {
            picAddHourPrice.BorderStyle = BorderStyle.None;
        }

        private void picUpdateHourPrice_MouseHover(object sender, EventArgs e)
        {
            picUpdateHourPrice.BorderStyle = BorderStyle.Fixed3D;
        }

        private void picUpdateHourPrice_MouseLeave(object sender, EventArgs e)
        {
            picUpdateHourPrice.BorderStyle = BorderStyle.None;
        }

        private void picDeleteHourPrice_MouseHover(object sender, EventArgs e)
        {
            picDeleteHourPrice.BorderStyle = BorderStyle.Fixed3D;
        }

        private void picDeleteHourPrice_MouseLeave(object sender, EventArgs e)
        {
            picDeleteHourPrice.BorderStyle = BorderStyle.None;
        }

        private void picManageHourPrice_MouseHover(object sender, EventArgs e)
        {
            picManageHourPrice.BorderStyle = BorderStyle.Fixed3D;
        }

        private void picManageHourPrice_MouseLeave(object sender, EventArgs e)
        {
            picManageHourPrice.BorderStyle = BorderStyle.None;
        }
    }
}

