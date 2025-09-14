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
    public partial class AddMemberGUI : Form
    {
        private ProcessMember processMember;
        private ProcessGroupUser processGroupUser;
        private QuanLyPhongNetDbContext dbContext;
        private bool isEditMode = false;
        private int currentMemberID = 0;

        public AddMemberGUI()
        {
            InitializeComponent();
            dbContext = Program.DbContext;
            processMember = new ProcessMember(dbContext);
            processGroupUser = new ProcessGroupUser(dbContext);
            LoadGroupUsers();
        }

        public AddMemberGUI(int memberID) : this()
        {
            isEditMode = true;
            currentMemberID = memberID;
            LoadMemberData(memberID);
            btnOK.Text = "Cập Nhật";
            this.Text = "Sửa Thành Viên";
        }

        private void LoadGroupUsers()
        {
            try
            {
                var groups = processGroupUser.LoadAllGroupUsers();
                cboGroupUser.Items.Clear();
                cboGroupUser.Items.Add("-- Chọn nhóm --");
                foreach (var group in groups)
                {
                    cboGroupUser.Items.Add(group.GroupUserName);
                }
                cboGroupUser.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách nhóm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadMemberData(int memberID)
        {
            try
            {
                var members = processMember.LoadAllMembers();
                var member = members.FirstOrDefault(m => m.MemberID == memberID);
                if (member != null)
                {
                    txtName.Text = member.AccountName;
                    txtPass.Text = member.Password;
                    cboGroupUser.Text = member.GroupUserName ?? "";
                    txtAddMoney.Text = member.CurrentMoney.ToString();
                    // Có thể thêm các trường khác nếu cần
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu thành viên: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddMemberGUILoadEventHandler(object sender, EventArgs e)
        {
            this.Location = new Point(400, 200);
            txtName.Focus();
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
                        UpdateMember();
                    }
                    else
                    {
                        AddMember();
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
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Chưa nhập tên tài khoản!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPass.Text))
            {
                MessageBox.Show("Chưa nhập mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPass.Focus();
                return false;
            }

            if (cboGroupUser.SelectedIndex == 0)
            {
                MessageBox.Show("Vui lòng chọn nhóm người dùng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboGroupUser.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtAddMoney.Text))
            {
                txtAddMoney.Text = "0";
            }

            return true;
        }

        private void AddMember()
        {
            try
            {
                string accountName = txtName.Text.Trim();
                string password = txtPass.Text.Trim();
                string groupUser = cboGroupUser.SelectedItem.ToString();
                decimal money = decimal.Parse(txtAddMoney.Text);
                TimeSpan time = TimeSpan.Zero; // Mặc định
                string status = "Active"; // Mặc định

                // Kiểm tra tài khoản đã tồn tại chưa
                var existingMembers = processMember.LoadAllMembers();
                if (existingMembers.Any(m => m.AccountName == accountName))
                {
                    MessageBox.Show($"Tài khoản '{accountName}' đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                processMember.InsertMember(accountName, password, groupUser, time, money, status);
                MessageBox.Show($"Đã thêm thành viên '{accountName}' thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm thành viên: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateMember()
        {
            try
            {
                string accountName = txtName.Text.Trim();
                string password = txtPass.Text.Trim();
                string groupUser = cboGroupUser.SelectedItem.ToString();
                decimal money = decimal.Parse(txtAddMoney.Text);
                TimeSpan time = TimeSpan.Zero; // Mặc định
                string status = "Active"; // Mặc định

                processMember.UpdateMember(currentMemberID, accountName, password, groupUser, time, money, status);
                MessageBox.Show($"Đã cập nhật thành viên '{accountName}' thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật thành viên: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddGroup_Click(object sender, EventArgs e)
        {
            string groupName = Microsoft.VisualBasic.Interaction.InputBox(
                "Nhập tên nhóm người dùng mới:", 
                "Thêm nhóm mới", 
                "");

            if (!string.IsNullOrWhiteSpace(groupName))
            {
                try
                {
                    // Kiểm tra nhóm đã tồn tại chưa
                    var existingGroups = processGroupUser.LoadAllGroupUsers();
                    if (existingGroups.Any(g => g.GroupUserName == groupName))
                    {
                        MessageBox.Show($"Nhóm '{groupName}' đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Thêm nhóm mới
                    processGroupUser.InsertGroupUser(groupName, "Nhóm người dùng mới");
                    
                    // Reload danh sách nhóm
                    LoadGroupUsers();
                    
                    // Chọn nhóm vừa thêm
                    cboGroupUser.SelectedItem = groupName;
                    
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
