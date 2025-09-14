using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyPhongNet.DAO;
using QuanLyPhongNet.DTO;
using QuanLyPhongNet.Common;
using Microsoft.VisualBasic;

namespace QuanLyPhongNet
{
    public partial class AddComputerGUI : Form
    {
        private ProcessClient processClient;
        private ProcessGroupClient processGroupClient;
        private QuanLyPhongNetDbContext dbContext;

        public AddComputerGUI()
        {
            InitializeComponent();
            dbContext = Program.DbContext;
            processClient = new ProcessClient(dbContext);
            processGroupClient = new ProcessGroupClient(dbContext);
            LoadGroupClients();
        }

        private void LoadGroupClients()
        {
            try
            {
                var groups = processGroupClient.LoadAllGroupClients();
                cboGroupClient.Items.Clear();
                cboGroupClient.Items.Add("-- Chọn nhóm --");
                foreach (var group in groups)
                {
                    cboGroupClient.Items.Add(group.GroupClientName);
                }
                cboGroupClient.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách nhóm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddComputerGUILoadEventHandler(object sender, EventArgs e)
        {
            this.Location = new Point(400, 200);
            txtComputerName.Focus();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                try
                {
                    string computerName = txtComputerName.Text.Trim();
                    string groupName = cboGroupClient.SelectedItem.ToString();
                    string status = "Available"; // Trạng thái mặc định

                    // Kiểm tra xem máy tính đã tồn tại chưa
                    var existingClient = dbContext.Clients.FirstOrDefault(c => c.ClientName == computerName);
                    if (existingClient != null)
                    {
                        MessageBox.Show($"Máy tính '{computerName}' đã tồn tại trong hệ thống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Thêm máy tính mới
                    processClient.InsertClient(computerName, groupName, status, "");

                    // Thêm vào ServerManager nếu cần
                    AddToServerManager(computerName);

                    MessageBox.Show($"Đã thêm máy tính '{computerName}' thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    // Đóng form và trả về OK
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi thêm máy tính: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void AddToServerManager(string computerName)
        {
            try
            {
                // Tạo một InfoClient mới và thêm vào ServerManager
                // Lưu ý: Điều này chỉ thêm vào danh sách local, không kết nối thực tế
                var homeGUI = Application.OpenForms.OfType<HomeGUI>().FirstOrDefault();
                if (homeGUI != null)
                {
                    // Có thể cần thêm phương thức public trong HomeGUI để thêm client
                    // homeGUI.AddComputerToServerManager(computerName);
                }
            }
            catch (Exception ex)
            {
                // Không cần hiển thị lỗi này vì máy tính đã được thêm vào database
                Console.WriteLine($"Không thể thêm vào ServerManager: {ex.Message}");
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtComputerName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên máy tính!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtComputerName.Focus();
                return false;
            }

            if (cboGroupClient.SelectedIndex == 0)
            {
                MessageBox.Show("Vui lòng chọn nhóm máy tính!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboGroupClient.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                txtDescription.Text = "Máy tính được thêm bởi admin";
            }

            return true;
        }

        private void ResetForm()
        {
            txtComputerName.Text = "";
            txtDescription.Text = "";
            cboGroupClient.SelectedIndex = 0;
            txtComputerName.Focus();
        }

        private void btnAddGroup_Click(object sender, EventArgs e)
        {
            string groupName = Microsoft.VisualBasic.Interaction.InputBox(
                "Nhập tên nhóm máy tính mới:", 
                "Thêm nhóm mới", 
                "");

            if (!string.IsNullOrWhiteSpace(groupName))
            {
                try
                {
                    // Kiểm tra nhóm đã tồn tại chưa
                    var existingGroup = dbContext.GroupClients.FirstOrDefault(g => g.GroupClientName == groupName);
                    if (existingGroup != null)
                    {
                        MessageBox.Show($"Nhóm '{groupName}' đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Thêm nhóm mới
                    processGroupClient.InsertGroupClient(groupName, "Nhóm máy tính mới");
                    
                    // Reload danh sách nhóm
                    LoadGroupClients();
                    
                    // Chọn nhóm vừa thêm
                    cboGroupClient.SelectedItem = groupName;
                    
                    MessageBox.Show($"Đã thêm nhóm '{groupName}' thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi thêm nhóm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
