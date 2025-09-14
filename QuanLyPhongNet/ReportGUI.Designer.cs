using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyPhongNet
{
    partial class ReportGUI
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReportGUI));
            
            // Form
            this.Text = "Báo Cáo Quản Lý Phòng Net";
            this.Size = new System.Drawing.Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            
            // Panel chính
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelMain.Dock = DockStyle.Fill;
            this.panelMain.Padding = new Padding(10);
            
            // Panel điều khiển
            this.panelControl = new System.Windows.Forms.Panel();
            this.panelControl.Size = new Size(1160, 120);
            this.panelControl.Location = new Point(10, 10);
            this.panelControl.BorderStyle = BorderStyle.FixedSingle;
            
            // Label và control cho từ ngày
            this.lblFromDate = new System.Windows.Forms.Label();
            this.lblFromDate.Text = "Từ ngày:";
            this.lblFromDate.Location = new Point(20, 20);
            this.lblFromDate.Size = new Size(80, 20);
            
            this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
            this.dtpFromDate.Location = new Point(100, 20);
            this.dtpFromDate.Size = new Size(120, 20);
            this.dtpFromDate.Format = DateTimePickerFormat.Short;
            
            // Label và control cho đến ngày
            this.lblToDate = new System.Windows.Forms.Label();
            this.lblToDate.Text = "Đến ngày:";
            this.lblToDate.Location = new Point(240, 20);
            this.lblToDate.Size = new Size(80, 20);
            
            this.dtpToDate = new System.Windows.Forms.DateTimePicker();
            this.dtpToDate.Location = new Point(320, 20);
            this.dtpToDate.Size = new Size(120, 20);
            this.dtpToDate.Format = DateTimePickerFormat.Short;
            
            // Label và control cho loại báo cáo
            this.lblReportType = new System.Windows.Forms.Label();
            this.lblReportType.Text = "Loại báo cáo:";
            this.lblReportType.Location = new Point(20, 60);
            this.lblReportType.Size = new Size(80, 20);
            
            this.cboReportType = new System.Windows.Forms.ComboBox();
            this.cboReportType.Location = new Point(100, 60);
            this.cboReportType.Size = new Size(150, 20);
            this.cboReportType.DropDownStyle = ComboBoxStyle.DropDownList;
            
            // Label và control cho máy tính
            this.lblComputer = new System.Windows.Forms.Label();
            this.lblComputer.Text = "Máy tính:";
            this.lblComputer.Location = new Point(270, 60);
            this.lblComputer.Size = new Size(80, 20);
            
            this.cboComputer = new System.Windows.Forms.ComboBox();
            this.cboComputer.Location = new Point(350, 60);
            this.cboComputer.Size = new Size(150, 20);
            this.cboComputer.DropDownStyle = ComboBoxStyle.DropDownList;
            
            // Nút tạo báo cáo
            this.btnGenerateReport = new System.Windows.Forms.Button();
            this.btnGenerateReport.Text = "Tạo Báo Cáo";
            this.btnGenerateReport.Location = new Point(520, 20);
            this.btnGenerateReport.Size = new Size(100, 30);
            this.btnGenerateReport.BackColor = Color.LightBlue;
            
            // Nút xuất Excel
            this.btnExport = new System.Windows.Forms.Button();
            this.btnExport.Text = "Xuất Excel";
            this.btnExport.Location = new Point(640, 20);
            this.btnExport.Size = new Size(100, 30);
            this.btnExport.BackColor = Color.LightGreen;
            
            // Nút in
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnPrint.Text = "In Báo Cáo";
            this.btnPrint.Location = new Point(760, 20);
            this.btnPrint.Size = new Size(100, 30);
            this.btnPrint.BackColor = Color.LightYellow;
            
            // Nút đóng
            this.btnClose = new System.Windows.Forms.Button();
            this.btnClose.Text = "Đóng";
            this.btnClose.Location = new Point(880, 20);
            this.btnClose.Size = new Size(80, 30);
            this.btnClose.BackColor = Color.LightCoral;
            
            // Panel thống kê
            this.panelStats = new System.Windows.Forms.Panel();
            this.panelStats.Size = new Size(1160, 80);
            this.panelStats.Location = new Point(10, 140);
            this.panelStats.BorderStyle = BorderStyle.FixedSingle;
            
            // Các label thống kê
            this.lblTotalRecords = new System.Windows.Forms.Label();
            this.lblTotalRecords.Text = "Tổng số bản ghi: 0";
            this.lblTotalRecords.Location = new Point(20, 20);
            this.lblTotalRecords.Size = new Size(200, 20);
            this.lblTotalRecords.Font = new Font("Arial", 10, FontStyle.Bold);
            
            this.lblTotalRevenue = new System.Windows.Forms.Label();
            this.lblTotalRevenue.Text = "Tổng doanh thu: 0 VNĐ";
            this.lblTotalRevenue.Location = new Point(20, 45);
            this.lblTotalRevenue.Size = new Size(250, 20);
            this.lblTotalRevenue.Font = new Font("Arial", 10, FontStyle.Bold);
            this.lblTotalRevenue.ForeColor = Color.Green;
            
            this.lblTotalGameFee = new System.Windows.Forms.Label();
            this.lblTotalGameFee.Text = "Tổng tiền game: 0 VNĐ";
            this.lblTotalGameFee.Location = new Point(290, 20);
            this.lblTotalGameFee.Size = new Size(200, 20);
            this.lblTotalGameFee.Font = new Font("Arial", 9);
            
            this.lblTotalServiceFee = new System.Windows.Forms.Label();
            this.lblTotalServiceFee.Text = "Tổng tiền dịch vụ: 0 VNĐ";
            this.lblTotalServiceFee.Location = new Point(290, 45);
            this.lblTotalServiceFee.Size = new Size(200, 20);
            this.lblTotalServiceFee.Font = new Font("Arial", 9);
            
            this.lblTotalPlayTime = new System.Windows.Forms.Label();
            this.lblTotalPlayTime.Text = "Tổng thời gian chơi: 0 giờ";
            this.lblTotalPlayTime.Location = new Point(510, 20);
            this.lblTotalPlayTime.Size = new Size(200, 20);
            this.lblTotalPlayTime.Font = new Font("Arial", 9);
            
            this.lblAvgHourlyRate = new System.Windows.Forms.Label();
            this.lblAvgHourlyRate.Text = "Giá giờ trung bình: 0 VNĐ/giờ";
            this.lblAvgHourlyRate.Location = new Point(510, 45);
            this.lblAvgHourlyRate.Size = new Size(250, 20);
            this.lblAvgHourlyRate.Font = new Font("Arial", 9);
            
            // DataGridView cho báo cáo
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.dgvReport.Location = new Point(10, 230);
            this.dgvReport.Size = new Size(1160, 500);
            this.dgvReport.AllowUserToAddRows = false;
            this.dgvReport.AllowUserToDeleteRows = false;
            this.dgvReport.ReadOnly = true;
            this.dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvReport.MultiSelect = false;
            this.dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReport.RowHeadersVisible = false;
            
            // Thêm các control vào panel điều khiển
            this.panelControl.Controls.AddRange(new Control[] {
                this.lblFromDate, this.dtpFromDate,
                this.lblToDate, this.dtpToDate,
                this.lblReportType, this.cboReportType,
                this.lblComputer, this.cboComputer,
                this.btnGenerateReport, this.btnExport, this.btnPrint, this.btnClose
            });
            
            // Thêm các control vào panel thống kê
            this.panelStats.Controls.AddRange(new Control[] {
                this.lblTotalRecords, this.lblTotalRevenue,
                this.lblTotalGameFee, this.lblTotalServiceFee,
                this.lblTotalPlayTime, this.lblAvgHourlyRate
            });
            
            // Thêm các panel và control vào panel chính
            this.panelMain.Controls.AddRange(new Control[] {
                this.panelControl, this.panelStats, this.dgvReport
            });
            
            // Thêm panel chính vào form
            this.Controls.Add(this.panelMain);
            
            // Đăng ký các event
            this.btnGenerateReport.Click += new EventHandler(this.btnGenerateReport_Click);
            this.btnExport.Click += new EventHandler(this.btnExport_Click);
            this.btnPrint.Click += new EventHandler(this.btnPrint_Click);
            this.btnClose.Click += new EventHandler(this.btnClose_Click);
        }

        #endregion

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelControl;
        private System.Windows.Forms.Panel panelStats;
        private System.Windows.Forms.Label lblFromDate;
        private System.Windows.Forms.DateTimePicker dtpFromDate;
        private System.Windows.Forms.Label lblToDate;
        private System.Windows.Forms.DateTimePicker dtpToDate;
        private System.Windows.Forms.Label lblReportType;
        private System.Windows.Forms.ComboBox cboReportType;
        private System.Windows.Forms.Label lblComputer;
        private System.Windows.Forms.ComboBox cboComputer;
        private System.Windows.Forms.Button btnGenerateReport;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.Label lblTotalRecords;
        private System.Windows.Forms.Label lblTotalRevenue;
        private System.Windows.Forms.Label lblTotalGameFee;
        private System.Windows.Forms.Label lblTotalServiceFee;
        private System.Windows.Forms.Label lblTotalPlayTime;
        private System.Windows.Forms.Label lblAvgHourlyRate;
    }
}