namespace QuanLyPhongNet
{
    partial class MemberHomeGUI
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
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblMemberInfo = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelContent = new System.Windows.Forms.Panel();
            this.drgvClient = new System.Windows.Forms.DataGridView();
            this.ComputerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ComputerGroup = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Notes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CurrentSession = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelActions = new System.Windows.Forms.Panel();
            this.btnShutdownComputer = new System.Windows.Forms.Button();
            this.btnOpenComputer = new System.Windows.Forms.Button();
            this.btnOrderService = new System.Windows.Forms.Button();
            this.btnTestData = new System.Windows.Forms.Button();
            this.btnToggleData = new System.Windows.Forms.Button();
            this.timerMember = new System.Windows.Forms.Timer(this.components);
            this.panelMain.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.panelContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.drgvClient)).BeginInit();
            this.panelActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.panelMain.Controls.Add(this.panelActions);
            this.panelMain.Controls.Add(this.panelContent);
            this.panelMain.Controls.Add(this.panelHeader);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(900, 600);
            this.panelMain.TabIndex = 0;
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.panelHeader.Controls.Add(this.btnLogout);
            this.panelHeader.Controls.Add(this.lblMemberInfo);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(900, 80);
            this.panelHeader.TabIndex = 0;
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnLogout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(750, 20);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(120, 40);
            this.btnLogout.TabIndex = 2;
            this.btnLogout.Text = " Đăng Xuất";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.BtnLogout_Click);
            // 
            // lblMemberInfo
            // 
            this.lblMemberInfo.AutoSize = true;
            this.lblMemberInfo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMemberInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(197)))), ((int)(((byte)(94)))));
            this.lblMemberInfo.Location = new System.Drawing.Point(30, 45);
            this.lblMemberInfo.Name = "lblMemberInfo";
            this.lblMemberInfo.Size = new System.Drawing.Size(200, 21);
            this.lblMemberInfo.TabIndex = 1;
            this.lblMemberInfo.Text = "Xin chào: Member Name";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(30, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(200, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "CHỌN MÁY TÍNH";
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.panelContent.Controls.Add(this.drgvClient);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 80);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(20);
            this.panelContent.Size = new System.Drawing.Size(900, 440);
            this.panelContent.TabIndex = 1;
            // 
            // drgvClient
            // 
            this.drgvClient.AllowUserToAddRows = false;
            this.drgvClient.AllowUserToDeleteRows = false;
            this.drgvClient.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.drgvClient.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.drgvClient.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.drgvClient.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.drgvClient.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ComputerName,
            this.ComputerGroup,
            this.Status,
            this.Notes,
            this.CurrentSession});
            this.drgvClient.Dock = System.Windows.Forms.DockStyle.Fill;
            this.drgvClient.EnableHeadersVisualStyles = false;
            this.drgvClient.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.drgvClient.Location = new System.Drawing.Point(20, 20);
            this.drgvClient.Name = "drgvClient";
            this.drgvClient.ReadOnly = true;
            this.drgvClient.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.drgvClient.RowHeadersVisible = false;
            this.drgvClient.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.drgvClient.Size = new System.Drawing.Size(860, 400);
            this.drgvClient.TabIndex = 0;
            // 
            // ComputerName
            // 
            this.ComputerName.HeaderText = "Tên Máy Tính";
            this.ComputerName.Name = "ComputerName";
            this.ComputerName.ReadOnly = true;
            this.ComputerName.Width = 150;
            // 
            // ComputerGroup
            // 
            this.ComputerGroup.HeaderText = "Nhóm Máy";
            this.ComputerGroup.Name = "ComputerGroup";
            this.ComputerGroup.ReadOnly = true;
            this.ComputerGroup.Width = 120;
            // 
            // Status
            // 
            this.Status.HeaderText = "Trạng Thái";
            this.Status.Name = "Status";
            this.Status.ReadOnly = true;
            this.Status.Width = 120;
            // 
            // Notes
            // 
            this.Notes.HeaderText = "Ghi Chú";
            this.Notes.Name = "Notes";
            this.Notes.ReadOnly = true;
            this.Notes.Width = 150;
            // 
            // CurrentSession
            // 
            this.CurrentSession.HeaderText = "Phiên Chơi Hiện Tại";
            this.CurrentSession.Name = "CurrentSession";
            this.CurrentSession.ReadOnly = true;
            this.CurrentSession.Width = 200;
            // 
            // panelActions
            // 
            this.panelActions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.panelActions.Controls.Add(this.btnToggleData);
            this.panelActions.Controls.Add(this.btnTestData);
            this.panelActions.Controls.Add(this.btnShutdownComputer);
            this.panelActions.Controls.Add(this.btnOpenComputer);
            this.panelActions.Controls.Add(this.btnOrderService);
            this.panelActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelActions.Location = new System.Drawing.Point(0, 520);
            this.panelActions.Name = "panelActions";
            this.panelActions.Padding = new System.Windows.Forms.Padding(20);
            this.panelActions.Size = new System.Drawing.Size(900, 80);
            this.panelActions.TabIndex = 2;
            // 
            // btnShutdownComputer
            // 
            this.btnShutdownComputer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.btnShutdownComputer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShutdownComputer.FlatAppearance.BorderSize = 0;
            this.btnShutdownComputer.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnShutdownComputer.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.btnShutdownComputer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShutdownComputer.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShutdownComputer.ForeColor = System.Drawing.Color.White;
            this.btnShutdownComputer.Location = new System.Drawing.Point(200, 20);
            this.btnShutdownComputer.Name = "btnShutdownComputer";
            this.btnShutdownComputer.Size = new System.Drawing.Size(150, 40);
            this.btnShutdownComputer.TabIndex = 1;
            this.btnShutdownComputer.Text = "🔴 Tắt Máy";
            this.btnShutdownComputer.UseVisualStyleBackColor = false;
            this.btnShutdownComputer.Click += new System.EventHandler(this.BtnShutdownComputer_Click);
            // 
            // btnOpenComputer
            // 
            this.btnOpenComputer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(197)))), ((int)(((byte)(94)))));
            this.btnOpenComputer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOpenComputer.FlatAppearance.BorderSize = 0;
            this.btnOpenComputer.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.btnOpenComputer.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(197)))), ((int)(((byte)(94)))));
            this.btnOpenComputer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenComputer.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOpenComputer.ForeColor = System.Drawing.Color.White;
            this.btnOpenComputer.Location = new System.Drawing.Point(30, 20);
            this.btnOpenComputer.Name = "btnOpenComputer";
            this.btnOpenComputer.Size = new System.Drawing.Size(150, 40);
            this.btnOpenComputer.TabIndex = 0;
            this.btnOpenComputer.Text = "🟢 Mở Máy";
            this.btnOpenComputer.UseVisualStyleBackColor = false;
            this.btnOpenComputer.Click += new System.EventHandler(this.BtnOpenComputer_Click);
            // 
            // btnTestData
            // 
            this.btnTestData.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(146)))), ((int)(((byte)(60)))));
            this.btnTestData.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTestData.FlatAppearance.BorderSize = 0;
            this.btnTestData.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(88)))), ((int)(((byte)(12)))));
            this.btnTestData.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(146)))), ((int)(((byte)(60)))));
            this.btnTestData.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTestData.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTestData.ForeColor = System.Drawing.Color.White;
            this.btnTestData.Location = new System.Drawing.Point(370, 20);
            this.btnTestData.Name = "btnTestData";
            this.btnTestData.Size = new System.Drawing.Size(150, 40);
            this.btnTestData.TabIndex = 2;
            this.btnTestData.Text = "🍽️ Đặt Dịch Vụ";
            this.btnTestData.UseVisualStyleBackColor = false;
            this.btnTestData.Click += new System.EventHandler(this.BtnTestData_Click);
            // 
            // btnOrderService
            // 
            this.btnOrderService.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(197)))), ((int)(((byte)(94)))));
            this.btnOrderService.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOrderService.FlatAppearance.BorderSize = 0;
            this.btnOrderService.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.btnOrderService.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(197)))), ((int)(((byte)(94)))));
            this.btnOrderService.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOrderService.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOrderService.ForeColor = System.Drawing.Color.White;
            this.btnOrderService.Location = new System.Drawing.Point(200, 20);
            this.btnOrderService.Name = "btnOrderService";
            this.btnOrderService.Size = new System.Drawing.Size(150, 40);
            this.btnOrderService.TabIndex = 4;
            this.btnOrderService.Text = "🍽️ Dịch vụ";
            this.btnOrderService.UseVisualStyleBackColor = false;
            this.btnOrderService.Click += new System.EventHandler(this.BtnOrderService_Click);
            // 
            // btnToggleData
            // 
            this.btnToggleData.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.btnToggleData.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToggleData.FlatAppearance.BorderSize = 0;
            this.btnToggleData.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(56)))), ((int)(((byte)(202)))));
            this.btnToggleData.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(102)))), ((int)(((byte)(241)))));
            this.btnToggleData.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggleData.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnToggleData.ForeColor = System.Drawing.Color.White;
            this.btnToggleData.Location = new System.Drawing.Point(540, 20);
            this.btnToggleData.Name = "btnToggleData";
            this.btnToggleData.Size = new System.Drawing.Size(150, 40);
            this.btnToggleData.TabIndex = 3;
            this.btnToggleData.Text = "🔄 Database";
            this.btnToggleData.UseVisualStyleBackColor = false;
            this.btnToggleData.Click += new System.EventHandler(this.BtnToggleData_Click);
            // 
            // timerMember
            // 
            this.timerMember.Interval = 1000;
            // 
            // MemberHomeGUI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.panelMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "MemberHomeGUI";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Giao diện thành viên";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MemberHomeGUI_FormClosed);
            this.panelMain.ResumeLayout(false);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelContent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.drgvClient)).EndInit();
            this.panelActions.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblMemberInfo;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.DataGridView drgvClient;
        private System.Windows.Forms.DataGridViewTextBoxColumn ComputerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn ComputerGroup;
        private System.Windows.Forms.DataGridViewTextBoxColumn Status;
        private System.Windows.Forms.DataGridViewTextBoxColumn Notes;
        private System.Windows.Forms.DataGridViewTextBoxColumn CurrentSession;
        private System.Windows.Forms.Panel panelActions;
        private System.Windows.Forms.Button btnOpenComputer;
        private System.Windows.Forms.Button btnShutdownComputer;
        private System.Windows.Forms.Button btnOrderService;
        private System.Windows.Forms.Button btnTestData;
        private System.Windows.Forms.Button btnToggleData;
        private System.Windows.Forms.Timer timerMember;
    }
}