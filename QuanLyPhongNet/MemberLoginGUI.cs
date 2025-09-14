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
using QuanLyPhongNet.Common;
using QuanLyPhongNet.DAO;

namespace QuanLyPhongNet
{
    public partial class MemberLoginGUI : Form
    {
        private ProcessUser _userProcessor;

        public MemberLoginGUI()
        {
            InitializeComponent();
            _userProcessor = new ProcessUser(Program.DbContext);
        }

        private void MemberLoginEventHandler(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMemberID.Text))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMemberID.Focus();
                return;
            }

            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtPassword.Focus();
                return;
            }

            try
            {
                // Kiểm tra đăng nhập member từ database
                var members = _userProcessor.LoadAllMembers();
                var member = members.FirstOrDefault(m => 
                    m.AccountName == txtMemberID.Text && 
                    m.Password == txtPassword.Text);

                if (member != null)
                {
                    // Đăng nhập thành công - chuyển đến màn hình chọn máy cho member
                    MemberHomeGUI frmMemberHome = new MemberHomeGUI(member);
                    this.Hide();
                    frmMemberHome.ShowDialog();
                    // Không đóng form này, để quay về LoginGUI
                }
                else
                {
                    // Thử đăng nhập với tài khoản mặc định
                    if (txtMemberID.Text == "member1" && txtPassword.Text == "123456")
                    {
                        // Tạo member mặc định
                        var defaultMember = new Member
                        {
                            MemberID = 1,
                            AccountName = "member1",
                            Password = "123456",
                            GroupUserName = "Member",
                            TimeInAccount = TimeSpan.Zero,
                            CurrentMoney = 0,
                            Status = "ACTIVE"
                        };
                        
                        MemberHomeGUI frmMemberHome = new MemberHomeGUI(defaultMember);
                        this.Hide();
                        frmMemberHome.ShowDialog();
                        // Không đóng form này, để quay về LoginGUI
                    }
                    else
                    {
                        MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!\n\nTài khoản mặc định:\n- Tên đăng nhập: member1\n- Mật khẩu: 123456", 
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi đăng nhập: {ex.Message}\n\nHãy thử tài khoản mặc định:\n- Tên đăng nhập: member1\n- Mật khẩu: 123456", 
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MemberLoginGUILoadEventHandler(object sender, EventArgs e)
        {
            this.Location = new Point(100, 200);
            this.Text = "Đăng nhập thành viên";
        }

        private void BackToMainLoginEventHandler(object sender, EventArgs e)
        {
            LoginGUI frmMainLogin = new LoginGUI();
            this.Hide();
            frmMainLogin.ShowDialog();
            this.Close();
        }
    }
}
