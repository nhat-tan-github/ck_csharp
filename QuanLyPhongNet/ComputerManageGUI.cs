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

namespace QuanLyPhongNet
{
    public partial class ComputerManageGUI : Form
    {
        private ProcessClient processClient;
        private ProcessGroupClient processGroupClient;
        private QuanLyPhongNetDbContext dbContext;
        private bool isEditMode = false;
        private int currentComputerID = 0;

        public ComputerManageGUI()
        {
            InitializeComponent();
        }

        private void ComputerManageGUI_Load(object sender, EventArgs e)
        {
            try
            {
                this.Location = new Point(0, 0);
                dbContext = Program.DbContext;
                processClient = new ProcessClient(dbContext);
                processGroupClient = new ProcessGroupClient(dbContext);
                LoadComputers();
                LoadGroupClients();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi khởi tạo form: {ex.Message}\n\nChi tiết: {ex.StackTrace}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadComputers()
        {
            try
            {
                var computers = processClient.LoadAllClients();
                dgvComputers.DataSource = computers;
                
                if (dgvComputers.Columns.Count > 0)
                {
                    dgvComputers.Columns[0].HeaderText = "ID";
                    dgvComputers.Columns[1].HeaderText = "Tên Máy";
                    dgvComputers.Columns[2].HeaderText = "Nhóm Máy";
                    dgvComputers.Columns[3].HeaderText = "Trạng Thái";
                    dgvComputers.Columns[4].HeaderText = "Ghi Chú";
                    dgvComputers.Columns[5].HeaderText = "Thời Gian Bắt Đầu";
                    dgvComputers.Columns[6].HeaderText = "Thời Gian Kết Thúc";
                    dgvComputers.Columns[7].HeaderText = "Tổng Thời Gian";
                    dgvComputers.Columns[8].HeaderText = "Phiên Hiện Tại";
                    dgvComputers.Columns[9].HeaderText = "Người Dùng Hiện Tại";
                }
                
                this.Text = $"Quản Lý Máy Trạm - {computers.Count} máy";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách máy: {ex.Message}\n\nChi tiết: {ex.StackTrace}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidateInput())
                {
                    AddComputer();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm máy: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvComputers.SelectedRows.Count > 0)
                {
                    if (ValidateInput())
                    {
                        UpdateComputer();
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn một máy để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi sửa máy: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvComputers.SelectedRows.Count > 0)
                {
                    var row = dgvComputers.SelectedRows[0];
                    int computerID = Convert.ToInt32(row.Cells[0].Value);
                    string computerName = row.Cells[1].Value?.ToString() ?? "";

                    DialogResult result = MessageBox.Show(
                        $"Bạn có chắc chắn muốn xóa máy '{computerName}'?",
                        "Xác nhận xóa",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        processClient.DeleteClient(computerID);
                        MessageBox.Show($"Đã xóa máy '{computerName}' thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadComputers();
                        ClearForm();
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn một máy để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xóa máy: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void picSearch_Click(object sender, EventArgs e)
        {
            SearchComputers();
        }


        private void dgvComputers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvComputers.Rows[e.RowIndex];
                currentComputerID = Convert.ToInt32(row.Cells[0].Value);
                txtComputerName.Text = row.Cells[1].Value?.ToString() ?? "";
                txtNote.Text = row.Cells[4].Value?.ToString() ?? "";
                
                // Tìm nhóm máy tương ứng
                string groupName = row.Cells[2].Value?.ToString() ?? "";
                for (int i = 0; i < cboGroupClient.Items.Count; i++)
                {
                    if (cboGroupClient.Items[i].ToString() == groupName)
                    {
                        cboGroupClient.SelectedIndex = i;
                        break;
                    }
                }
                
                isEditMode = true;
                this.Text = $"Quản Lý Máy Trạm - Chỉnh sửa: {txtComputerName.Text}";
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

            if (cboGroupClient.SelectedIndex <= 0)
            {
                MessageBox.Show("Vui lòng chọn nhóm máy!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboGroupClient.Focus();
                return false;
            }

            return true;
        }

        private void AddComputer()
        {
            try
            {
                string computerName = txtComputerName.Text.Trim();
                string groupName = cboGroupClient.SelectedItem.ToString();
                string note = txtNote.Text.Trim();

                // Kiểm tra máy đã tồn tại chưa
                var existingComputers = processClient.LoadAllClients();
                if (existingComputers.Any(c => c.ClientName == computerName))
                {
                    MessageBox.Show($"Máy '{computerName}' đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                processClient.InsertClient(computerName, groupName, "OFFLINE", note);
                MessageBox.Show($"Đã thêm máy '{computerName}' thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                LoadComputers();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm máy: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateComputer()
        {
            try
            {
                string computerName = txtComputerName.Text.Trim();
                string groupName = cboGroupClient.SelectedItem.ToString();
                string note = txtNote.Text.Trim();

                processClient.UpdateClient(currentComputerID, computerName, groupName, "OFFLINE", note);
                MessageBox.Show($"Đã cập nhật máy '{computerName}' thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                LoadComputers();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật máy: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            txtComputerName.Text = "";
            txtNote.Text = "";
            cboGroupClient.SelectedIndex = 0;
            currentComputerID = 0;
            isEditMode = false;
            this.Text = "Quản Lý Máy Trạm";
        }

        private void SearchComputers()
        {
            try
            {
                string searchText = txtSearch.Text.Trim();
                if (string.IsNullOrEmpty(searchText))
                {
                    LoadComputers();
                    return;
                }

                var allComputers = processClient.LoadAllClients();
                var filteredComputers = allComputers.Where(c => 
                    c.ClientName.ToLower().Contains(searchText.ToLower()) ||
                    c.Note.ToLower().Contains(searchText.ToLower()) ||
                    c.GroupClientName.ToLower().Contains(searchText.ToLower())
                ).ToList();

                dgvComputers.DataSource = filteredComputers;
                
                if (dgvComputers.Columns.Count > 0)
                {
                    dgvComputers.Columns[0].HeaderText = "ID";
                    dgvComputers.Columns[1].HeaderText = "Tên Máy";
                    dgvComputers.Columns[2].HeaderText = "Nhóm Máy";
                    dgvComputers.Columns[3].HeaderText = "Trạng Thái";
                    dgvComputers.Columns[4].HeaderText = "Ghi Chú";
                    dgvComputers.Columns[5].HeaderText = "Thời Gian Bắt Đầu";
                    dgvComputers.Columns[6].HeaderText = "Tổng Thời Gian";
                    dgvComputers.Columns[7].HeaderText = "Phiên Hiện Tại";
                    dgvComputers.Columns[8].HeaderText = "Người Dùng Hiện Tại";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tìm kiếm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void picSearch_MouseHover(object sender, EventArgs e)
        {
            picSearch.BorderStyle = BorderStyle.Fixed3D;
        }

        private void picSearch_MouseLeave(object sender, EventArgs e)
        {
            picSearch.BorderStyle = BorderStyle.None;
        }

    }
}