using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyPhongNet.DTO;
using QuanLyPhongNet.BUS;
using QuanLyPhongNet.Common;

namespace QuanLyPhongNet
{
    public partial class ReportGUI : Form
    {
        private NetRoomReader objReader;
        private QuanLyPhongNetDbContext dbContext;

        public ReportGUI()
        {
            InitializeComponent();
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            try
            {
                objReader = new NetRoomReader(Program.DbContext);
                dbContext = Program.DbContext;
                
                // Khởi tạo các control
                InitializeReportControls();
                
                // Load dữ liệu ban đầu
                LoadInitialData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khởi tạo form báo cáo: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeReportControls()
        {
            // Cấu hình DateTimePicker
            dtpFromDate.Value = DateTime.Now.AddDays(-30); // Mặc định 30 ngày trước
            dtpToDate.Value = DateTime.Now;
            
            // Cấu hình ComboBox loại báo cáo
            cboReportType.Items.Clear();
            cboReportType.Items.AddRange(new string[] 
            { 
                "Báo cáo theo máy tính", 
                "Báo cáo theo ngày", 
                "Báo cáo theo tháng",
                "Báo cáo tổng hợp"
            });
            cboReportType.SelectedIndex = 0;
            
            // Cấu hình ComboBox máy tính
            LoadComputerList();
            
            // Cấu hình DataGridView
            ConfigureDataGridView();
        }

        private void LoadComputerList()
        {
            try
            {
                var clients = objReader.GetAllClient();
                cboComputer.Items.Clear();
                cboComputer.Items.Add("Tất cả máy tính");
                
                if (clients != null && clients.Count > 0)
                {
                    foreach (var client in clients)
                    {
                        cboComputer.Items.Add(client.ClientName);
                    }
                }
                
                cboComputer.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi tải danh sách máy tính: {ex.Message}");
            }
        }

        private void ConfigureDataGridView()
        {
            dgvReport.AutoGenerateColumns = false;
            dgvReport.Columns.Clear();
            
            // Thêm các cột cho báo cáo
            dgvReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ComputerName",
                HeaderText = "Tên Máy Tính",
                DataPropertyName = "ComputerName",
                Width = 150
            });
            
            dgvReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Date",
                HeaderText = "Ngày",
                DataPropertyName = "Date",
                Width = 100
            });
            
            dgvReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "StartTime",
                HeaderText = "Giờ Bắt Đầu",
                DataPropertyName = "StartTime",
                Width = 100
            });
            
            dgvReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "EndTime",
                HeaderText = "Giờ Kết Thúc",
                DataPropertyName = "EndTime",
                Width = 100
            });
            
            dgvReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "PlayTime",
                HeaderText = "Thời Gian Chơi (Giờ)",
                DataPropertyName = "PlayTime",
                Width = 120
            });
            
            dgvReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "HourlyRate",
                HeaderText = "Giá/Giờ",
                DataPropertyName = "HourlyRate",
                Width = 100
            });
            
            dgvReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "GameFee",
                HeaderText = "Tiền Chơi Game",
                DataPropertyName = "GameFee",
                Width = 120
            });
            
            dgvReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ServiceFee",
                HeaderText = "Tiền Dịch Vụ",
                DataPropertyName = "ServiceFee",
                Width = 120
            });
            
            dgvReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TotalAmount",
                HeaderText = "Tổng Tiền",
                DataPropertyName = "TotalAmount",
                Width = 120
            });
            
            dgvReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "UserName",
                HeaderText = "Người Chơi",
                DataPropertyName = "UserName",
                Width = 120
            });
        }

        private void LoadInitialData()
        {
            try
            {
                // Load báo cáo mặc định (30 ngày gần nhất)
                GenerateReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu ban đầu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            try
            {
                GenerateReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tạo báo cáo: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerateReport()
        {
            try
            {
                DateTime fromDate = dtpFromDate.Value.Date;
                DateTime toDate = dtpToDate.Value.Date.AddDays(1).AddSeconds(-1); // Đến cuối ngày
                string reportType = cboReportType.SelectedItem?.ToString() ?? "";
                string computerName = cboComputer.SelectedItem?.ToString() ?? "";
                
                if (string.IsNullOrEmpty(reportType))
                {
                    MessageBox.Show("Vui lòng chọn loại báo cáo!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                
                var reportData = new List<ReportData>();
                
                switch (reportType)
                {
                    case "Báo cáo theo máy tính":
                        reportData = GenerateComputerReport(fromDate, toDate, computerName);
                        break;
                    case "Báo cáo theo ngày":
                        reportData = GenerateDailyReport(fromDate, toDate, computerName);
                        break;
                    case "Báo cáo theo tháng":
                        reportData = GenerateMonthlyReport(fromDate, toDate, computerName);
                        break;
                    case "Báo cáo tổng hợp":
                        reportData = GenerateSummaryReport(fromDate, toDate, computerName);
                        break;
                }
                
                // Hiển thị dữ liệu
                DisplayReportData(reportData);
                
                // Hiển thị thống kê tổng hợp
                DisplaySummaryStatistics(reportData);
                
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tạo báo cáo: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<ReportData> GenerateComputerReport(DateTime fromDate, DateTime toDate, string computerName)
        {
            var reportData = new List<ReportData>();
            
            try
            {
                // Lấy dữ liệu từ bảng Bills và GameSessions
                var query = from b in dbContext.Bills
                           join gs in dbContext.GameSessions on b.ClientID equals gs.ClientID into gameSessions
                           from gs in gameSessions.DefaultIfEmpty()
                           where b.FoundedDate >= fromDate && b.FoundedDate <= toDate
                           select new
                           {
                               ComputerName = gs != null ? gs.ClientName : "Không xác định",
                               Date = b.FoundedDate.Date,
                               StartTime = gs != null ? gs.StartTime : (DateTime?)null,
                               EndTime = gs != null ? gs.EndTime : (DateTime?)null,
                               PlayTime = gs != null ? gs.CalculatePlayTime() : 0,
                               HourlyRate = gs != null ? gs.HourlyRate : 0,
                               GameFee = gs != null ? gs.CalculateGameFee() : 0,
                               ServiceFee = gs != null ? gs.CalculateServiceFee() : 0,
                               TotalAmount = b.PriceTotal,
                               UserName = b.UserName
                           };

                // Lọc theo máy tính nếu có chọn
                if (!string.IsNullOrEmpty(computerName) && computerName != "Tất cả máy tính")
                {
                    query = query.Where(x => x.ComputerName == computerName);
                }

                var results = query.ToList();
                
                foreach (var item in results)
                {
                    reportData.Add(new ReportData
                    {
                        ComputerName = item.ComputerName,
                        Date = item.Date,
                        StartTime = item.StartTime,
                        EndTime = item.EndTime,
                        PlayTime = item.PlayTime,
                        HourlyRate = item.HourlyRate,
                        GameFee = item.GameFee,
                        ServiceFee = item.ServiceFee,
                        TotalAmount = item.TotalAmount,
                        UserName = item.UserName
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi tạo báo cáo theo máy tính: {ex.Message}");
            }
            
            return reportData;
        }

        private List<ReportData> GenerateDailyReport(DateTime fromDate, DateTime toDate, string computerName)
        {
            var reportData = new List<ReportData>();
            
            try
            {
                var query = from b in dbContext.Bills
                           join gs in dbContext.GameSessions on b.ClientID equals gs.ClientID into gameSessions
                           from gs in gameSessions.DefaultIfEmpty()
                           where b.FoundedDate >= fromDate && b.FoundedDate <= toDate
                           group new { b, gs } by b.FoundedDate.Date into g
                           select new
                           {
                               Date = g.Key,
                               ComputerName = computerName == "Tất cả máy tính" ? "Tổng hợp" : computerName,
                               StartTime = (DateTime?)null,
                               EndTime = (DateTime?)null,
                               PlayTime = g.Sum(x => x.gs != null ? x.gs.CalculatePlayTime() : 0),
                               HourlyRate = g.Average(x => x.gs != null ? x.gs.HourlyRate : 0),
                               GameFee = g.Sum(x => x.gs != null ? x.gs.CalculateGameFee() : 0),
                               ServiceFee = g.Sum(x => x.gs != null ? x.gs.CalculateServiceFee() : 0),
                               TotalAmount = g.Sum(x => x.b.PriceTotal),
                               UserName = "Tổng hợp"
                           };

                var results = query.ToList();
                
                foreach (var item in results)
                {
                    reportData.Add(new ReportData
                    {
                        ComputerName = item.ComputerName,
                        Date = item.Date,
                        StartTime = item.StartTime,
                        EndTime = item.EndTime,
                        PlayTime = item.PlayTime,
                        HourlyRate = item.HourlyRate,
                        GameFee = item.GameFee,
                        ServiceFee = item.ServiceFee,
                        TotalAmount = item.TotalAmount,
                        UserName = item.UserName
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi tạo báo cáo theo ngày: {ex.Message}");
            }
            
            return reportData;
        }

        private List<ReportData> GenerateMonthlyReport(DateTime fromDate, DateTime toDate, string computerName)
        {
            var reportData = new List<ReportData>();
            
            try
            {
                var query = from b in dbContext.Bills
                           join gs in dbContext.GameSessions on b.ClientID equals gs.ClientID into gameSessions
                           from gs in gameSessions.DefaultIfEmpty()
                           where b.FoundedDate >= fromDate && b.FoundedDate <= toDate
                           group new { b, gs } by new { Month = b.FoundedDate.Month, Year = b.FoundedDate.Year } into g
                           select new
                           {
                               Date = new DateTime(g.Key.Year, g.Key.Month, 1),
                               ComputerName = computerName == "Tất cả máy tính" ? "Tổng hợp" : computerName,
                               StartTime = (DateTime?)null,
                               EndTime = (DateTime?)null,
                               PlayTime = g.Sum(x => x.gs != null ? x.gs.CalculatePlayTime() : 0),
                               HourlyRate = g.Average(x => x.gs != null ? x.gs.HourlyRate : 0),
                               GameFee = g.Sum(x => x.gs != null ? x.gs.CalculateGameFee() : 0),
                               ServiceFee = g.Sum(x => x.gs != null ? x.gs.CalculateServiceFee() : 0),
                               TotalAmount = g.Sum(x => x.b.PriceTotal),
                               UserName = "Tổng hợp"
                           };

                var results = query.ToList();
                
                foreach (var item in results)
                {
                    reportData.Add(new ReportData
                    {
                        ComputerName = item.ComputerName,
                        Date = item.Date,
                        StartTime = item.StartTime,
                        EndTime = item.EndTime,
                        PlayTime = item.PlayTime,
                        HourlyRate = item.HourlyRate,
                        GameFee = item.GameFee,
                        ServiceFee = item.ServiceFee,
                        TotalAmount = item.TotalAmount,
                        UserName = item.UserName
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi tạo báo cáo theo tháng: {ex.Message}");
            }
            
            return reportData;
        }

        private List<ReportData> GenerateSummaryReport(DateTime fromDate, DateTime toDate, string computerName)
        {
            var reportData = new List<ReportData>();
            
            try
            {
                // Tổng hợp theo máy tính
                var computerSummary = from b in dbContext.Bills
                                    join gs in dbContext.GameSessions on b.ClientID equals gs.ClientID into gameSessions
                                    from gs in gameSessions.DefaultIfEmpty()
                                    where b.FoundedDate >= fromDate && b.FoundedDate <= toDate
                                    group new { b, gs } by gs != null ? gs.ClientName : "Không xác định" into g
                                    select new
                                    {
                                        ComputerName = g.Key,
                                        Date = fromDate.Date,
                                        StartTime = (DateTime?)null,
                                        EndTime = (DateTime?)null,
                                        PlayTime = g.Sum(x => x.gs != null ? x.gs.CalculatePlayTime() : 0),
                                        HourlyRate = g.Average(x => x.gs != null ? x.gs.HourlyRate : 0),
                                        GameFee = g.Sum(x => x.gs != null ? x.gs.CalculateGameFee() : 0),
                                        ServiceFee = g.Sum(x => x.gs != null ? x.gs.CalculateServiceFee() : 0),
                                        TotalAmount = g.Sum(x => x.b.PriceTotal),
                                        UserName = "Tổng hợp"
                                    };

                var results = computerSummary.ToList();
                
                foreach (var item in results)
                {
                    reportData.Add(new ReportData
                    {
                        ComputerName = item.ComputerName,
                        Date = item.Date,
                        StartTime = item.StartTime,
                        EndTime = item.EndTime,
                        PlayTime = item.PlayTime,
                        HourlyRate = item.HourlyRate,
                        GameFee = item.GameFee,
                        ServiceFee = item.ServiceFee,
                        TotalAmount = item.TotalAmount,
                        UserName = item.UserName
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi tạo báo cáo tổng hợp: {ex.Message}");
            }
            
            return reportData;
        }

        private void DisplayReportData(List<ReportData> reportData)
        {
            try
            {
                dgvReport.DataSource = reportData;
                
                // Cập nhật tổng số bản ghi
                lblTotalRecords.Text = $"Tổng số bản ghi: {reportData.Count}";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi hiển thị dữ liệu báo cáo: {ex.Message}");
            }
        }

        private void DisplaySummaryStatistics(List<ReportData> reportData)
        {
            try
            {
                if (reportData.Count == 0) return;
                
                decimal totalRevenue = reportData.Sum(r => r.TotalAmount);
                decimal totalGameFee = reportData.Sum(r => r.GameFee);
                decimal totalServiceFee = reportData.Sum(r => r.ServiceFee);
                decimal totalPlayTime = reportData.Sum(r => r.PlayTime);
                decimal avgHourlyRate = reportData.Average(r => r.HourlyRate);
                
                lblTotalRevenue.Text = $"Tổng doanh thu: {totalRevenue:N0} VNĐ";
                lblTotalGameFee.Text = $"Tổng tiền game: {totalGameFee:N0} VNĐ";
                lblTotalServiceFee.Text = $"Tổng tiền dịch vụ: {totalServiceFee:N0} VNĐ";
                lblTotalPlayTime.Text = $"Tổng thời gian chơi: {totalPlayTime:F2} giờ";
                lblAvgHourlyRate.Text = $"Giá giờ trung bình: {avgHourlyRate:N0} VNĐ/giờ";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi hiển thị thống kê: {ex.Message}");
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                ExportToExcel();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xuất báo cáo: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportToExcel()
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "Excel Files (*.xlsx)|*.xlsx";
                saveDialog.FileName = $"BaoCao_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                
                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    // Tạo file Excel đơn giản
                    StringBuilder csv = new StringBuilder();
                    
                    // Header
                    csv.AppendLine("Tên Máy Tính,Ngày,Giờ Bắt Đầu,Giờ Kết Thúc,Thời Gian Chơi (Giờ),Giá/Giờ,Tiền Chơi Game,Tiền Dịch Vụ,Tổng Tiền,Người Chơi");
                    
                    // Data
                    foreach (DataGridViewRow row in dgvReport.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            csv.AppendLine($"{row.Cells["ComputerName"].Value}," +
                                          $"{row.Cells["Date"].Value}," +
                                          $"{row.Cells["StartTime"].Value}," +
                                          $"{row.Cells["EndTime"].Value}," +
                                          $"{row.Cells["PlayTime"].Value}," +
                                          $"{row.Cells["HourlyRate"].Value}," +
                                          $"{row.Cells["GameFee"].Value}," +
                                          $"{row.Cells["ServiceFee"].Value}," +
                                          $"{row.Cells["TotalAmount"].Value}," +
                                          $"{row.Cells["UserName"].Value}");
                        }
                    }
                    
                    // Lưu file
                    System.IO.File.WriteAllText(saveDialog.FileName.Replace(".xlsx", ".csv"), csv.ToString(), Encoding.UTF8);
                    
                    MessageBox.Show($"Đã xuất báo cáo thành công!\nFile: {saveDialog.FileName.Replace(".xlsx", ".csv")}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xuất báo cáo: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                PrintReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi in báo cáo: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PrintReport()
        {
            try
            {
                PrintDialog printDialog = new PrintDialog();
                PrintDocument printDocument = new PrintDocument();
                
                printDocument.PrintPage += (sender, e) =>
                {
                    // In tiêu đề
                    Font titleFont = new Font("Arial", 16, FontStyle.Bold);
                    Font headerFont = new Font("Arial", 10, FontStyle.Bold);
                    Font dataFont = new Font("Arial", 9);
                    
                    float yPos = 50;
                    float leftMargin = 50;
                    
                    // Tiêu đề báo cáo
                    e.Graphics.DrawString("BÁO CÁO QUẢN LÝ PHÒNG NET", titleFont, Brushes.Black, leftMargin, yPos);
                    yPos += 30;
                    
                    // Thông tin thời gian
                    e.Graphics.DrawString($"Từ ngày: {dtpFromDate.Value:dd/MM/yyyy} - Đến ngày: {dtpToDate.Value:dd/MM/yyyy}", dataFont, Brushes.Black, leftMargin, yPos);
                    yPos += 20;
                    
                    // Loại báo cáo
                    e.Graphics.DrawString($"Loại báo cáo: {cboReportType.SelectedItem}", dataFont, Brushes.Black, leftMargin, yPos);
                    yPos += 30;
                    
                    // In dữ liệu
                    if (dgvReport.Rows.Count > 0)
                    {
                        // Header
                        string[] headers = { "Máy tính", "Ngày", "Thời gian", "Tiền game", "Tiền DV", "Tổng tiền" };
                        float[] columnWidths = { 100, 80, 80, 80, 80, 80 };
                        
                        for (int i = 0; i < headers.Length; i++)
                        {
                            e.Graphics.DrawString(headers[i], headerFont, Brushes.Black, leftMargin + i * 100, yPos);
                        }
                        yPos += 20;
                        
                        // Data
                        int rowCount = 0;
                        foreach (DataGridViewRow row in dgvReport.Rows)
                        {
                            if (rowCount >= 20) break; // Giới hạn số dòng in
                            
                            if (!row.IsNewRow)
                            {
                                e.Graphics.DrawString($"{row.Cells["ComputerName"].Value}", dataFont, Brushes.Black, leftMargin, yPos);
                                e.Graphics.DrawString($"{row.Cells["Date"].Value:dd/MM}", dataFont, Brushes.Black, leftMargin + 100, yPos);
                                e.Graphics.DrawString($"{row.Cells["PlayTime"].Value:F1}h", dataFont, Brushes.Black, leftMargin + 200, yPos);
                                e.Graphics.DrawString($"{row.Cells["GameFee"].Value:N0}", dataFont, Brushes.Black, leftMargin + 300, yPos);
                                e.Graphics.DrawString($"{row.Cells["ServiceFee"].Value:N0}", dataFont, Brushes.Black, leftMargin + 400, yPos);
                                e.Graphics.DrawString($"{row.Cells["TotalAmount"].Value:N0}", dataFont, Brushes.Black, leftMargin + 500, yPos);
                                
                                yPos += 15;
                                rowCount++;
                            }
                        }
                    }
                };
                
                printDialog.Document = printDocument;
                if (printDialog.ShowDialog() == DialogResult.OK)
                {
                    printDocument.Print();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi in báo cáo: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            // Quay về OptionGUI
            OptionGUI frmOption = new OptionGUI();
            this.Hide();
            frmOption.ShowDialog();
            this.Close();
        }
    }

    // Class dữ liệu báo cáo
    public class ReportData
    {
        public string ComputerName { get; set; }
        public DateTime Date { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public decimal PlayTime { get; set; }
        public decimal HourlyRate { get; set; }
        public decimal GameFee { get; set; }
        public decimal ServiceFee { get; set; }
        public decimal TotalAmount { get; set; }
        public string UserName { get; set; }
    }
}
