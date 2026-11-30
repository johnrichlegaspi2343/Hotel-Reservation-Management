namespace HotelReservation
{
    partial class GuestRecords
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
            panel1 = new Panel();
            label6 = new Label();
            dgvGuests = new DataGridView();
            btnSearch = new Button();
            txtSearchGuest = new TextBox();
            label5 = new Label();
            label4 = new Label();
            btnLogout = new Button();
            btnRoomTypes = new Button();
            btnBillingRecords = new Button();
            btnReservationRecords = new Button();
            btnGuestRecords = new Button();
            btnRoomsMaintenance = new Button();
            label1 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGuests).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(label6);
            panel1.Controls.Add(dgvGuests);
            panel1.Controls.Add(btnSearch);
            panel1.Controls.Add(txtSearchGuest);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Location = new Point(467, 136);
            panel1.Name = "panel1";
            panel1.Size = new Size(1319, 800);
            panel1.TabIndex = 26;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(30, 109);
            label6.Name = "label6";
            label6.Size = new Size(85, 23);
            label6.TabIndex = 18;
            label6.Text = "All Guests";
            // 
            // dgvGuests
            // 
            dgvGuests.AllowUserToAddRows = false;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvGuests.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvGuests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvGuests.DefaultCellStyle = dataGridViewCellStyle2;
            dgvGuests.Location = new Point(30, 135);
            dgvGuests.MultiSelect = false;
            dgvGuests.Name = "dgvGuests";
            dgvGuests.ReadOnly = true;
            dgvGuests.RowHeadersWidth = 51;
            dgvGuests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGuests.Size = new Size(1259, 635);
            dgvGuests.TabIndex = 17;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.OliveDrab;
            btnSearch.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(550, 76);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(150, 42);
            btnSearch.TabIndex = 16;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // txtSearchGuest
            // 
            txtSearchGuest.BackColor = Color.White;
            txtSearchGuest.Location = new Point(144, 84);
            txtSearchGuest.Name = "txtSearchGuest";
            txtSearchGuest.Size = new Size(400, 27);
            txtSearchGuest.TabIndex = 2;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(30, 85);
            label5.Name = "label5";
            label5.Size = new Size(114, 23);
            label5.TabIndex = 1;
            label5.Text = "Search Guest:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(30, 20);
            label4.Name = "label4";
            label4.Size = new Size(162, 31);
            label4.TabIndex = 20;
            label4.Text = "Guest Records";
            label4.Click += label4_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.White;
            btnLogout.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.OliveDrab;
            btnLogout.Location = new Point(467, 942);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(88, 28);
            btnLogout.TabIndex = 28;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            // 
            // btnRoomTypes
            // 
            btnRoomTypes.BackColor = Color.OliveDrab;
            btnRoomTypes.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRoomTypes.ForeColor = Color.White;
            btnRoomTypes.Location = new Point(79, 208);
            btnRoomTypes.Name = "btnRoomTypes";
            btnRoomTypes.Size = new Size(364, 82);
            btnRoomTypes.TabIndex = 34;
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
            btnBillingRecords.TabIndex = 33;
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
            btnReservationRecords.TabIndex = 32;
            btnReservationRecords.Text = "Reservation Records";
            btnReservationRecords.UseVisualStyleBackColor = false;
            // 
            // btnGuestRecords
            // 
            btnGuestRecords.BackColor = Color.DarkOliveGreen;
            btnGuestRecords.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuestRecords.ForeColor = Color.White;
            btnGuestRecords.Location = new Point(79, 416);
            btnGuestRecords.Name = "btnGuestRecords";
            btnGuestRecords.Size = new Size(364, 82);
            btnGuestRecords.TabIndex = 31;
            btnGuestRecords.Text = "Guest Records";
            btnGuestRecords.UseVisualStyleBackColor = false;
            // 
            // btnRoomsMaintenance
            // 
            btnRoomsMaintenance.BackColor = Color.OliveDrab;
            btnRoomsMaintenance.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRoomsMaintenance.ForeColor = Color.White;
            btnRoomsMaintenance.Location = new Point(79, 312);
            btnRoomsMaintenance.Name = "btnRoomsMaintenance";
            btnRoomsMaintenance.Size = new Size(364, 82);
            btnRoomsMaintenance.TabIndex = 30;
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
            label1.TabIndex = 35;
            label1.Text = "Hotel Reservation";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // GuestRecords
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.OliveDrab;
            ClientSize = new Size(1902, 1033);
            Controls.Add(label1);
            Controls.Add(btnRoomTypes);
            Controls.Add(btnBillingRecords);
            Controls.Add(panel1);
            Controls.Add(btnReservationRecords);
            Controls.Add(btnGuestRecords);
            Controls.Add(btnRoomsMaintenance);
            Controls.Add(btnLogout);
            Name = "GuestRecords";
            Text = "GuestRecords";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGuests).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label6;
        private DataGridView dgvGuests;
        private Button btnSearch;
        private TextBox txtSearchGuest;
        private Label label5;
        private Button btnLogout;
        private Label label4;
        private Button btnRoomTypes;
        private Button btnBillingRecords;
        private Button btnReservationRecords;
        private Button btnGuestRecords;
        private Button btnRoomsMaintenance;
        private Label label1;
    }
}