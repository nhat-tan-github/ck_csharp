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
using QuanLyPhongNet.BUS;
using QuanLyPhongNet.DAO;

namespace QuanLyPhongNet
{
    public partial class MemberOrderServiceGUI : Form
    {
        private Member currentMember;
        private NetRoomReader objReader;
        private NetRoomWriter objWriter;
        private ProcessBill processBill;
        private List<OrderItem> selectedItems;
        private decimal totalAmount;

        public MemberOrderServiceGUI(Member member)
        {
            InitializeComponent();
            currentMember = member;
            selectedItems = new List<OrderItem>();
            totalAmount = 0;
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            try
            {
                objReader = new NetRoomReader(Program.DbContext);
                objWriter = new NetRoomWriter(Program.DbContext);
                processBill = new ProcessBill(Program.DbContext);
                
                // Hiển thị thông tin member
                lblMemberInfo.Text = $"Thành viên: {currentMember.AccountName}";
                
                LoadAllProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khởi tạo: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadAllProducts()
        {
            try
            {
                // Load đồ ăn
                LoadFoodsToGrid(dgvFood);
                
                // Load nước uống
                LoadDrinksToGrid(dgvDrink);
                
                // Load thẻ game
                LoadCardsToGrid(dgvCard);
                
                // Load đơn hàng hiện tại
                LoadCurrentOrder();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải sản phẩm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadFoodsToGrid(DataGridView dgv)
        {
            try
            {
                var foods = objReader.GetAllFoods();
                dgv.Rows.Clear();
                foreach (var food in foods)
                {
                    dgv.Rows.Add(food.FoodID, food.Name, food.PriceUnit.ToString("N0") + " VNĐ", food.UnitLot, food.InventoryNumber);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi load foods: {ex.Message}");
            }
        }

        private void LoadDrinksToGrid(DataGridView dgv)
        {
            try
            {
                var drinks = objReader.GetAllDrinks();
                dgv.Rows.Clear();
                foreach (var drink in drinks)
                {
                    dgv.Rows.Add(drink.DrinkID, drink.Name, drink.PriceUnit.ToString("N0") + " VNĐ", drink.UnitLot, drink.InventoryNumber);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi load drinks: {ex.Message}");
            }
        }

        private void LoadCardsToGrid(DataGridView dgv)
        {
            try
            {
                var cards = objReader.GetAllCards();
                dgv.Rows.Clear();
                foreach (var card in cards)
                {
                    dgv.Rows.Add(card.CardID, card.Name, card.PriceUnit.ToString("N0") + " VNĐ", card.UnitLot, card.InventoryNumber);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi load cards: {ex.Message}");
            }
        }

        private void LoadCurrentOrder()
        {
            dgvOrder.Rows.Clear();
            totalAmount = 0;
            
            foreach (var item in selectedItems)
            {
                dgvOrder.Rows.Add(item.ProductName, item.Quantity, item.UnitPrice.ToString("N0") + " VNĐ", item.TotalPrice.ToString("N0") + " VNĐ");
                totalAmount += item.TotalPrice;
            }
            
            lblTotal.Text = $"Tổng cộng: {totalAmount:N0} VNĐ";
        }

        private void BtnAddFood_Click(object sender, EventArgs e)
        {
            AddSelectedItem(dgvFood, "Food");
        }

        private void BtnAddDrink_Click(object sender, EventArgs e)
        {
            AddSelectedItem(dgvDrink, "Drink");
        }

        private void BtnAddCard_Click(object sender, EventArgs e)
        {
            AddSelectedItem(dgvCard, "Card");
        }

        private void AddSelectedItem(DataGridView dgv, string productType)
        {
            if (dgv.SelectedRows.Count > 0)
            {
                var selectedRow = dgv.SelectedRows[0];
                int productID = Convert.ToInt32(selectedRow.Cells["ID"].Value);
                string productName = selectedRow.Cells["Name"].Value.ToString();
                decimal unitPrice = Convert.ToDecimal(selectedRow.Cells["Price"].Value.ToString().Replace(" VNĐ", "").Replace(",", ""));
                int stock = Convert.ToInt32(selectedRow.Cells["Stock"].Value);

                // Kiểm tra tồn kho
                if (stock <= 0)
                {
                    MessageBox.Show("Sản phẩm đã hết hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Kiểm tra xem sản phẩm đã có trong đơn hàng chưa
                var existingItem = selectedItems.FirstOrDefault(x => x.ProductID == productID && x.ProductType == productType);
                if (existingItem != null)
                {
                    if (existingItem.Quantity >= stock)
                    {
                        MessageBox.Show("Không thể thêm sản phẩm vì vượt quá số lượng tồn kho!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    existingItem.Quantity++;
                    existingItem.TotalPrice = existingItem.Quantity * existingItem.UnitPrice;
                }
                else
                {
                    selectedItems.Add(new OrderItem
                    {
                        ProductID = productID,
                        ProductType = productType,
                        ProductName = productName,
                        UnitPrice = unitPrice,
                        Quantity = 1,
                        TotalPrice = unitPrice
                    });
                }

                LoadCurrentOrder();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnRemoveItem_Click(object sender, EventArgs e)
        {
            if (dgvOrder.SelectedRows.Count > 0)
            {
                int selectedIndex = dgvOrder.SelectedRows[0].Index;
                if (selectedIndex < selectedItems.Count)
                {
                    selectedItems.RemoveAt(selectedIndex);
                    LoadCurrentOrder();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnPlaceOrder_Click(object sender, EventArgs e)
        {
            if (selectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Tạo bill mới và lưu vào database
                int billID = processBill.CreateNewBill(
                    currentMember.AccountName, 
                    DateTime.Now, 
                    totalAmount, 
                    currentMember.MemberID, 
                    "Pending", 
                    totalAmount, 
                    "Cash", 
                    "Đơn hàng từ đặt dịch vụ"
                );

                // Lưu chi tiết đơn hàng
                foreach (var item in selectedItems)
                {
                    processBill.CreateBillDetail(
                        billID, 
                        item.ProductType, 
                        item.ProductID, 
                        item.Quantity, 
                        item.UnitPrice, 
                        item.TotalPrice
                    );
                }

                // Tạo bill object để hiển thị
                var bill = new Bill
                {
                    BillID = billID,
                    UserName = currentMember.AccountName,
                    FoundedDate = DateTime.Now,
                    PriceTotal = totalAmount,
                    ClientID = currentMember.MemberID,
                    Status = "Pending",
                    ServiceTotal = totalAmount,
                    PaymentMethod = "Cash",
                    Notes = "Đơn hàng từ thành viên"
                };

                // Hiển thị bill
                ShowBill(bill);

                // Xác nhận đơn hàng
                var result = MessageBox.Show("Đơn hàng đã được tạo thành công!\nBạn có muốn xác nhận đơn hàng không?", 
                    "Xác nhận đơn hàng", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    MessageBox.Show("Đơn hàng đã được xác nhận!\nNhân viên sẽ liên hệ với bạn sớm nhất.", 
                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    // Xóa đơn hàng hiện tại
                    selectedItems.Clear();
                    LoadCurrentOrder();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi đặt hàng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowBill(Bill bill)
        {
            var billForm = new Form
            {
                Text = "Hóa đơn đặt hàng",
                Size = new Size(500, 400),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20)
            };

            var lblTitle = new Label
            {
                Text = "HÓA ĐƠN ĐẶT HÀNG",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(20, 20),
                Size = new Size(400, 30),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblInfo = new Label
            {
                Text = $"Khách hàng: {bill.UserName}\n" +
                       $"Ngày đặt: {bill.FoundedDate:dd/MM/yyyy HH:mm}\n" +
                       $"Trạng thái: {bill.Status}",
                Font = new Font("Segoe UI", 10),
                Location = new Point(20, 60),
                Size = new Size(400, 60)
            };

            var dgvBill = new DataGridView
            {
                Location = new Point(20, 130),
                Size = new Size(440, 150),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true
            };
            dgvBill.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { HeaderText = "Sản phẩm", Name = "Product", Width = 200 },
                new DataGridViewTextBoxColumn { HeaderText = "Số lượng", Name = "Quantity", Width = 80 },
                new DataGridViewTextBoxColumn { HeaderText = "Đơn giá", Name = "UnitPrice", Width = 100 },
                new DataGridViewTextBoxColumn { HeaderText = "Thành tiền", Name = "Total", Width = 100 }
            });

            foreach (var item in selectedItems)
            {
                dgvBill.Rows.Add(item.ProductName, item.Quantity, item.UnitPrice.ToString("N0") + " VNĐ", item.TotalPrice.ToString("N0") + " VNĐ");
            }

            var lblTotal = new Label
            {
                Text = $"TỔNG CỘNG: {bill.PriceTotal:N0} VNĐ",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(20, 290),
                Size = new Size(400, 30),
                TextAlign = ContentAlignment.MiddleRight
            };

            var btnClose = new Button
            {
                Text = "Đóng",
                Location = new Point(380, 330),
                Size = new Size(80, 30),
                BackColor = Color.FromArgb(99, 102, 241),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnClose.Click += (s, e) => billForm.Close();

            panel.Controls.AddRange(new Control[] { lblTitle, lblInfo, dgvBill, lblTotal, btnClose });
            billForm.Controls.Add(panel);

            billForm.ShowDialog();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Event handlers cho DataGridView formatting
        private void DgvFood_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                e.CellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
                e.CellStyle.ForeColor = System.Drawing.Color.White;
                e.CellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
                e.CellStyle.SelectionForeColor = System.Drawing.Color.White;
            }
        }

        private void DgvDrink_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                e.CellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
                e.CellStyle.ForeColor = System.Drawing.Color.White;
                e.CellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
                e.CellStyle.SelectionForeColor = System.Drawing.Color.White;
            }
        }

        private void DgvCard_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                e.CellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
                e.CellStyle.ForeColor = System.Drawing.Color.White;
                e.CellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
                e.CellStyle.SelectionForeColor = System.Drawing.Color.White;
            }
        }

        private void DgvOrder_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                e.CellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
                e.CellStyle.ForeColor = System.Drawing.Color.White;
                e.CellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
                e.CellStyle.SelectionForeColor = System.Drawing.Color.White;
            }
        }
    }

    // Class để lưu thông tin sản phẩm trong đơn hàng
    public class OrderItem
    {
        public int ProductID { get; set; }
        public string ProductType { get; set; }
        public string ProductName { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
