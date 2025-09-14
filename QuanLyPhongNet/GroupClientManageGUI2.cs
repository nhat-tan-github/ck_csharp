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
    public partial class GroupClientManageGUI2 : Form
    {
        private ProcessGroupClient processGroupClient;
        private QuanLyPhongNetDbContext dbContext;
        private bool isEditMode = false;
        private int currentGroupID = 0;

        public GroupClientManageGUI2()
        {
            try
            {
                InitializeComponent();
                dbContext = Program.DbContext;
                processGroupClient = new ProcessGroupClient(dbContext);
                LoadGroupClients();
                
                // Form đã được khởi tạo thành công
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi khởi tạo form: {ex.Message}\n\nChi tiết: {ex.StackTrace}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GroupClientManageGUI2_Load(object sender, EventArgs e)
        {
            this.Location = new Point(0, 0);
            LoadGroupClients();
        }

        private void LoadGroupClients()
        {
            try
            {
                var groups = processGroupClient.LoadAllGroupClients();
                dgvGroupClients.DataSource = groups;
                
                if (dgvGroupClients.Columns.Count > 0)
                {
                    dgvGroupClients.Columns[0].HeaderText = "ID";
                    dgvGroupClients.Columns[1].HeaderText = "Tên Nhóm";
                    dgvGroupClients.Columns[2].HeaderText = "Mô Tả";
                }
                
                // Debug: Hiển thị số lượng nhóm
                this.Text = $"Quản Lý Nhóm Máy - {groups.Count} nhóm";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách nhóm: {ex.Message}\n\nChi tiết: {ex.StackTrace}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                AddGroupClientGUI frmAddGroupClient = new AddGroupClientGUI();
                var result = frmAddGroupClient.ShowDialog();
                if (result == DialogResult.OK)
                {
                    LoadGroupClients();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở form thêm nhóm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvGroupClients.SelectedRows.Count > 0)
            {
                try
                {
                    var row = dgvGroupClients.SelectedRows[0];
                    int groupID = Convert.ToInt32(row.Cells[0].Value);
                    
                    AddGroupClientGUI frmEditGroupClient = new AddGroupClientGUI(groupID);
                    var result = frmEditGroupClient.ShowDialog();
                    if (result == DialogResult.OK)
                    {
                        LoadGroupClients();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi mở form sửa nhóm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một nhóm để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvGroupClients.SelectedRows.Count > 0)
            {
                try
                {
                    var row = dgvGroupClients.SelectedRows[0];
                    int groupID = Convert.ToInt32(row.Cells[0].Value);
                    string groupName = row.Cells[1].Value?.ToString() ?? "";

                    DialogResult result = MessageBox.Show(
                        $"Bạn có chắc chắn muốn xóa nhóm '{groupName}'?",
                        "Xác nhận xóa",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        processGroupClient.DeleteGroupClient(groupID);
                        MessageBox.Show($"Đã xóa nhóm '{groupName}' thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadGroupClients();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi xóa nhóm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một nhóm để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                try
                {
                    if (isEditMode)
                    {
                        UpdateGroupClient();
                    }
                    else
                    {
                        AddGroupClient();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi lưu dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtGroupName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên nhóm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGroupName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                txtDescription.Text = "Không có mô tả";
            }

            return true;
        }

        private void AddGroupClient()
        {
            try
            {
                string groupName = txtGroupName.Text.Trim();
                string description = txtDescription.Text.Trim();

                // Kiểm tra nhóm đã tồn tại chưa
                var existingGroups = processGroupClient.LoadAllGroupClients();
                if (existingGroups.Any(g => g.GroupClientName == groupName))
                {
                    MessageBox.Show($"Nhóm '{groupName}' đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                processGroupClient.InsertGroupClient(groupName, description);
                MessageBox.Show($"Đã thêm nhóm '{groupName}' thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                LoadGroupClients();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm nhóm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateGroupClient()
        {
            try
            {
                string groupName = txtGroupName.Text.Trim();
                string description = txtDescription.Text.Trim();

                processGroupClient.UpdateGroupClient(currentGroupID, groupName, description);
                MessageBox.Show($"Đã cập nhật nhóm '{groupName}' thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                LoadGroupClients();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật nhóm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            txtGroupName.Text = "";
            txtDescription.Text = "";
            currentGroupID = 0;
            isEditMode = false;
            this.Text = "Quản Lý Nhóm Máy";
        }

        private void dgvGroupClients_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnUpdate_Click(sender, e);
            }
        }

        private void dgvGroupClients_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvGroupClients.Rows[e.RowIndex];
                txtGroupName.Text = row.Cells[1].Value?.ToString() ?? "";
                txtDescription.Text = row.Cells[2].Value?.ToString() ?? "";
            }
        }

        private void picAdd_Click(object sender, EventArgs e)
        {
            btnAdd_Click(sender, e);
        }

        private void picUpdate_Click(object sender, EventArgs e)
        {
            btnUpdate_Click(sender, e);
        }

        private void picDelete_Click(object sender, EventArgs e)
        {
            btnDelete_Click(sender, e);
        }

        private void picExit_Click(object sender, EventArgs e)
        {
            btnExit_Click(sender, e);
        }

        private void picSearch_Click(object sender, EventArgs e)
        {
            // Implement search functionality
            SearchGroupClients();
        }

        private void picAdd_MouseHover(object sender, EventArgs e)
        {
            picAdd.BorderStyle = BorderStyle.Fixed3D;
        }

        private void picAdd_MouseLeave(object sender, EventArgs e)
        {
            picAdd.BorderStyle = BorderStyle.None;
        }

        private void picUpdate_MouseHover(object sender, EventArgs e)
        {
            picUpdate.BorderStyle = BorderStyle.Fixed3D;
        }

        private void picUpdate_MouseLeave(object sender, EventArgs e)
        {
            picUpdate.BorderStyle = BorderStyle.None;
        }

        private void picDelete_MouseHover(object sender, EventArgs e)
        {
            picDelete.BorderStyle = BorderStyle.Fixed3D;
        }

        private void picDelete_MouseLeave(object sender, EventArgs e)
        {
            picDelete.BorderStyle = BorderStyle.None;
        }

        private void picExit_MouseHover(object sender, EventArgs e)
        {
            picExit.BorderStyle = BorderStyle.Fixed3D;
        }

        private void picExit_MouseLeave(object sender, EventArgs e)
        {
            picExit.BorderStyle = BorderStyle.None;
        }

        private void picSearch_MouseHover(object sender, EventArgs e)
        {
            picSearch.BorderStyle = BorderStyle.Fixed3D;
        }

        private void picSearch_MouseLeave(object sender, EventArgs e)
        {
            picSearch.BorderStyle = BorderStyle.None;
        }

        private void SearchGroupClients()
        {
            try
            {
                string searchText = txtSearch.Text.Trim();
                if (string.IsNullOrEmpty(searchText))
                {
                    LoadGroupClients();
                    return;
                }

                var allGroups = processGroupClient.LoadAllGroupClients();
                var filteredGroups = allGroups.Where(g => 
                    g.GroupClientName.ToLower().Contains(searchText.ToLower()) ||
                    g.Description.ToLower().Contains(searchText.ToLower())
                ).ToList();

                dgvGroupClients.DataSource = filteredGroups;
                
                if (dgvGroupClients.Columns.Count > 0)
                {
                    dgvGroupClients.Columns[0].HeaderText = "ID";
                    dgvGroupClients.Columns[1].HeaderText = "Tên Nhóm";
                    dgvGroupClients.Columns[2].HeaderText = "Mô Tả";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tìm kiếm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
