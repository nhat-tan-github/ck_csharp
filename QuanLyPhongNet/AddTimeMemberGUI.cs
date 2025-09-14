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
    public partial class AddTimeMemberGUI : Form
    {
        private ProcessMember processMember;
        private QuanLyPhongNetDbContext dbContext;
        private bool isEditMode = false;
        private int currentMemberID = 0;

        public AddTimeMemberGUI()
        {
            InitializeComponent();
            dbContext = Program.DbContext;
            processMember = new ProcessMember(dbContext);
        }

        public AddTimeMemberGUI(int memberID) : this()
        {
            isEditMode = true;
            currentMemberID = memberID;
            LoadMemberData(memberID);
            btnOK.Text = "Cập Nhật";
            this.Text = "Sửa Thời Gian & Tiền Thành Viên";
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
                    txtAddMoney.Text = member.CurrentMoney.ToString();
                    // Có thể thêm các trường khác nếu cần
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu thành viên: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddTimeMemberGUILoadEventHandler(object sender, EventArgs e)
        {
            this.Location = new Point(400, 200);
            txtAddMoney.Focus();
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
                        MessageBox.Show("Vui lòng chọn thành viên để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (string.IsNullOrWhiteSpace(txtAddMoney.Text))
            {
                MessageBox.Show("Chưa nhập số tiền!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAddMoney.Focus();
                return false;
            }

            if (!decimal.TryParse(txtAddMoney.Text, out decimal money) || money < 0)
            {
                MessageBox.Show("Số tiền không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAddMoney.Focus();
                return false;
            }

            return true;
        }

        private void UpdateMember()
        {
            try
            {
                var members = processMember.LoadAllMembers();
                var member = members.FirstOrDefault(m => m.MemberID == currentMemberID);
                if (member == null)
                {
                    MessageBox.Show("Không tìm thấy thành viên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                decimal newMoney = decimal.Parse(txtAddMoney.Text);
                TimeSpan currentTime = member.TimeInAccount;
                string status = member.Status;

                processMember.UpdateMember(currentMemberID, member.AccountName, member.Password, 
                    member.GroupUserName, currentTime, newMoney, status);
                
                MessageBox.Show($"Đã cập nhật thành viên '{member.AccountName}' thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật thành viên: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
