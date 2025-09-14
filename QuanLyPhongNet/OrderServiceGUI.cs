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
    public partial class OrderServiceGUI : Form
    {
        private NetRoomReader objReader;
        private NetRoomWriter objWriter;
        private ProcessBill processBill;
        private List<ServiceOrder> currentOrders;
        private string currentUserName;
        private int? currentClientID;

        public OrderServiceGUI(string userName = "", int? clientID = null)
        {
            InitializeComponent();
            currentUserName = userName;
            currentClientID = clientID;
            currentOrders = new List<ServiceOrder>();
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            try
            {
                objReader = new NetRoomReader(Program.DbContext);
                objWriter = new NetRoomWriter(Program.DbContext);
                processBill = new ProcessBill(Program.DbContext);
                
                // Hiển thị thông tin người dùng
                if (!string.IsNullOrEmpty(currentUserName))
                {
                    lblName.Text = $"Khách hàng: {currentUserName}";
                }
                else
                {
                    lblName.Text = "Khách hàng: Khách vãng lai";
                }
                
                LoadAllProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khởi tạo: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }    

        private void OrderServiceGUILoadEventHandler(object sender, EventArgs e)
        {
            this.Location = new Point(400, 200);
            this.Text = "Đặt hàng dịch vụ";
        }
        
        private void LoadAllProducts()
        {
            try
            {
                // Tạo form đặt hàng đơn giản với dữ liệu thật
                var orderForm = new Form
                {
                    Text = "Đặt hàng dịch vụ",
                    Size = new Size(600, 500),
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
                    Text = $"Đặt hàng cho: {currentUserName}",
                    Font = new Font("Segoe UI", 14, FontStyle.Bold),
                    Location = new Point(20, 20),
                    Size = new Size(500, 30)
                };

                var tabControl = new TabControl
                {
                    Location = new Point(20, 60),
                    Size = new Size(540, 300)
                };

                // Tab Đồ ăn
                var tabFood = new TabPage("🍽️ Đồ ăn");
                var dgvFood = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    ReadOnly = true
                };
                dgvFood.Columns.AddRange(new DataGridViewColumn[]
                {
                    new DataGridViewTextBoxColumn { HeaderText = "Tên món", Name = "Name", Width = 200 },
                    new DataGridViewTextBoxColumn { HeaderText = "Giá", Name = "Price", Width = 100 },
                    new DataGridViewTextBoxColumn { HeaderText = "Đơn vị", Name = "Unit", Width = 80 },
                    new DataGridViewTextBoxColumn { HeaderText = "Tồn kho", Name = "Stock", Width = 80 }
                });
                tabFood.Controls.Add(dgvFood);

                // Tab Nước uống
                var tabDrink = new TabPage("🥤 Nước uống");
                var dgvDrink = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    ReadOnly = true
                };
                dgvDrink.Columns.AddRange(new DataGridViewColumn[]
                {
                    new DataGridViewTextBoxColumn { HeaderText = "Tên đồ uống", Name = "Name", Width = 200 },
                    new DataGridViewTextBoxColumn { HeaderText = "Giá", Name = "Price", Width = 100 },
                    new DataGridViewTextBoxColumn { HeaderText = "Đơn vị", Name = "Unit", Width = 80 },
                    new DataGridViewTextBoxColumn { HeaderText = "Tồn kho", Name = "Stock", Width = 80 }
                });
                tabDrink.Controls.Add(dgvDrink);

                // Tab Thẻ game
                var tabCard = new TabPage("🎮 Thẻ game");
                var dgvCard = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    ReadOnly = true
                };
                dgvCard.Columns.AddRange(new DataGridViewColumn[]
                {
                    new DataGridViewTextBoxColumn { HeaderText = "Tên thẻ", Name = "Name", Width = 200 },
                    new DataGridViewTextBoxColumn { HeaderText = "Giá", Name = "Price", Width = 100 },
                    new DataGridViewTextBoxColumn { HeaderText = "Đơn vị", Name = "Unit", Width = 80 },
                    new DataGridViewTextBoxColumn { HeaderText = "Tồn kho", Name = "Stock", Width = 80 }
                });
                tabCard.Controls.Add(dgvCard);

                tabControl.TabPages.AddRange(new TabPage[] { tabFood, tabDrink, tabCard });

                // Load dữ liệu
                LoadFoodsToGrid(dgvFood);
                LoadDrinksToGrid(dgvDrink);
                LoadCardsToGrid(dgvCard);

                // Buttons
                var btnOrder = new Button
                {
                    Text = "Đặt hàng",
                    Location = new Point(400, 380),
                    Size = new Size(80, 30),
                    BackColor = Color.Green,
                    ForeColor = Color.White
                };
                btnOrder.Click += (s, e) => {
                    MessageBox.Show("Đơn hàng đã được ghi nhận!\nNhân viên sẽ liên hệ với bạn sớm nhất.", 
                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    orderForm.Close();
                };

                var btnCancel = new Button
                {
                    Text = "Hủy",
                    Location = new Point(490, 380),
                    Size = new Size(70, 30),
                    BackColor = Color.Red,
                    ForeColor = Color.White
                };
                btnCancel.Click += (s, e) => orderForm.Close();

                panel.Controls.AddRange(new Control[] { lblTitle, tabControl, btnOrder, btnCancel });
                orderForm.Controls.Add(panel);

                orderForm.ShowDialog();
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
                    dgv.Rows.Add(food.Name, food.PriceUnit.ToString("N0") + " VNĐ", food.UnitLot, food.InventoryNumber);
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
                    dgv.Rows.Add(drink.Name, drink.PriceUnit.ToString("N0") + " VNĐ", drink.UnitLot, drink.InventoryNumber);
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
                    dgv.Rows.Add(card.Name, card.PriceUnit.ToString("N0") + " VNĐ", card.UnitLot, card.InventoryNumber);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi load cards: {ex.Message}");
            }
        }


        private void CancelClickEventHandler(object sender, EventArgs e)
        {
            this.Close();
        }

        private void OKClickEventHandler(object sender, EventArgs e)
        {
            MessageBox.Show("Đơn hàng đã được ghi nhận!\nNhân viên sẽ liên hệ với bạn sớm nhất.", 
                "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}

