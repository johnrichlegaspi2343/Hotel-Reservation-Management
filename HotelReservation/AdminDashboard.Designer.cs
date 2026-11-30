namespace HotelReservation
{
    partial class AdminDashboard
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminDashboard));
            btnRoomsMaintenance = new Button();
            btnGuestRecords = new Button();
            btnReservationRecords = new Button();
            btnBillingRecords = new Button();
            btnLogout = new Button();
            panel1 = new Panel();
            nudCR = new NumericUpDown();
            label2 = new Label();
            clbAmenities = new CheckedListBox();
            txtBedDescription = new TextBox();
            label16 = new Label();
            label15 = new Label();
            label14 = new Label();
            label13 = new Label();
            label12 = new Label();
            nudBeds = new NumericUpDown();
            lblMaintenance = new Label();
            lblOccupied = new Label();
            lblReserved = new Label();
            lblAvailable = new Label();
            lblTotalRooms = new Label();
            dgvRoomTypes = new DataGridView();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            nudMaxGuest = new NumericUpDown();
            lblTitleTypes = new Label();
            label10 = new Label();
            btnClearRoomType = new Button();
            label11 = new Label();
            btnDeleteRoomType = new Button();
            txtRoomTypeName = new TextBox();
            btnUpdateRoomType = new Button();
            txtRoomTypeRate = new TextBox();
            btnAddRoomType = new Button();
            btnRoomTypes = new Button();
            label1 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCR).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudBeds).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvRoomTypes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxGuest).BeginInit();
            SuspendLayout();
            // 
            // btnRoomsMaintenance
            // 
            btnRoomsMaintenance.BackColor = Color.OliveDrab;
            btnRoomsMaintenance.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRoomsMaintenance.ForeColor = Color.White;
            btnRoomsMaintenance.Location = new Point(79, 312);
            btnRoomsMaintenance.Name = "btnRoomsMaintenance";
            btnRoomsMaintenance.Size = new Size(364, 82);
            btnRoomsMaintenance.TabIndex = 3;
            btnRoomsMaintenance.Text = " Rooms Maintenance";
            btnRoomsMaintenance.UseVisualStyleBackColor = false;
            // 
            // btnGuestRecords
            // 
            btnGuestRecords.BackColor = Color.OliveDrab;
            btnGuestRecords.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuestRecords.ForeColor = Color.White;
            btnGuestRecords.Location = new Point(79, 416);
            btnGuestRecords.Name = "btnGuestRecords";
            btnGuestRecords.Size = new Size(364, 82);
            btnGuestRecords.TabIndex = 4;
            btnGuestRecords.Text = "Guest Records";
            btnGuestRecords.UseVisualStyleBackColor = false;
            // 
            // btnReservationRecords
            // 
            btnReservationRecords.BackColor = Color.OliveDrab;
            btnReservationRecords.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReservationRecords.ForeColor = Color.White;
            btnReservationRecords.Location = new Point(79, 520);
            btnReservationRecords.Name = "btnReservationRecords";
            btnReservationRecords.Size = new Size(364, 82);
            btnReservationRecords.TabIndex = 5;
            btnReservationRecords.Text = "Reservation Records";
            btnReservationRecords.UseVisualStyleBackColor = false;
            // 
            // btnBillingRecords
            // 
            btnBillingRecords.BackColor = Color.OliveDrab;
            btnBillingRecords.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBillingRecords.ForeColor = Color.White;
            btnBillingRecords.Location = new Point(79, 624);
            btnBillingRecords.Name = "btnBillingRecords";
            btnBillingRecords.Size = new Size(364, 82);
            btnBillingRecords.TabIndex = 6;
            btnBillingRecords.Text = "Billing Records";
            btnBillingRecords.UseVisualStyleBackColor = false;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.White;
            btnLogout.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.OliveDrab;
            btnLogout.Location = new Point(467, 942);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(88, 28);
            btnLogout.TabIndex = 9;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(nudCR);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(clbAmenities);
            panel1.Controls.Add(txtBedDescription);
            panel1.Controls.Add(label16);
            panel1.Controls.Add(label15);
            panel1.Controls.Add(label14);
            panel1.Controls.Add(label13);
            panel1.Controls.Add(label12);
            panel1.Controls.Add(nudBeds);
            panel1.Controls.Add(lblMaintenance);
            panel1.Controls.Add(lblOccupied);
            panel1.Controls.Add(lblReserved);
            panel1.Controls.Add(lblAvailable);
            panel1.Controls.Add(lblTotalRooms);
            panel1.Controls.Add(dgvRoomTypes);
            panel1.Controls.Add(nudMaxGuest);
            panel1.Controls.Add(lblTitleTypes);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(btnClearRoomType);
            panel1.Controls.Add(label11);
            panel1.Controls.Add(btnDeleteRoomType);
            panel1.Controls.Add(txtRoomTypeName);
            panel1.Controls.Add(btnUpdateRoomType);
            panel1.Controls.Add(txtRoomTypeRate);
            panel1.Controls.Add(btnAddRoomType);
            panel1.Location = new Point(467, 136);
            panel1.Name = "panel1";
            panel1.Size = new Size(1319, 800);
            panel1.TabIndex = 10;
            // 
            // nudCR
            // 
            nudCR.Location = new Point(730, 720);
            nudCR.Name = "nudCR";
            nudCR.Size = new Size(80, 27);
            nudCR.TabIndex = 56;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(616, 720);
            label2.Name = "label2";
            label2.Size = new Size(94, 25);
            label2.TabIndex = 55;
            label2.Text = "No. of CR:";
            // 
            // clbAmenities
            // 
            clbAmenities.CheckOnClick = true;
            clbAmenities.FormattingEnabled = true;
            clbAmenities.Location = new Point(600, 505);
            clbAmenities.Name = "clbAmenities";
            clbAmenities.Size = new Size(330, 180);
            clbAmenities.TabIndex = 54;
            // 
            // txtBedDescription
            // 
            txtBedDescription.Location = new Point(250, 635);
            txtBedDescription.Name = "txtBedDescription";
            txtBedDescription.Size = new Size(300, 27);
            txtBedDescription.TabIndex = 53;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.BackColor = Color.Transparent;
            label16.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            label16.ForeColor = Color.Black;
            label16.Location = new Point(30, 692);
            label16.Name = "label16";
            label16.Size = new Size(113, 25);
            label16.TabIndex = 52;
            label16.Text = "Max Guests:";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.BackColor = Color.Transparent;
            label15.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            label15.ForeColor = Color.Black;
            label15.Location = new Point(30, 637);
            label15.Name = "label15";
            label15.Size = new Size(149, 25);
            label15.TabIndex = 51;
            label15.Text = "Bed Description:";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.BackColor = Color.Transparent;
            label14.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            label14.ForeColor = Color.Black;
            label14.Location = new Point(30, 582);
            label14.Name = "label14";
            label14.Size = new Size(112, 25);
            label14.TabIndex = 50;
            label14.Text = "No. of Beds:";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.BackColor = Color.Transparent;
            label13.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            label13.ForeColor = Color.Black;
            label13.Location = new Point(30, 527);
            label13.Name = "label13";
            label13.Size = new Size(138, 25);
            label13.TabIndex = 49;
            label13.Text = "Rate per Night:";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.BackColor = Color.Transparent;
            label12.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            label12.ForeColor = Color.Black;
            label12.Location = new Point(30, 472);
            label12.Name = "label12";
            label12.Size = new Size(65, 25);
            label12.TabIndex = 48;
            label12.Text = "Name:";
            // 
            // nudBeds
            // 
            nudBeds.Location = new Point(250, 580);
            nudBeds.Name = "nudBeds";
            nudBeds.Size = new Size(100, 27);
            nudBeds.TabIndex = 47;
            // 
            // lblMaintenance
            // 
            lblMaintenance.AutoSize = true;
            lblMaintenance.BackColor = Color.Transparent;
            lblMaintenance.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMaintenance.ForeColor = Color.Black;
            lblMaintenance.Location = new Point(920, 80);
            lblMaintenance.Name = "lblMaintenance";
            lblMaintenance.Size = new Size(127, 23);
            lblMaintenance.TabIndex = 46;
            lblMaintenance.Text = "Maintenance: 0";
            // 
            // lblOccupied
            // 
            lblOccupied.AutoSize = true;
            lblOccupied.BackColor = Color.Transparent;
            lblOccupied.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblOccupied.ForeColor = Color.Black;
            lblOccupied.Location = new Point(700, 80);
            lblOccupied.Name = "lblOccupied";
            lblOccupied.Size = new Size(100, 23);
            lblOccupied.TabIndex = 45;
            lblOccupied.Text = "Occupied: 0";
            // 
            // lblReserved
            // 
            lblReserved.AutoSize = true;
            lblReserved.BackColor = Color.Transparent;
            lblReserved.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblReserved.ForeColor = Color.Black;
            lblReserved.Location = new Point(480, 80);
            lblReserved.Name = "lblReserved";
            lblReserved.Size = new Size(96, 23);
            lblReserved.TabIndex = 44;
            lblReserved.Text = "Reserved: 0";
            // 
            // lblAvailable
            // 
            lblAvailable.AutoSize = true;
            lblAvailable.BackColor = Color.Transparent;
            lblAvailable.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAvailable.ForeColor = Color.Black;
            lblAvailable.Location = new Point(260, 80);
            lblAvailable.Name = "lblAvailable";
            lblAvailable.Size = new Size(96, 23);
            lblAvailable.TabIndex = 43;
            lblAvailable.Text = "Available: 0";
            // 
            // lblTotalRooms
            // 
            lblTotalRooms.AutoSize = true;
            lblTotalRooms.BackColor = Color.Transparent;
            lblTotalRooms.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalRooms.ForeColor = Color.Black;
            lblTotalRooms.Location = new Point(30, 80);
            lblTotalRooms.Name = "lblTotalRooms";
            lblTotalRooms.Size = new Size(80, 23);
            lblTotalRooms.TabIndex = 42;
            lblTotalRooms.Text = "Rooms: 0";
            // 
            // dgvRoomTypes
            // 
            dgvRoomTypes.AllowUserToAddRows = false;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvRoomTypes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvRoomTypes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRoomTypes.Columns.AddRange(new DataGridViewColumn[] { Column5, Column6 });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvRoomTypes.DefaultCellStyle = dataGridViewCellStyle2;
            dgvRoomTypes.Location = new Point(30, 120);
            dgvRoomTypes.MultiSelect = false;
            dgvRoomTypes.Name = "dgvRoomTypes";
            dgvRoomTypes.ReadOnly = true;
            dgvRoomTypes.RowHeadersWidth = 51;
            dgvRoomTypes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRoomTypes.Size = new Size(1246, 330);
            dgvRoomTypes.TabIndex = 0;
            // 
            // Column5
            // 
            Column5.HeaderText = "Room Type Name";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            Column5.ReadOnly = true;
            Column5.Width = 125;
            // 
            // Column6
            // 
            Column6.HeaderText = "Rate per Night";
            Column6.MinimumWidth = 6;
            Column6.Name = "Column6";
            Column6.ReadOnly = true;
            Column6.Width = 125;
            // 
            // nudMaxGuest
            // 
            nudMaxGuest.Location = new Point(250, 690);
            nudMaxGuest.Name = "nudMaxGuest";
            nudMaxGuest.Size = new Size(100, 27);
            nudMaxGuest.TabIndex = 39;
            // 
            // lblTitleTypes
            // 
            lblTitleTypes.AutoSize = true;
            lblTitleTypes.BackColor = Color.Transparent;
            lblTitleTypes.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitleTypes.ForeColor = Color.Black;
            lblTitleTypes.Location = new Point(30, 20);
            lblTitleTypes.Name = "lblTitleTypes";
            lblTitleTypes.Size = new Size(284, 54);
            lblTitleTypes.TabIndex = 28;
            lblTitleTypes.Text = "Room Updates";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.Transparent;
            label10.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.Black;
            label10.Location = new Point(82, 421);
            label10.Name = "label10";
            label10.Size = new Size(140, 23);
            label10.TabIndex = 27;
            label10.Text = "Enter Room Type";
            // 
            // btnClearRoomType
            // 
            btnClearRoomType.BackColor = Color.LightGray;
            btnClearRoomType.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClearRoomType.ForeColor = Color.Black;
            btnClearRoomType.Location = new Point(980, 715);
            btnClearRoomType.Name = "btnClearRoomType";
            btnClearRoomType.Size = new Size(280, 55);
            btnClearRoomType.TabIndex = 37;
            btnClearRoomType.Text = "Clear";
            btnClearRoomType.UseVisualStyleBackColor = false;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.Transparent;
            label11.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.Black;
            label11.Location = new Point(278, 421);
            label11.Name = "label11";
            label11.Size = new Size(122, 23);
            label11.TabIndex = 28;
            label11.Text = "Rate per Night";
            // 
            // btnDeleteRoomType
            // 
            btnDeleteRoomType.BackColor = Color.LightGray;
            btnDeleteRoomType.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDeleteRoomType.ForeColor = Color.Black;
            btnDeleteRoomType.Location = new Point(980, 645);
            btnDeleteRoomType.Name = "btnDeleteRoomType";
            btnDeleteRoomType.Size = new Size(280, 55);
            btnDeleteRoomType.TabIndex = 37;
            btnDeleteRoomType.Text = "Delete";
            btnDeleteRoomType.UseVisualStyleBackColor = false;
            btnDeleteRoomType.Click += btnDeleteRoomType_Click;
            // 
            // txtRoomTypeName
            // 
            txtRoomTypeName.Location = new Point(250, 470);
            txtRoomTypeName.Name = "txtRoomTypeName";
            txtRoomTypeName.Size = new Size(300, 27);
            txtRoomTypeName.TabIndex = 33;
            // 
            // btnUpdateRoomType
            // 
            btnUpdateRoomType.BackColor = Color.LightGray;
            btnUpdateRoomType.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUpdateRoomType.ForeColor = Color.Black;
            btnUpdateRoomType.Location = new Point(980, 575);
            btnUpdateRoomType.Name = "btnUpdateRoomType";
            btnUpdateRoomType.Size = new Size(280, 55);
            btnUpdateRoomType.TabIndex = 37;
            btnUpdateRoomType.Text = "Update";
            btnUpdateRoomType.UseVisualStyleBackColor = false;
            // 
            // txtRoomTypeRate
            // 
            txtRoomTypeRate.Location = new Point(250, 525);
            txtRoomTypeRate.Name = "txtRoomTypeRate";
            txtRoomTypeRate.Size = new Size(300, 27);
            txtRoomTypeRate.TabIndex = 33;
            // 
            // btnAddRoomType
            // 
            btnAddRoomType.BackColor = Color.LightGray;
            btnAddRoomType.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAddRoomType.ForeColor = Color.Black;
            btnAddRoomType.Location = new Point(980, 505);
            btnAddRoomType.Name = "btnAddRoomType";
            btnAddRoomType.Size = new Size(280, 55);
            btnAddRoomType.TabIndex = 36;
            btnAddRoomType.Text = "Add";
            btnAddRoomType.UseVisualStyleBackColor = false;
            // 
            // btnRoomTypes
            // 
            btnRoomTypes.BackColor = Color.DarkOliveGreen;
            btnRoomTypes.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRoomTypes.ForeColor = Color.White;
            btnRoomTypes.Location = new Point(79, 208);
            btnRoomTypes.Name = "btnRoomTypes";
            btnRoomTypes.Size = new Size(364, 82);
            btnRoomTypes.TabIndex = 11;
            btnRoomTypes.Text = " Room Updates";
            btnRoomTypes.UseVisualStyleBackColor = false;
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
            // AdminDashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.OliveDrab;
            ClientSize = new Size(1902, 1033);
            Controls.Add(label1);
            Controls.Add(btnRoomTypes);
            Controls.Add(panel1);
            Controls.Add(btnLogout);
            Controls.Add(btnBillingRecords);
            Controls.Add(btnReservationRecords);
            Controls.Add(btnGuestRecords);
            Controls.Add(btnRoomsMaintenance);
            Name = "AdminDashboard";
            Text = resources.GetString("$this.Text");
            Load += AdminDashboard_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCR).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudBeds).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvRoomTypes).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxGuest).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Button btnRoomsMaintenance;
        private Button btnGuestRecords;
        private Button btnReservationRecords;
        private Button btnBillingRecords;
        private Button btnLogout;
        private Panel panel1;
        private DataGridView dgvRoomTypes;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private NumericUpDown nudMaxGuest;
        private Label lblTitleTypes;
        private Label label10;
        private Button btnClearRoomType;
        private Label label11;
        private Button btnDeleteRoomType;
        private TextBox txtRoomTypeName;
        private Button btnUpdateRoomType;
        private TextBox txtRoomTypeRate;
        private Button btnAddRoomType;
        private Label lblMaintenance;
        private Label lblOccupied;
        private Label lblReserved;
        private Label lblAvailable;
        private Label lblTotalRooms;
        private Button btnRoomTypes;
        private Label label15;
        private Label label14;
        private Label label13;
        private Label label12;
        private NumericUpDown nudBeds;
        private TextBox txtBedDescription;
        private Label label16;
        private NumericUpDown nudCR;
        private Label label2;
        private CheckedListBox clbAmenities;
        private Label label1;
    }
}