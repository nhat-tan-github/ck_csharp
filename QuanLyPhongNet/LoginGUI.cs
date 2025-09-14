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
    public partial class LoginGUI : Form
    {
        private ProcessUser _userProcessor;

        public LoginGUI()
        {
            InitializeComponent();
            _userProcessor = new ProcessUser(Program.DbContext);
        }

        private void LoginEventHandler(object sender, EventArgs e)
        {
            if (cboUser.Text.Equals("") || cboUser.Text.Equals("--Lựa Chọn--"))
            {
                MessageBox.Show("Chưa chọn loại tài khoản! Vui lòng chọn!");
                cboUser.Select();
                return;
            }
            
            if (txtPassword.Text.Equals(""))
            {
                MessageBox.Show("Chưa nhập mật khẩu! Vui lòng nhập vào");
                txtPassword.Select();
                return;
            }

            try
            {
                // Kiểm tra đăng nhập từ database
                var users = _userProcessor.LoadAllUsers();
                var user = users.FirstOrDefault(u => 
                    u.Type == cboUser.Text && 
                    u.Password == txtPassword.Text);

                if (user != null)
                {
                    // Đăng nhập thành công - tất cả user đều chuyển đến OptionGUI trước
                    OptionGUI frmOption = new OptionGUI();
                    this.Hide();
                    frmOption.ShowDialog();
                    this.Close(); // Đóng form login sau khi logout
                }
                else
                {
                    // Thử đăng nhập với tài khoản mặc định (fallback)
                    if ((cboUser.Text.Equals("Staff") && txtPassword.Text.Equals("123456")) ||
                        (cboUser.Text.Equals("Manager") && txtPassword.Text.Equals("123456")) ||
                        (cboUser.Text.Equals("Admin") && txtPassword.Text.Equals("admin123")))
                    {
                        // Tất cả tài khoản mặc định đều chuyển đến OptionGUI
                        OptionGUI frmOption = new OptionGUI();
                        this.Hide();
                        frmOption.ShowDialog();
                        this.Close(); // Đóng form login sau khi logout
                    }
                    else
                    {
                        MessageBox.Show("Tài khoản hoặc mật khẩu không đúng!\n\nTài khoản mặc định:\n- staff: 123456\n- manager: 123456\n- admin: admin123", 
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi đăng nhập: {ex.Message}\n\nHãy thử tài khoản mặc định:\n- Staff: 123456\n- Manager: 123456", 
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoginGUILoadEventHandler(object sender, EventArgs e)
        {
            this.Location = new Point(100, 200);
            
            try
            {
                // Load danh sách user từ database
                var users = _userProcessor.LoadAllUsers();
                if (users != null && users.Count > 0)
                {
                    cboUser.Items.Clear();
                    cboUser.Items.Add("--Lựa chọn--");
                    
                    // Thêm các loại user có sẵn
                    var userTypes = users.Select(u => u.Type).Distinct().ToList();
                    foreach (var userType in userTypes)
                    {
                        if (!string.IsNullOrEmpty(userType))
                        {
                            cboUser.Items.Add(userType);
                        }
                    }
                    
                    cboUser.Text = "--Lựa chọn--";
                }
                else
                {
                    // Fallback nếu không có user trong database
                    cboUser.Items.Clear();
                    cboUser.Items.Add("--Lựa chọn--");
                    cboUser.Items.Add("Manager");
                    cboUser.Items.Add("Staff");
                    cboUser.Items.Add("Admin");
                    cboUser.Text = "--Lựa chọn--";
                }
            }
            catch (Exception ex)
            {
                // Fallback nếu có lỗi database
                cboUser.Items.Clear();
                cboUser.Items.Add("--Lựa chọn--");
                cboUser.Items.Add("Manager");
                cboUser.Items.Add("Staff");
                cboUser.Items.Add("Admin");
                cboUser.Text = "--Lựa chọn--";
                
                Console.WriteLine($"Lỗi load users: {ex.Message}");
            }
        }

        private void BtnMemberLogin_Click(object sender, EventArgs e)
        {
            MemberLoginGUI frmMemberLogin = new MemberLoginGUI();
            this.Hide();
            frmMemberLogin.ShowDialog();
            this.Close();
        }
    }
}
