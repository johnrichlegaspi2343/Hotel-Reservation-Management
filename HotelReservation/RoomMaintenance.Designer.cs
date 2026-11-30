namespace HotelReservation
{
    partial class RoomMaintenance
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
            btnLogout = new Button();
            panel1 = new Panel();
            btnClearRoom = new Button();
            btnDeleteRoom = new Button();
            btnEditRoom = new Button();
            btnAddRoom = new Button();
            grpTypeDetails = new GroupBox();
            lblTypeAmenities = new Label();
            lblTypeMax = new Label();
            lblTypeBeds = new Label();
            lblTypeRate = new Label();
            cmbRoomType = new ComboBox();
            label6 = new Label();
            txtRoomNumber = new TextBox();
            label5 = new Label();
            lblHint = new Label();
            dgvRooms = new DataGridView();
            lblCount = new Label();
            cmbFilterStatus = new ComboBox();
            label4 = new Label();
            cmbFilterType = new ComboBox();
            label3 = new Label();
            txtSearch = new TextBox();
            label2 = new Label();
            lblTitleRooms = new Label();
            btnRoomTypes = new Button();
            btnBillingRecords = new Button();
            btnReservationRecords = new Button();
            btnGuestRecords = new Button();
            btnRoomsMaintenance = new Button();
            label1 = new Label();
            panel1.SuspendLayout();
            grpTypeDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRooms).BeginInit();
            SuspendLayout();
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.White;
            btnLogout.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.OliveDrab;
            btnLogout.Location = new Point(467, 942);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(88, 28);
            btnLogout.TabIndex = 22;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(btnClearRoom);
            panel1.Controls.Add(btnDeleteRoom);
            panel1.Controls.Add(btnEditRoom);
            panel1.Controls.Add(btnAddRoom);
            panel1.Controls.Add(grpTypeDetails);
            panel1.Controls.Add(cmbRoomType);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(txtRoomNumber);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(lblHint);
            panel1.Controls.Add(dgvRooms);
            panel1.Controls.Add(lblCount);
            panel1.Controls.Add(cmbFilterStatus);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(cmbFilterType);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtSearch);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(lblTitleRooms);
            panel1.Location = new Point(467, 136);
            panel1.Name = "panel1";
            panel1.Size = new Size(1319, 800);
            panel1.TabIndex = 24;
            // 
            // btnClearRoom
            // 
            btnClearRoom.BackColor = Color.OliveDrab;
            btnClearRoom.ForeColor = Color.White;
            btnClearRoom.Location = new Point(1000, 744);
            btnClearRoom.Name = "btnClearRoom";
            btnClearRoom.Size = new Size(276, 48);
            btnClearRoom.TabIndex = 19;
            btnClearRoom.Text = "Clear";
            btnClearRoom.UseVisualStyleBackColor = false;
            // 
            // btnDeleteRoom
            // 
            btnDeleteRoom.BackColor = Color.OliveDrab;
            btnDeleteRoom.ForeColor = Color.White;
            btnDeleteRoom.Location = new Point(1000, 686);
            btnDeleteRoom.Name = "btnDeleteRoom";
            btnDeleteRoom.Size = new Size(276, 48);
            btnDeleteRoom.TabIndex = 18;
            btnDeleteRoom.Text = "Delete";
            btnDeleteRoom.UseVisualStyleBackColor = false;
            // 
            // btnEditRoom
            // 
            btnEditRoom.BackColor = Color.OliveDrab;
            btnEditRoom.ForeColor = Color.White;
            btnEditRoom.Location = new Point(1000, 628);
            btnEditRoom.Name = "btnEditRoom";
            btnEditRoom.Size = new Size(276, 48);
            btnEditRoom.TabIndex = 17;
            btnEditRoom.Text = "Edit";
            btnEditRoom.UseVisualStyleBackColor = false;
            // 
            // btnAddRoom
            // 
            btnAddRoom.BackColor = Color.OliveDrab;
            btnAddRoom.ForeColor = Color.White;
            btnAddRoom.Location = new Point(1000, 570);
            btnAddRoom.Name = "btnAddRoom";
            btnAddRoom.Size = new Size(276, 48);
            btnAddRoom.TabIndex = 16;
            btnAddRoom.Text = "Add";
            btnAddRoom.UseVisualStyleBackColor = false;
            // 
            // grpTypeDetails
            // 
            grpTypeDetails.Controls.Add(lblTypeAmenities);
            grpTypeDetails.Controls.Add(lblTypeMax);
            grpTypeDetails.Controls.Add(lblTypeBeds);
            grpTypeDetails.Controls.Add(lblTypeRate);
            grpTypeDetails.Location = new Point(520, 575);
            grpTypeDetails.Name = "grpTypeDetails";
            grpTypeDetails.Size = new Size(450, 210);
            grpTypeDetails.TabIndex = 14;
            grpTypeDetails.TabStop = false;
            grpTypeDetails.Text = "Room Type Details";
            // 
            // lblTypeAmenities
            // 
            lblTypeAmenities.AutoSize = true;
            lblTypeAmenities.Location = new Point(15, 140);
            lblTypeAmenities.Name = "lblTypeAmenities";
            lblTypeAmenities.Size = new Size(88, 20);
            lblTypeAmenities.TabIndex = 18;
            lblTypeAmenities.Text = "Amenities: -";
            // 
            // lblTypeMax
            // 
            lblTypeMax.AutoSize = true;
            lblTypeMax.Location = new Point(15, 105);
            lblTypeMax.Name = "lblTypeMax";
            lblTypeMax.Size = new Size(97, 20);
            lblTypeMax.TabIndex = 17;
            lblTypeMax.Text = "Max Guests: -";
            // 
            // lblTypeBeds
            // 
            lblTypeBeds.AutoSize = true;
            lblTypeBeds.Location = new Point(15, 70);
            lblTypeBeds.Name = "lblTypeBeds";
            lblTypeBeds.Size = new Size(54, 20);
            lblTypeBeds.TabIndex = 16;
            lblTypeBeds.Text = "Beds: -";
            // 
            // lblTypeRate
            // 
            lblTypeRate.AutoSize = true;
            lblTypeRate.Location = new Point(15, 35);
            lblTypeRate.Name = "lblTypeRate";
            lblTypeRate.Size = new Size(52, 20);
            lblTypeRate.TabIndex = 15;
            lblTypeRate.Text = "Rate: -";
            // 
            // cmbRoomType
            // 
            cmbRoomType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRoomType.FormattingEnabled = true;
            cmbRoomType.Location = new Point(220, 640);
            cmbRoomType.Name = "cmbRoomType";
            cmbRoomType.Size = new Size(250, 28);
            cmbRoomType.TabIndex = 13;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(30, 645);
            label6.Name = "label6";
            label6.Size = new Size(87, 20);
            label6.TabIndex = 12;
            label6.Text = "Room Type:";
            // 
            // txtRoomNumber
            // 
            txtRoomNumber.Location = new Point(220, 585);
            txtRoomNumber.Name = "txtRoomNumber";
            txtRoomNumber.Size = new Size(200, 27);
            txtRoomNumber.TabIndex = 11;
            txtRoomNumber.Text = "MaxLength 3";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(30, 590);
            label5.Name = "label5";
            label5.Size = new Size(110, 20);
            label5.TabIndex = 10;
            label5.Text = "Room Number:";
            // 
            // lblHint
            // 
            lblHint.AutoSize = true;
            lblHint.Location = new Point(30, 545);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(392, 20);
            lblHint.TabIndex = 9;
            lblHint.Text = "Right-click a room to set Available or Under Maintenance.";
            // 
            // dgvRooms
            // 
            dgvRooms.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRooms.Location = new Point(30, 130);
            dgvRooms.Name = "dgvRooms";
            dgvRooms.RowHeadersWidth = 51;
            dgvRooms.Size = new Size(1246, 400);
            dgvRooms.TabIndex = 8;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Location = new Point(1030, 85);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(130, 20);
            lblCount.TabIndex = 7;
            lblCount.Text = "Showing 0 room/s";
            // 
            // cmbFilterStatus
            // 
            cmbFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterStatus.FormattingEnabled = true;
            cmbFilterStatus.Location = new Point(800, 80);
            cmbFilterStatus.Name = "cmbFilterStatus";
            cmbFilterStatus.Size = new Size(200, 28);
            cmbFilterStatus.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(710, 85);
            label4.Name = "label4";
            label4.Size = new Size(52, 20);
            label4.TabIndex = 5;
            label4.Text = "Status:";
            // 
            // cmbFilterType
            // 
            cmbFilterType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterType.FormattingEnabled = true;
            cmbFilterType.Location = new Point(480, 80);
            cmbFilterType.Name = "cmbFilterType";
            cmbFilterType.Size = new Size(200, 28);
            cmbFilterType.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(410, 85);
            label3.Name = "label3";
            label3.Size = new Size(43, 20);
            label3.TabIndex = 3;
            label3.Text = "Type:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(130, 80);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(250, 27);
            txtSearch.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 85);
            label2.Name = "label2";
            label2.Size = new Size(56, 20);
            label2.TabIndex = 1;
            label2.Text = "Search:";
            // 
            // lblTitleRooms
            // 
            lblTitleRooms.AutoSize = true;
            lblTitleRooms.Location = new Point(30, 20);
            lblTitleRooms.Name = "lblTitleRooms";
            lblTitleRooms.Size = new Size(55, 20);
            lblTitleRooms.TabIndex = 0;
            lblTitleRooms.Text = "Rooms";
            // 
            // btnRoomTypes
            // 
            btnRoomTypes.BackColor = Color.OliveDrab;
            btnRoomTypes.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRoomTypes.ForeColor = Color.White;
            btnRoomTypes.Location = new Point(79, 208);
            btnRoomTypes.Name = "btnRoomTypes";
            btnRoomTypes.Size = new Size(364, 82);
            btnRoomTypes.TabIndex = 29;
            btnRoomTypes.Text = " Room Updates";
            btnRoomTypes.UseVisualStyleBackColor = false;
            // 
            // btnBillingRecords
            // 
            btnBillingRecords.BackColor = Color.OliveDrab;
            btnBillingRecords.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBillingRecords.ForeColor = Color.White;
            btnBillingRecords.Location = new Point(79, 624);
            btnBillingRecords.Name = "btnBillingRecords";
            btnBillingRecords.Size = new Size(364, 82);
            btnBillingRecords.TabIndex = 28;
            btnBillingRecords.Text = "Billing Records";
            btnBillingRecords.UseVisualStyleBackColor = false;
            // 
            // btnReservationRecords
            // 
            btnReservationRecords.BackColor = Color.OliveDrab;
            btnReservationRecords.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReservationRecords.ForeColor = Color.White;
            btnReservationRecords.Location = new Point(79, 520);
            btnReservationRecords.Name = "btnReservationRecords";
            btnReservationRecords.Size = new Size(364, 82);
            btnReservationRecords.TabIndex = 27;
            btnReservationRecords.Text = "Reservation Records";
            btnReservationRecords.UseVisualStyleBackColor = false;
            // 
            // btnGuestRecords
            // 
            btnGuestRecords.BackColor = Color.OliveDrab;
            btnGuestRecords.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuestRecords.ForeColor = Color.White;
            btnGuestRecords.Location = new Point(79, 416);
            btnGuestRecords.Name = "btnGuestRecords";
            btnGuestRecords.Size = new Size(364, 82);
            btnGuestRecords.TabIndex = 26;
            btnGuestRecords.Text = "Guest Records";
            btnGuestRecords.UseVisualStyleBackColor = false;
            // 
            // btnRoomsMaintenance
            // 
            btnRoomsMaintenance.BackColor = Color.DarkOliveGreen;
            btnRoomsMaintenance.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRoomsMaintenance.ForeColor = Color.White;
            btnRoomsMaintenance.Location = new Point(79, 312);
            btnRoomsMaintenance.Name = "btnRoomsMaintenance";
            btnRoomsMaintenance.Size = new Size(364, 82);
            btnRoomsMaintenance.TabIndex = 25;
            btnRoomsMaintenance.Text = " Rooms Maintenance";
            btnRoomsMaintenance.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 30F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(1902, 100);
            label1.TabIndex = 32;
            label1.Text = "Hotel Reservation";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // RoomMaintenance
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.OliveDrab;
            ClientSize = new Size(1902, 1033);
            Controls.Add(label1);
            Controls.Add(btnRoomTypes);
            Controls.Add(btnBillingRecords);
            Controls.Add(btnReservationRecords);
            Controls.Add(btnGuestRecords);
            Controls.Add(btnRoomsMaintenance);
            Controls.Add(panel1);
            Controls.Add(btnLogout);
            Name = "RoomMaintenance";
            Text = "RoomMaintenance";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            grpTypeDetails.ResumeLayout(false);
            grpTypeDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRooms).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Button btnLogout;
        private Panel panel1;
        private ComboBox cmbFilterType;
        private Label label3;
        private TextBox txtSearch;
        private Label label2;
        private Label lblTitleRooms;
        private Label label6;
        private TextBox txtRoomNumber;
        private Label label5;
        private Label lblHint;
        private DataGridView dgvRooms;
        private Label lblCount;
        private ComboBox cmbFilterStatus;
        private Label label4;
        private Label lblTypeRate;
        private GroupBox grpTypeDetails;
        private ComboBox cmbRoomType;
        private Button btnClearRoom;
        private Button btnDeleteRoom;
        private Button btnEditRoom;
        private Button btnAddRoom;
        private Label lblTypeMax;
        private Label lblTypeBeds;
        private Label lblTypeAmenities;
        private Button btnRoomTypes;
        private Button btnBillingRecords;
        private Button btnReservationRecords;
        private Button btnGuestRecords;
        private Button btnRoomsMaintenance;
        private Label label1;
    }
}