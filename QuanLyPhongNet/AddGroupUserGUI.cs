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
    public partial class AddGroupUserGUI : Form
    {
        private ProcessGroupUser processGroupUser;
        private QuanLyPhongNetDbContext dbContext;
        private bool isEditMode = false;
        private int currentGroupID = 0;

        public AddGroupUserGUI()
        {
            InitializeComponent();
            dbContext = Program.DbContext;
            processGroupUser = new ProcessGroupUser(dbContext);
        }

        public AddGroupUserGUI(int groupID) : this()
        {
            isEditMode = true;
            currentGroupID = groupID;
            LoadGroupUserData(groupID);
            btnOK.Text = "Cập Nhật";
            this.Text = "Sửa Nhóm Người Dùng";
        }

        private void LoadGroupUserData(int groupID)
        {
            try
            {
                var groups = processGroupUser.LoadAllGroupUsers();
                var group = groups.FirstOrDefault(g => g.GroupUserID == groupID);
                if (group != null)
                {
                    txtGroupName.Text = group.GroupUserName;
                    txtTypeName.Text = group.TypeName;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu nhóm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddGroupUserGUILoadEventHandler(object sender, EventArgs e)
        {
            this.Location = new Point(400, 200);
            txtGroupName.Focus();
        }

        private void CancelClickEventHandler(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void OKClickEventHandler(object sender, EventArgs e)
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
                
                this.DialogResult = DialogResult.OK;
                this.Close();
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
                
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật nhóm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
