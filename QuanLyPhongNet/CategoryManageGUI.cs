using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyPhongNet.Common;
using QuanLyPhongNet.BUS;

namespace QuanLyPhongNet
{
    public partial class CategoryManageGUI : Form
    {
        private Parameters parameter;
        private NetRoomReader objReader;
        private NetRoomWriter objWriter;
        private const int TAB_FOOD = 0;
        private const int TAB_DRINK = 1;
        private const int TAB_CARD = 2;
        private const int TAB_CATEGORY = 3;

        public CategoryManageGUI()
        {
            InitializeComponent();
            parameter = new Parameters();
            objReader = new NetRoomReader(Program.DbContext);
            objWriter = new NetRoomWriter(Program.DbContext);
        }


        private void CategoryManageGUILoadEventHandler(object sender, EventArgs e)
        {
            this.Location = new Point(0, 0);
            LoadSourceToDRGV();
            LoadSourceToCBO();
            grbInformation.ForeColor = Color.Blue;
        }

        private void SearchEventHandler(object sender, EventArgs e)
        {

        }

        private void AddEventHandler(object sender, EventArgs e)
        {
            AddProcess();
        }

        private void UpdateEventHandler(object sender, EventArgs e)
        {
            UpdateProcess();
        }

        private void DeleteEventHandler(object sender, EventArgs e)
        {
            DeleteProcess();
        }

        private void ExitEventHandler(object sender, EventArgs e)
        {
            OptionGUI frmOption = new OptionGUI();
            this.Hide();
            frmOption.ShowDialog();     
        }

        private void SearchMouseHoverEventHandler(object sender, EventArgs e)
        {
            picSearch.BorderStyle = BorderStyle.Fixed3D;

        }

        private void SearchMouseLeaveEventHandler(object sender, EventArgs e)
        {
            picSearch.BorderStyle = BorderStyle.None;
        }

        private void AddMouseHoverEventHandler(object sender, EventArgs e)
        {
            picAdd.BorderStyle = BorderStyle.Fixed3D;
        }

        private void AddMouseLeaveEventHandler(object sender, EventArgs e)
        {
            picAdd.BorderStyle = BorderStyle.None;
        }

        private void UpdateMouseHoverEventHandler(object sender, EventArgs e)
        {
            picUpdate.BorderStyle = BorderStyle.Fixed3D;
        }

        private void UpdateMouseLeaveEventHandler(object sender, EventArgs e)
        {
            picUpdate.BorderStyle = BorderStyle.None;
        }

        private void DeleteMouseHoverEventHandler(object sender, EventArgs e)
        {
            picDelete.BorderStyle = BorderStyle.Fixed3D;
        }

        private void DeleteMouseLeaveEventHandler(object sender, EventArgs e)
        {
            picDelete.BorderStyle = BorderStyle.None;
        }

        private void ExitMouseHoverEventHandler(object sender, EventArgs e)
        {
            picExit.BorderStyle = BorderStyle.Fixed3D;
        }

        private void ExitMouseLeaveEventHandler(object sender, EventArgs e)
        {
            picExit.BorderStyle = BorderStyle.None;
        }

        private void ResetControl(TabPage currentTAB)
        {
            foreach (Control c in currentTAB.Controls)
            {
                if (c is TextBox)
                {
                    (c as TextBox).ResetText();
                    // Đặt lại màu cho TextBox
                    (c as TextBox).ForeColor = Color.Blue;
                }
                else if (c is ComboBox)
                {
                    (c as ComboBox).Text = "--Lựa Chọn--";
                    (c as ComboBox).ForeColor = Color.Blue;
                }
            }
        }

        /// <summary>
        /// Check all input control is null or empty.
        /// </summary>
        /// <param name="currentTAB">current tabpag.</param>
        /// <returns>true or false.</returns>
        private bool CheckValidInput(TabPage currentTAB)
        {
            // Kiểm tra xem có TextBox nào rỗng không
            var emptyTextBoxes = currentTAB.Controls.OfType<TextBox>().Where(x => string.IsNullOrEmpty(x.Text));
            if (emptyTextBoxes.Any())
                return false;
            return true;
        }

        private void DgvInformationCellClickEventHandler(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra xem có row nào được chọn không
            if (drgvInformation.CurrentRow == null || e.RowIndex < 0)
                return;

            switch (tab.SelectedIndex)
            {
                case TAB_FOOD:
                    {
                        txtFoodName.Text = drgvInformation.CurrentRow.Cells[1].Value?.ToString() ?? "";
                        cboFoodCategory.Text = drgvInformation.CurrentRow.Cells[2].Value?.ToString() ?? "";
                        txtPriceUnitOfFood.Text = drgvInformation.CurrentRow.Cells[3].Value?.ToString() ?? "";
                        txtInventoryNumberOfFood.Text = drgvInformation.CurrentRow.Cells[5].Value?.ToString() ?? "";
                        txtUnitLotOfFood.Text = drgvInformation.CurrentRow.Cells[4].Value?.ToString() ?? "";
                        break;
                    }
                case TAB_DRINK:
                    {
                        txtDrinkName.Text = drgvInformation.CurrentRow.Cells[1].Value?.ToString() ?? "";
                        cboDrinkCategory.Text = drgvInformation.CurrentRow.Cells[2].Value?.ToString() ?? "";
                        txtPriceUnitOfDrink.Text = drgvInformation.CurrentRow.Cells[3].Value?.ToString() ?? "";
                        txtInventoryNumberOfDrink.Text = drgvInformation.CurrentRow.Cells[5].Value?.ToString() ?? "";
                        txtUnitLotOfDrink.Text = drgvInformation.CurrentRow.Cells[4].Value?.ToString() ?? "";
                        break;
                    }
                case TAB_CARD:
                    {
                        txtCardName.Text = drgvInformation.CurrentRow.Cells[1].Value?.ToString() ?? "";
                        cboCardCategory.Text = drgvInformation.CurrentRow.Cells[2].Value?.ToString() ?? "";
                        txtPriceUnitOfCard.Text = drgvInformation.CurrentRow.Cells[3].Value?.ToString() ?? "";
                        txtInventoryNumberOfCard.Text = drgvInformation.CurrentRow.Cells[5].Value?.ToString() ?? "";
                        txtUnitLotOfCard.Text = drgvInformation.CurrentRow.Cells[4].Value?.ToString() ?? "";
                        break;
                    }
                case TAB_CATEGORY:
                    {
                        txtCategoryName.Text = drgvInformation.CurrentRow.Cells[1].Value?.ToString() ?? "";
                        txtCategoryUnitLot.Text = drgvInformation.CurrentRow.Cells[2].Value?.ToString() ?? "";
                        break;
                    }
            }
        }
            

        private void DgvInformationCellDoubleClickEventHandler(object sender, DataGridViewCellEventArgs e)
        {
            TabPage tb = tab.SelectedTab;
            ResetControl(tb);
            drgvInformation.ClearSelection();
        }

        private void LoadSourceToDRGV()
        {
            switch (tab.SelectedIndex)
            {
                case TAB_FOOD:
                    drgvInformation.DataSource = objReader.GetAllFoods();
                    drgvInformation.Columns[0].HeaderText = "Mã Định Danh";
                    drgvInformation.Columns[0].Width = 100;
                    drgvInformation.Columns[1].HeaderText = "Tên Món Ăn";
                    drgvInformation.Columns[2].HeaderText = "Thuộc Loại";
                    drgvInformation.Columns[3].HeaderText = "Đơn Giá";
                    drgvInformation.Columns[4].HeaderText = "Đơn Vị Tính";
                    drgvInformation.Columns[5].HeaderText = "Số Lượng Tồn";
                    break;
                case TAB_DRINK:
                    drgvInformation.DataSource = objReader.GetAllDrinks();
                    drgvInformation.Columns[0].HeaderText = "Mã Định Danh";
                    drgvInformation.Columns[0].Width = 100;
                    drgvInformation.Columns[1].HeaderText = "Tên Nước Uống";
                    drgvInformation.Columns[2].HeaderText = "Thuộc Loại";
                    drgvInformation.Columns[3].HeaderText = "Đơn Giá";
                    drgvInformation.Columns[4].HeaderText = "Đơn Vị Tính";
                    drgvInformation.Columns[5].HeaderText = "Số Lượng Tồn";
                    break;
                case TAB_CARD:
                    drgvInformation.DataSource = objReader.GetAllCards();
                    drgvInformation.Columns[0].HeaderText = "Mã Định Danh";
                    drgvInformation.Columns[0].Width = 100;
                    drgvInformation.Columns[1].HeaderText = "Tên Thẻ";
                    drgvInformation.Columns[2].HeaderText = "Thuộc Loại";
                    drgvInformation.Columns[3].HeaderText = "Đơn Giá";
                    drgvInformation.Columns[4].HeaderText = "Đơn Vị Tính";
                    drgvInformation.Columns[5].HeaderText = "Số Lượng Tồn";
                    break;
                case TAB_CATEGORY:
                    drgvInformation.DataSource = objReader.GetAllCategories();
                    drgvInformation.Columns[0].HeaderText = "Mã Định Danh";
                    drgvInformation.Columns[0].Width = 100;
                    drgvInformation.Columns[1].HeaderText = "Tên Loại Danh Mục";
                    drgvInformation.Columns[2].HeaderText = "Đơn Vị Tính";
                    break;
            }
            drgvInformation.Refresh();
            LoadSourceToCBO();
            drgvInformation.ClearSelection();
        }

        private void LoadSourceToCBO()
        {
            cboFoodCategory.DataSource = objReader.GetAllCategories();
            cboFoodCategory.DisplayMember = "CategoryName";
            cboFoodCategory.ValueMember = "CategoryName";
            cboDrinkCategory.DataSource = objReader.GetAllCategories();
            cboDrinkCategory.DisplayMember = "CategoryName";
            cboDrinkCategory.ValueMember = "CategoryName";
            cboCardCategory.DataSource = objReader.GetAllCategories();
            cboCardCategory.DisplayMember = "CategoryName";
            cboCardCategory.ValueMember = "CategoryName";
        }

        private void TabSelectedIndexChangedEventHandler(object sender, EventArgs e)
        {
            LoadSourceToCBO();
            LoadSourceToDRGV();
            TabPage tb = tab.SelectedTab;
            switch (tab.SelectedIndex)
            {
                case TAB_FOOD:
                    grbInformation.ForeColor = Color.Blue;
                    break;
                case TAB_DRINK:
                    grbInformation.ForeColor = Color.Chocolate;
                    break;
                case TAB_CARD:
                    grbInformation.ForeColor = Color.Indigo;
                    break;
                case TAB_CATEGORY:
                    grbInformation.ForeColor = Color.DarkRed;
                    break;
            }
        }

        private void AddProcess()
        {
            TabPage tp = tab.SelectedTab;
            if (!CheckValidInput(tp))
            {
                MessageBox.Show("Chưa điền đầy đủ thông tin!");
                return;
            }

            try
            {
                switch (tab.SelectedIndex)
                {
                    case TAB_FOOD:
                        objWriter.InsertFood(txtFoodName.Text, cboFoodCategory.Text, decimal.Parse(txtPriceUnitOfFood.Text), txtUnitLotOfFood.Text, int.Parse(txtInventoryNumberOfFood.Text));
                        break;
                    case TAB_DRINK:
                        objWriter.InsertDrink(txtDrinkName.Text, cboDrinkCategory.Text, decimal.Parse(txtPriceUnitOfDrink.Text), txtUnitLotOfDrink.Text, int.Parse(txtInventoryNumberOfDrink.Text));
                        break;
                    case TAB_CARD:
                        objWriter.InsertCard(txtCardName.Text, cboCardCategory.Text, decimal.Parse(txtPriceUnitOfCard.Text),txtUnitLotOfCard.Text, int.Parse(txtInventoryNumberOfCard.Text));
                        break;
                    case TAB_CATEGORY:
                        // Sử dụng đơn vị tính từ TextBox
                        string unitLot = string.IsNullOrEmpty(txtCategoryUnitLot.Text) ? GetDefaultUnitLot(txtCategoryName.Text) : txtCategoryUnitLot.Text;
                        objWriter.InsertCategory(txtCategoryName.Text, unitLot);
                        break;
                }
                ResetControl(tp);
                LoadSourceToDRGV();
                LoadSourceToCBO();
                MessageBox.Show("Thêm thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void UpdateProcess()
        {
            // Kiểm tra xem có dòng nào được chọn không
            if (drgvInformation.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một dòng để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TabPage tp = tab.SelectedTab;
            
            // Kiểm tra dữ liệu đầu vào
            if (!CheckValidInput(tp))
            {
                MessageBox.Show("Chưa điền đầy đủ thông tin!");
                return;
            }

            try
            {
                switch (tab.SelectedIndex)
                {
                    case TAB_FOOD:
                        objWriter.UpdateFood(int.Parse(drgvInformation.CurrentRow.Cells[0].Value.ToString()), txtFoodName.Text, cboFoodCategory.Text, decimal.Parse(txtPriceUnitOfFood.Text), txtUnitLotOfFood.Text, int.Parse(txtInventoryNumberOfFood.Text));
                        break;
                    case TAB_DRINK:
                        objWriter.UpdateDrink(int.Parse(drgvInformation.CurrentRow.Cells[0].Value.ToString()), txtDrinkName.Text, cboDrinkCategory.Text, decimal.Parse(txtPriceUnitOfDrink.Text), txtUnitLotOfDrink.Text, int.Parse(txtInventoryNumberOfDrink.Text));
                        break;
                    case TAB_CARD:
                        objWriter.UpdateCard(int.Parse(drgvInformation.CurrentRow.Cells[0].Value.ToString()), txtCardName.Text, cboCardCategory.Text, decimal.Parse(txtPriceUnitOfCard.Text), txtUnitLotOfCard.Text, int.Parse(txtInventoryNumberOfCard.Text));
                        break;
                    case TAB_CATEGORY:
                        // Sử dụng đơn vị tính từ TextBox
                        string currentUnitLot = string.IsNullOrEmpty(txtCategoryUnitLot.Text) ? GetDefaultUnitLot(txtCategoryName.Text) : txtCategoryUnitLot.Text;
                        objWriter.UpdateCategory(int.Parse(drgvInformation.CurrentRow.Cells[0].Value.ToString()), txtCategoryName.Text, currentUnitLot);
                        break;
                }
                ResetControl(tp);
                LoadSourceToCBO();
                LoadSourceToDRGV();
                MessageBox.Show("Sửa thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi sửa: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void DeleteProcess()
        {
            // Kiểm tra xem có dòng nào được chọn không
            if (drgvInformation.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một dòng để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa?", "Thông Báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    TabPage tp = tab.SelectedTab;
                    switch (tab.SelectedIndex)
                    {
                        case TAB_FOOD:
                            objWriter.DeleteFood(int.Parse(drgvInformation.CurrentRow.Cells[0].Value.ToString()));
                            break;
                        case TAB_DRINK:
                            objWriter.DeleteDrink(int.Parse(drgvInformation.CurrentRow.Cells[0].Value.ToString()));
                            break;
                        case TAB_CARD:
                            objWriter.DeleteCard(int.Parse(drgvInformation.CurrentRow.Cells[0].Value.ToString()));
                            break;
                        case TAB_CATEGORY:
                            objWriter.DeleteCategory(int.Parse(drgvInformation.CurrentRow.Cells[0].Value.ToString()));
                            break;
                    }
                    ResetControl(tp);
                    LoadSourceToDRGV();
                    LoadSourceToCBO();
                    MessageBox.Show("Xóa thành công!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi xóa: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void PriceUnitOfFoodKeyPressEventHandler(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar) && !Char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void InventoryNumberOfFoodKeyPressEventHandler(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar) && !Char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        /// <summary>
        /// Tự động tạo đơn vị tính dựa trên tên danh mục
        /// </summary>
        /// <param name="categoryName">Tên danh mục</param>
        /// <returns>Đơn vị tính mặc định</returns>
        private string GetDefaultUnitLot(string categoryName)
        {
            if (string.IsNullOrEmpty(categoryName))
                return "";

            string lowerName = categoryName.ToLower();
            
            if (lowerName.Contains("ăn") || lowerName.Contains("food") || lowerName.Contains("món"))
                return "Phần";
            else if (lowerName.Contains("uống") || lowerName.Contains("drink") || lowerName.Contains("nước"))
                return "Lon";
            else if (lowerName.Contains("thẻ") || lowerName.Contains("card") || lowerName.Contains("nạp"))
                return "Thẻ";
            else if (lowerName.Contains("dịch vụ") || lowerName.Contains("service"))
                return "Lần";
            else if (lowerName.Contains("giờ") || lowerName.Contains("hour") || lowerName.Contains("time"))
                return "Giờ";
            else
                return "Cái"; // Đơn vị mặc định
        }

    }
}
