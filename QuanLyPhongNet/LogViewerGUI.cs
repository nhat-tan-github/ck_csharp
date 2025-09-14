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
using QuanLyPhongNet.DAO;

namespace QuanLyPhongNet
{
    public partial class LogViewerGUI : Form
    {
        private string logType; // "BILLS" hoặc "GAMESESSIONS"
        private ProcessBill processBill;
        private ProcessGameSession processGameSession;

        public LogViewerGUI(string type)
        {
            InitializeComponent();
            logType = type;
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            try
            {
                processBill = new ProcessBill(Program.DbContext);
                processGameSession = new ProcessGameSession(Program.DbContext);
                
                if (logType == "BILLS")
                {
                    this.Text = "Nhật ký giao dịch - Bills";
                    lblTitle.Text = "NHẬT KÝ GIAO DỊCH";
                    LoadBillsData();
                }
                else if (logType == "GAMESESSIONS")
                {
                    this.Text = "Nhật ký hệ thống - GameSessions";
                    lblTitle.Text = "NHẬT KÝ HỆ THỐNG";
                    LoadGameSessionsData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khởi tạo: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadBillsData()
        {
            try
            {
                // Định nghĩa columns cho Bills
                drgvLogs.Columns.Clear();
                drgvLogs.Columns.AddRange(new DataGridViewColumn[]
                {
                    new DataGridViewTextBoxColumn { HeaderText = "Bill ID", Name = "BillID", Width = 80 },
                    new DataGridViewTextBoxColumn { HeaderText = "Người dùng", Name = "UserName", Width = 150 },
                    new DataGridViewTextBoxColumn { HeaderText = "Ngày tạo", Name = "FoundedDate", Width = 150 },
                    new DataGridViewTextBoxColumn { HeaderText = "Tổng tiền", Name = "PriceTotal", Width = 120 },
                    new DataGridViewTextBoxColumn { HeaderText = "Trạng thái", Name = "Status", Width = 100 },
                    new DataGridViewTextBoxColumn { HeaderText = "Ghi chú", Name = "Notes", Width = 200 }
                });

                var bills = processBill.LoadAllBills();
                Console.WriteLine($"Debug: Loaded {bills.Count} Bills");
                
                drgvLogs.Rows.Clear();
                
                foreach (var bill in bills.OrderByDescending(b => b.FoundedDate))
                {
                    Console.WriteLine($"Debug: Adding bill {bill.BillID} - {bill.UserName}");
                    drgvLogs.Rows.Add(
                        bill.BillID,
                        bill.UserName ?? "Khách vãng lai",
                        bill.FoundedDate.ToString("dd/MM/yyyy HH:mm"),
                        bill.PriceTotal.ToString("N0") + " VNĐ",
                        bill.Status ?? "UNKNOWN",
                        bill.Notes ?? ""
                    );
                }
                
                lblCount.Text = $"Tổng số: {bills.Count} giao dịch";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Debug: Error loading Bills: {ex.Message}");
                MessageBox.Show($"Lỗi khi tải dữ liệu Bills: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadGameSessionsData()
        {
            try
            {
                // Định nghĩa columns cho GameSessions
                drgvLogs.Columns.Clear();
                drgvLogs.Columns.AddRange(new DataGridViewColumn[]
                {
                    new DataGridViewTextBoxColumn { HeaderText = "Session ID", Name = "SessionID", Width = 80 },
                    new DataGridViewTextBoxColumn { HeaderText = "Người chơi", Name = "UserName", Width = 150 },
                    new DataGridViewTextBoxColumn { HeaderText = "Máy tính", Name = "ClientName", Width = 100 },
                    new DataGridViewTextBoxColumn { HeaderText = "Bắt đầu", Name = "StartTime", Width = 150 },
                    new DataGridViewTextBoxColumn { HeaderText = "Kết thúc", Name = "EndTime", Width = 150 },
                    new DataGridViewTextBoxColumn { HeaderText = "Tổng tiền", Name = "TotalAmount", Width = 120 },
                    new DataGridViewTextBoxColumn { HeaderText = "Trạng thái", Name = "Status", Width = 100 }
                });

                var sessions = processGameSession.LoadAllGameSessions();
                Console.WriteLine($"Debug: Loaded {sessions.Count} GameSessions");
                
                drgvLogs.Rows.Clear();
                
                foreach (var session in sessions.OrderByDescending(s => s.StartTime))
                {
                    Console.WriteLine($"Debug: Adding session {session.SessionID} - {session.UserName}");
                    drgvLogs.Rows.Add(
                        session.SessionID,
                        session.UserName ?? "Khách vãng lai",
                        session.ClientName ?? "Unknown",
                        session.StartTime.ToString("dd/MM/yyyy HH:mm"),
                        session.EndTime?.ToString("dd/MM/yyyy HH:mm") ?? "Đang chơi",
                        session.TotalAmount.ToString("N0") + " VNĐ",
                        session.Status ?? "UNKNOWN"
                    );
                }
                
                lblCount.Text = $"Tổng số: {sessions.Count} phiên chơi";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Debug: Error loading GameSessions: {ex.Message}");
                MessageBox.Show($"Lỗi khi tải dữ liệu GameSessions: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            if (logType == "BILLS")
            {
                LoadBillsData();
            }
            else if (logType == "GAMESESSIONS")
            {
                LoadGameSessionsData();
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void DrgvLogs_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                if (logType == "BILLS")
                {
                    // Hiển thị chi tiết Bill
                    int billID = Convert.ToInt32(drgvLogs.Rows[e.RowIndex].Cells[0].Value);
                    ShowBillDetails(billID);
                }
                else if (logType == "GAMESESSIONS")
                {
                    // Hiển thị chi tiết GameSession
                    int sessionID = Convert.ToInt32(drgvLogs.Rows[e.RowIndex].Cells[0].Value);
                    ShowGameSessionDetails(sessionID);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi hiển thị chi tiết: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowBillDetails(int billID)
        {
            try
            {
                var bill = processBill.LoadAllBills().FirstOrDefault(b => b.BillID == billID);
                if (bill == null)
                {
                    MessageBox.Show("Không tìm thấy thông tin bill!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var billDetails = processBill.LoadBillDetailsByBillID(billID);
                
                string details = $"=== CHI TIẾT BILL #{billID} ===\n\n";
                details += $"Người dùng: {bill.UserName ?? "Khách vãng lai"}\n";
                details += $"Ngày tạo: {bill.FoundedDate:dd/MM/yyyy HH:mm:ss}\n";
                details += $"Tổng tiền: {bill.PriceTotal:N0} VNĐ\n";
                details += $"Trạng thái: {bill.Status}\n";
                details += $"Ghi chú: {bill.Notes ?? "Không có"}\n\n";
                
                if (billDetails.Any())
                {
                    details += "=== CHI TIẾT DỊCH VỤ ===\n";
                    foreach (var detail in billDetails)
                    {
                        details += $"• {detail.ProductType}: {detail.Quantity} x {detail.UnitPrice:N0} = {detail.TotalPrice:N0} VNĐ\n";
                    }
                }
                else
                {
                    details += "Không có chi tiết dịch vụ.";
                }

                MessageBox.Show(details, $"Chi tiết Bill #{billID}", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi hiển thị chi tiết bill: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowGameSessionDetails(int sessionID)
        {
            try
            {
                var session = processGameSession.LoadAllGameSessions().FirstOrDefault(s => s.SessionID == sessionID);
                if (session == null)
                {
                    MessageBox.Show("Không tìm thấy thông tin phiên chơi!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string details = $"=== CHI TIẾT PHIÊN CHƠI #{sessionID} ===\n\n";
                details += $"Người chơi: {session.UserName ?? "Khách vãng lai"}\n";
                details += $"Máy tính: {session.ClientName}\n";
                details += $"Thời gian bắt đầu: {session.StartTime:dd/MM/yyyy HH:mm:ss}\n";
                details += $"Thời gian kết thúc: {session.EndTime?.ToString("dd/MM/yyyy HH:mm:ss") ?? "Đang chơi"}\n";
                details += $"Thời gian chơi: {session.CalculatePlayTime():F2} giờ\n";
                details += $"Giá giờ: {session.HourlyRate:N0} VNĐ/giờ\n";
                details += $"Tổng tiền: {session.TotalAmount:N0} VNĐ\n";
                details += $"Trạng thái: {session.Status}\n";

                MessageBox.Show(details, $"Chi tiết Phiên chơi #{sessionID}", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi hiển thị chi tiết phiên chơi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
