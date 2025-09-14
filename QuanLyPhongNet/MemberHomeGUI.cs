using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyPhongNet.DTO;
using QuanLyPhongNet.BUS;
using QuanLyPhongNet.DAO;

namespace QuanLyPhongNet
{
    public partial class MemberHomeGUI : Form
    {
        private Member currentMember;
        private ServerManager serverManager;
        private NetRoomReader objReader;
        private NetRoomWriter objWriter;
        private ProcessClient processClient;
        private bool useDatabaseData = true; // Flag để chuyển đổi giữa data real-time và database
        private bool isLoadingData = false; // Flag để tránh gọi LoadClientData đồng thời

        public MemberHomeGUI(Member member)
        {
            InitializeComponent();
            currentMember = member;
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            try
            {
                objReader = new NetRoomReader(Program.DbContext);
                objWriter = new NetRoomWriter(Program.DbContext);
                serverManager = new ServerManager(Program.DbContext);
                processClient = new ProcessClient(Program.DbContext);
                
                // Hiển thị thông tin member
                lblMemberInfo.Text = $"Xin chào: {currentMember.AccountName} (ID: {currentMember.MemberID})";
                
                // Load danh sách máy tính
                LoadClientData();
                
                // Timer để cập nhật dữ liệu
                timerMember.Interval = 1000;
                timerMember.Tick += TimerMember_Tick;
                timerMember.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khởi tạo: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TimerMember_Tick(object sender, EventArgs e)
        {
            if (!isLoadingData)
            {
                LoadClientData();
            }
        }

        private void LoadClientData()
        {
            if (isLoadingData) return; // Tránh gọi đồng thời
            
            isLoadingData = true;
            try
            {
                // Lưu lại selection hiện tại
                string selectedComputerName = "";
                if (drgvClient.SelectedRows.Count > 0)
                {
                    selectedComputerName = drgvClient.SelectedRows[0].Cells[0].Value?.ToString() ?? "";
                }
                
                drgvClient.Rows.Clear();
                
                if (useDatabaseData)
                {
                    // Load data từ database
                    var computers = processClient.LoadAllClients();
                    
                    foreach (var computer in computers)
                    {
                        string status = computer.Status ?? "OFFLINE";
                        string currentSession = "Không có phiên chơi";
                        
                        // Kiểm tra phiên chơi hiện tại từ database
                        if (!string.IsNullOrEmpty(computer.CurrentUserName))
                        {
                            currentSession = $"Đang chơi - {computer.CurrentUserName}";
                        }

                        drgvClient.Rows.Add(
                            computer.ClientName ?? "",
                            computer.GroupClientName ?? "Standard",
                            status,
                            computer.Note ?? "",
                            currentSession
                        );
                    }
                }
                else
                {
                    // Load data từ serverManager (real-time)
                    if (serverManager?.arrClient == null) return;
                    
                    foreach (var client in serverManager.arrClient)
                    {
                        string status = client.stateClient;
                        string currentSession = "Không có phiên chơi";
                        
                        // Kiểm tra phiên chơi hiện tại
                        var session = serverManager.activeSessions.FirstOrDefault(s => s.ClientName == client.nameClient);
                        if (session != null)
                        {
                            currentSession = $"Đang chơi - {session.UserName}";
                        }

                        drgvClient.Rows.Add(
                            client.nameClient,
                            "Standard", // Nhóm máy mặc định
                            status,
                            "", // Ghi chú
                            currentSession
                        );
                    }
                }
                
                // Khôi phục selection nếu có thể
                if (!string.IsNullOrEmpty(selectedComputerName))
                {
                    for (int i = 0; i < drgvClient.Rows.Count; i++)
                    {
                        if (drgvClient.Rows[i].Cells[0].Value?.ToString() == selectedComputerName)
                        {
                            drgvClient.Rows[i].Selected = true;
                            break;
                        }
                    }
                }
                else if (drgvClient.Rows.Count > 0)
                {
                    // Nếu không có selection cũ, chọn row đầu tiên
                    drgvClient.Rows[0].Selected = true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi load dữ liệu: {ex.Message}");
                MessageBox.Show($"Lỗi khi load dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                isLoadingData = false;
            }
        }

        // Sự kiện mở máy
        private void BtnOpenComputer_Click(object sender, EventArgs e)
        {
            if (drgvClient.SelectedRows.Count < 1)
            {
                MessageBox.Show("Vui lòng chọn một máy để bật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            int index = drgvClient.SelectedRows[0].Index;
            string computerName = drgvClient.Rows[index].Cells[0].Value?.ToString();
            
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

                if (connectedClient.stateClient == "USING")
                {
                    MessageBox.Show($"Máy {computerName} đang được sử dụng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Bắt đầu phiên chơi với tên member
                bool success = serverManager.StartGameSession(computerName, currentMember.AccountName);
                
                if (success)
                {
                    MessageBox.Show($"Đã bật máy {computerName}!\nChúc bạn chơi game vui vẻ!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        // Sự kiện tắt máy
        private void BtnShutdownComputer_Click(object sender, EventArgs e)
        {
            if (drgvClient.SelectedRows.Count < 1)
            {
                MessageBox.Show("Vui lòng chọn một máy để tắt!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            int index = drgvClient.SelectedRows[0].Index;
            string computerName = drgvClient.Rows[index].Cells[0].Value?.ToString();
            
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
                    $"Bạn có chắc chắn muốn tắt máy {computerName}?", 
                    "Xác nhận tắt máy", 
                    MessageBoxButtons.YesNo, 
                    MessageBoxIcon.Question);
                    
                if (result == DialogResult.Yes)
                {
                    // Tính tiền phiên chơi trước khi tắt máy (chỉ để hiển thị)
                    decimal totalAmount = serverManager.CalculateSessionBill(computerName);
                    
                    // Tắt máy và kết thúc phiên chơi (tự động tạo Bill)
                    bool success = serverManager.EndGameSession(computerName);
                    
                    if (success)
                    {
                        string message = $"Đã tắt máy {computerName} và kết thúc phiên chơi!";
                        if (totalAmount > 0)
                        {
                            message += $"\nTổng tiền: {totalAmount:N0} VNĐ";
                            message += $"\nBill đã được tạo và lưu vào database.";
                        }
                        
                        MessageBox.Show(message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        // Sự kiện gọi dịch vụ (đồ ăn/nước uống/thẻ)
        private void BtnOrderService_Click(object sender, EventArgs e)
        {
            try
            {
                // Lấy ClientID nếu đang chơi trên máy nào đó
                int? clientID = null;
                if (serverManager?.activeSessions != null)
                {
                    var activeSession = serverManager.activeSessions.FirstOrDefault(s => s.UserName == currentMember.AccountName && s.Status == "ACTIVE");
                    if (activeSession != null)
                    {
                        clientID = activeSession.ClientID;
                    }
                }

                OrderServiceGUI frmOrder = new OrderServiceGUI(currentMember.AccountName, clientID);
                frmOrder.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở form đặt hàng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Sự kiện đăng xuất
        private void BtnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất?", 
                "Xác nhận đăng xuất", 
                MessageBoxButtons.YesNo, 
                MessageBoxIcon.Question);
                
            if (result == DialogResult.Yes)
            {
                // Dừng timer
                timerMember.Stop();
                
                // Quay về LoginGUI
                LoginGUI frmLogin = new LoginGUI();
                this.Hide();
                frmLogin.ShowDialog();
                this.Close();
            }
        }

        private void MemberHomeGUI_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Dừng timer khi đóng form
            if (timerMember != null)
            {
                timerMember.Stop();
            }
        }

        // Method test để load data từ database
        private void TestLoadDataFromDatabase()
        {
            try
            {
                var computers = processClient.LoadAllClients();
                
                // Debug: Hiển thị thông tin chi tiết về data
                string debugInfo = $"Đã load {computers.Count} máy tính từ database:\n\n";
                foreach (var computer in computers.Take(10)) // Hiển thị 10 máy đầu tiên
                {
                    debugInfo += $"ID: {computer.ClientID}\n";
                    debugInfo += $"Tên: {computer.ClientName}\n";
                    debugInfo += $"Nhóm: {computer.GroupClientName}\n";
                    debugInfo += $"Trạng thái: {computer.Status}\n";
                    debugInfo += $"Ghi chú: {computer.Note}\n";
                    debugInfo += $"Thời gian bắt đầu: {computer.LastStartTime}\n";
                    debugInfo += $"Thời gian kết thúc: {computer.LastEndTime}\n";
                    debugInfo += $"Tổng thời gian: {computer.TotalPlayTime}\n";
                    debugInfo += $"Phiên hiện tại: {computer.CurrentSessionTime}\n";
                    debugInfo += $"Người dùng hiện tại: {computer.CurrentUserName}\n";
                    debugInfo += "---\n";
                }
                
                // Hiển thị thông báo với thông tin debug
                MessageBox.Show(debugInfo, "Thông tin Data từ Database", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi test load data: {ex.Message}\n\nChi tiết: {ex.StackTrace}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Event handler cho button đặt dịch vụ
        private void BtnTestData_Click(object sender, EventArgs e)
        {
            OpenOrderServiceForm();
        }

        // Mở form đặt dịch vụ
        private void OpenOrderServiceForm()
        {
            try
            {
                var orderForm = new MemberOrderServiceGUI(currentMember);
                orderForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở form đặt dịch vụ: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Event handler cho button toggle data
        private void BtnToggleData_Click(object sender, EventArgs e)
        {
            useDatabaseData = !useDatabaseData;
            
            if (useDatabaseData)
            {
                btnToggleData.Text = "🔄 Database";
                btnToggleData.BackColor = Color.FromArgb(99, 102, 241); // Xanh dương
            }
            else
            {
                btnToggleData.Text = "⚡ Real-time";
                btnToggleData.BackColor = Color.FromArgb(34, 197, 94); // Xanh lá
            }
            
            LoadClientData();
            
            string mode = useDatabaseData ? "Database" : "Real-time";
            MessageBox.Show($"Đã chuyển sang chế độ: {mode}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
