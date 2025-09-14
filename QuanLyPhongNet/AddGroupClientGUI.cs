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
    public partial class AddGroupClientGUI : Form
    {
        private ProcessGroupClient processGroupClient;
        private QuanLyPhongNetDbContext dbContext;
        private bool isEditMode = false;
        private int currentGroupID = 0;

        public AddGroupClientGUI()
        {
            InitializeComponent();
            dbContext = Program.DbContext;
            processGroupClient = new ProcessGroupClient(dbContext);
        }

        public AddGroupClientGUI(int groupID) : this()
        {
            isEditMode = true;
            currentGroupID = groupID;
            LoadGroupClientData(groupID);
            btnOK.Text = "Cập Nhật";
            this.Text = "Sửa Nhóm Máy";
        }

        private void LoadGroupClientData(int groupID)
        {
            try
            {
                var groups = processGroupClient.LoadAllGroupClients();
                var group = groups.FirstOrDefault(g => g.GroupClientID == groupID);
                if (group != null)
                {
                    txtGroupName.Text = group.GroupClientName;
                    txtDescription.Text = group.Description;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu nhóm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddGroupClientGUILoadEventHandler(object sender, EventArgs e)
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
                
                this.DialogResult = DialogResult.OK;
                this.Close();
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
