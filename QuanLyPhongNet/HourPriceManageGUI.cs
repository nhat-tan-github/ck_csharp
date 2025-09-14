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
    public partial class HourPriceManageGUI : Form
    {
        private ProcessHourPrice processHourPrice;
        private QuanLyPhongNetDbContext dbContext;
        private bool isEditMode = false;
        private int currentHourPriceID = 0;

        public HourPriceManageGUI()
        {
            InitializeComponent();
            dbContext = Program.DbContext;
            processHourPrice = new ProcessHourPrice(dbContext);
            LoadHourPrices();
        }

        private void HourPriceManageGUILoadEventHandler(object sender, EventArgs e)
        {
            this.Location = new Point(200, 100);
            this.Size = new Size(700, 500);
            LoadHourPrices();
            
            // Thêm tooltip cho các nút
            ToolTip toolTip = new ToolTip();
            toolTip.SetToolTip(btnAdd, "Thêm giá giờ mới");
            toolTip.SetToolTip(btnUpdate, "Cập nhật giá giờ đã chọn");
            toolTip.SetToolTip(btnDelete, "Xóa giá giờ đã chọn");
            toolTip.SetToolTip(btnSave, "Lưu thay đổi");
            toolTip.SetToolTip(btnCancel, "Hủy thay đổi");
            toolTip.SetToolTip(btnActivate, "Kích hoạt giá giờ");
            toolTip.SetToolTip(btnExit, "Đóng form");
        }

        private void LoadHourPrices()
        {
            try
            {
                var hourPrices = processHourPrice.LoadAllHourPrices();
                dgvHourPrices.DataSource = hourPrices;
                
                if (dgvHourPrices.Columns.Count > 0)
                {
                    dgvHourPrices.Columns[0].HeaderText = "ID";
                    dgvHourPrices.Columns[1].HeaderText = "Loại Khách";
                    dgvHourPrices.Columns[2].HeaderText = "Tổng Tiền Tối Thiểu";
                    dgvHourPrices.Columns[3].HeaderText = "Giờ Chơi Tối Thiểu";
                    dgvHourPrices.Columns[4].HeaderText = "Giá Mỗi Giờ";
                    dgvHourPrices.Columns[5].HeaderText = "Mô Tả";
                    dgvHourPrices.Columns[6].HeaderText = "Trạng Thái";
                    
                    // Ẩn cột ID
                    if (dgvHourPrices.Columns.Count > 0)
                    {
                        dgvHourPrices.Columns[0].Visible = false;
                    }
                    
                    // Định dạng cột số tiền
                    if (dgvHourPrices.Columns.Count > 2)
                    {
                        dgvHourPrices.Columns[2].DefaultCellStyle.Format = "N0";
                        dgvHourPrices.Columns[4].DefaultCellStyle.Format = "N0";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách giá giờ: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ClearForm();
            isEditMode = false;
            btnAdd.Text = "Thêm";
            this.Text = "Thêm Giá Giờ Mới";
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvHourPrices.SelectedRows.Count > 0)
            {
                var row = dgvHourPrices.SelectedRows[0];
                int hourPriceID = Convert.ToInt32(row.Cells[0].Value);
                string customerType = row.Cells[1].Value?.ToString() ?? "";
                decimal minTotalSpent = Convert.ToDecimal(row.Cells[2].Value);
                int minPlayHours = Convert.ToInt32(row.Cells[3].Value);
                decimal pricePerHour = Convert.ToDecimal(row.Cells[4].Value);
                string description = row.Cells[5].Value?.ToString() ?? "";

                txtCustomerType.Text = customerType;
                numMinTotalSpent.Value = minTotalSpent;
                numMinPlayHours.Value = minPlayHours;
                numPricePerHour.Value = pricePerHour;
                txtDescription.Text = description;
                currentHourPriceID = hourPriceID;
                isEditMode = true;
                btnAdd.Text = "Cập Nhật";
                this.Text = "Sửa Giá Giờ";
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một mục để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvHourPrices.SelectedRows.Count > 0)
            {
                var row = dgvHourPrices.SelectedRows[0];
                int hourPriceID = Convert.ToInt32(row.Cells[0].Value);
                string customerType = row.Cells[1].Value?.ToString() ?? "";

                DialogResult result = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa giá giờ cho loại '{customerType}'?", 
                    "Xác nhận xóa", 
                    MessageBoxButtons.YesNo, 
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        processHourPrice.DeleteHourPrice(hourPriceID);
                        MessageBox.Show($"Đã xóa giá giờ cho loại '{customerType}' thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadHourPrices();
                        ClearForm();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi xóa giá giờ: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một mục để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                try
                {
                    string customerType = txtCustomerType.Text.Trim();
                    decimal minTotalSpent = numMinTotalSpent.Value;
                    int minPlayHours = (int)numMinPlayHours.Value;
                    decimal pricePerHour = numPricePerHour.Value;
                    string description = txtDescription.Text.Trim();

                    if (isEditMode)
                    {
                        processHourPrice.UpdateHourPrice(currentHourPriceID, customerType, minTotalSpent, minPlayHours, pricePerHour, description);
                        MessageBox.Show($"Đã cập nhật giá giờ cho loại '{customerType}' thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        // Kiểm tra loại khách đã tồn tại chưa
                        var existingHourPrice = processHourPrice.GetHourPriceByType(customerType);
                        if (existingHourPrice != null)
                        {
                            MessageBox.Show($"Loại khách '{customerType}' đã có giá giờ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        processHourPrice.InsertHourPrice(customerType, minTotalSpent, minPlayHours, pricePerHour, description);
                        MessageBox.Show($"Đã thêm giá giờ cho loại '{customerType}' thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    LoadHourPrices();
                    ClearForm();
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
            if (string.IsNullOrWhiteSpace(txtCustomerType.Text))
            {
                MessageBox.Show("Vui lòng nhập loại khách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCustomerType.Focus();
                return false;
            }

            if (numMinTotalSpent.Value < 0)
            {
                MessageBox.Show("Tổng tiền tối thiểu không được âm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numMinTotalSpent.Focus();
                return false;
            }

            if (numMinPlayHours.Value < 0)
            {
                MessageBox.Show("Giờ chơi tối thiểu không được âm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numMinPlayHours.Focus();
                return false;
            }

            if (numPricePerHour.Value <= 0)
            {
                MessageBox.Show("Giá mỗi giờ phải lớn hơn 0!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numPricePerHour.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                txtDescription.Text = "Không có mô tả";
            }

            return true;
        }

        private void ClearForm()
        {
            txtCustomerType.Text = "";
            numMinTotalSpent.Value = 0;
            numMinPlayHours.Value = 0;
            numPricePerHour.Value = 30000; // Giá mặc định
            txtDescription.Text = "";
            currentHourPriceID = 0;
            isEditMode = false;
            btnAdd.Text = "Thêm";
            this.Text = "Quản Lý Giá Giờ Theo Loại Khách";
        }

        private void dgvHourPrices_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnUpdate_Click(sender, e);
            }
        }

        private void dgvHourPrices_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvHourPrices.SelectedRows.Count > 0)
            {
                var row = dgvHourPrices.SelectedRows[0];
                string customerType = row.Cells[1].Value?.ToString() ?? "";
                decimal pricePerHour = Convert.ToDecimal(row.Cells[4].Value);
                string status = row.Cells[6].Value?.ToString() ?? "";
                
                // Hiển thị thông tin chi tiết trong status bar hoặc label
                this.Text = $"Quản Lý Giá Giờ - Đã chọn: {customerType} ({pricePerHour:N0} VNĐ/giờ) - {status}";
            }
            else
            {
                this.Text = "Quản Lý Giá Giờ Theo Loại Khách";
            }
        }

        private void btnActivate_Click(object sender, EventArgs e)
        {
            if (dgvHourPrices.SelectedRows.Count > 0)
            {
                var row = dgvHourPrices.SelectedRows[0];
                int hourPriceID = Convert.ToInt32(row.Cells[0].Value);
                string customerType = row.Cells[1].Value?.ToString() ?? "";

                try
                {
                    processHourPrice.ActivateHourPrice(hourPriceID);
                    MessageBox.Show($"Đã kích hoạt giá giờ cho loại '{customerType}'!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadHourPrices();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi kích hoạt giá giờ: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một mục để kích hoạt!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
