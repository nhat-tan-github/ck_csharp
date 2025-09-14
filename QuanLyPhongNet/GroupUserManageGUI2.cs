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
    public partial class GroupUserManageGUI2 : Form
    {
        private ProcessGroupUser processGroupUser;
        private QuanLyPhongNetDbContext dbContext;
        private bool isEditMode = false;
        private int currentGroupID = 0;

        public GroupUserManageGUI2()
        {
            try
            {
                InitializeComponent();
                dbContext = Program.DbContext;
                processGroupUser = new ProcessGroupUser(dbContext);
                LoadGroupUsers();
                
                // Form đã được khởi tạo thành công
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi khởi tạo form: {ex.Message}\n\nChi tiết: {ex.StackTrace}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GroupUserManageGUI2_Load(object sender, EventArgs e)
        {
            this.Location = new Point(0, 0);
            LoadGroupUsers();
        }

        private void LoadGroupUsers()
        {
            try
            {
                var groups = processGroupUser.LoadAllGroupUsers();
                dgvGroupUsers.DataSource = groups;
                
                if (dgvGroupUsers.Columns.Count > 0)
                {
                    dgvGroupUsers.Columns[0].HeaderText = "ID";
                    dgvGroupUsers.Columns[1].HeaderText = "Tên Nhóm";
                    dgvGroupUsers.Columns[2].HeaderText = "Loại";
                }
                
                // Debug: Hiển thị số lượng nhóm
                this.Text = $"Quản Lý Nhóm Người Dùng - {groups.Count} nhóm";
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
                AddGroupUserGUI frmAddGroupUser = new AddGroupUserGUI();
                var result = frmAddGroupUser.ShowDialog();
                if (result == DialogResult.OK)
                {
                    LoadGroupUsers();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở form thêm nhóm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvGroupUsers.SelectedRows.Count > 0)
            {
                try
                {
                    var row = dgvGroupUsers.SelectedRows[0];
                    int groupID = Convert.ToInt32(row.Cells[0].Value);
                    
                    AddGroupUserGUI frmEditGroupUser = new AddGroupUserGUI(groupID);
                    var result = frmEditGroupUser.ShowDialog();
                    if (result == DialogResult.OK)
                    {
                        LoadGroupUsers();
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
            if (dgvGroupUsers.SelectedRows.Count > 0)
            {
                try
                {
                    var row = dgvGroupUsers.SelectedRows[0];
                    int groupID = Convert.ToInt32(row.Cells[0].Value);
                    string groupName = row.Cells[1].Value?.ToString() ?? "";

                    DialogResult result = MessageBox.Show(
                        $"Bạn có chắc chắn muốn xóa nhóm '{groupName}'?",
                        "Xác nhận xóa",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        processGroupUser.DeleteGroupUser(groupID);
                        MessageBox.Show($"Đã xóa nhóm '{groupName}' thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadGroupUsers();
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
                        UpdateGroupUser();
                    }
                    else
                    {
                        AddGroupUser();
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

            if (string.IsNullOrWhiteSpace(txtTypeName.Text))
            {
                txtTypeName.Text = "Nhóm người dùng thông thường";
            }

            return true;
        }

        private void AddGroupUser()
        {
            try
            {
                string groupName = txtGroupName.Text.Trim();
                string typeName = txtTypeName.Text.Trim();

                // Kiểm tra nhóm đã tồn tại chưa
                var existingGroups = processGroupUser.LoadAllGroupUsers();
                if (existingGroups.Any(g => g.GroupUserName == groupName))
                {
                    MessageBox.Show($"Nhóm '{groupName}' đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                processGroupUser.InsertGroupUser(groupName, typeName);
                MessageBox.Show($"Đã thêm nhóm '{groupName}' thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                LoadGroupUsers();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm nhóm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateGroupUser()
        {
            try
            {
                string groupName = txtGroupName.Text.Trim();
                string typeName = txtTypeName.Text.Trim();

                processGroupUser.UpdateGroupUser(currentGroupID, groupName, typeName);
                MessageBox.Show($"Đã cập nhật nhóm '{groupName}' thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                LoadGroupUsers();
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
            txtTypeName.Text = "";
            currentGroupID = 0;
            isEditMode = false;
            this.Text = "Quản Lý Nhóm Người Dùng";
        }

        private void dgvGroupUsers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnUpdate_Click(sender, e);
            }
        }

        private void dgvGroupUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvGroupUsers.Rows[e.RowIndex];
                txtGroupName.Text = row.Cells[1].Value?.ToString() ?? "";
                txtTypeName.Text = row.Cells[2].Value?.ToString() ?? "";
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
            SearchGroupUsers();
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

        private void SearchGroupUsers()
        {
            try
            {
                string searchText = txtSearch.Text.Trim();
                if (string.IsNullOrEmpty(searchText))
                {
                    LoadGroupUsers();
                    return;
                }

                var allGroups = processGroupUser.LoadAllGroupUsers();
                var filteredGroups = allGroups.Where(g => 
                    g.GroupUserName.ToLower().Contains(searchText.ToLower()) ||
                    g.TypeName.ToLower().Contains(searchText.ToLower())
                ).ToList();

                dgvGroupUsers.DataSource = filteredGroups;
                
                if (dgvGroupUsers.Columns.Count > 0)
                {
                    dgvGroupUsers.Columns[0].HeaderText = "ID";
                    dgvGroupUsers.Columns[1].HeaderText = "Tên Nhóm";
                    dgvGroupUsers.Columns[2].HeaderText = "Loại";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tìm kiếm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
