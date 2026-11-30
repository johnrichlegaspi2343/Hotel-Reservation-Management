namespace HotelReservation
{
    partial class GuestsInformation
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
            btnGuests = new Button();
            btnBillingPayment = new Button();
            btnCheckInCheckOut = new Button();
            btnReservationStatus = new Button();
            btnReservation = new Button();
            panel1 = new Panel();
            txtBoxLastName = new TextBox();
            label14 = new Label();
            txtEmail = new TextBox();
            btnReserveGuest = new Button();
            txtBoxNumber = new TextBox();
            label12 = new Label();
            cmbIdType = new ComboBox();
            label3 = new Label();
            txtIdNumber = new TextBox();
            label2 = new Label();
            btnClear = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            txtBoxEmergencyContactNumber = new TextBox();
            txtBoxEmergencyContact = new TextBox();
            dtpDateOfBirth = new DateTimePicker();
            cmbGender = new ComboBox();
            txtBoxMiddleName = new TextBox();
            txtBoxAddress = new TextBox();
            txtBoxFirstName = new TextBox();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            dgvGuests = new DataGridView();
            panel2 = new Panel();
            lstGuestHistory = new ListBox();
            label13 = new Label();
            btnSearch = new Button();
            txtSearchGuest = new TextBox();
            label1 = new Label();
            btnLogout = new Button();
            btnAvailability = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGuests).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // btnGuests
            // 
            btnGuests.BackColor = Color.DarkOliveGreen;
            btnGuests.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnGuests.ForeColor = Color.White;
            btnGuests.Location = new Point(79, 312);
            btnGuests.Name = "btnGuests";
            btnGuests.Size = new Size(364, 82);
            btnGuests.TabIndex = 3;
            btnGuests.Text = "Guest's Information";
            btnGuests.UseVisualStyleBackColor = false;
            // 
            // btnBillingPayment
            // 
            btnBillingPayment.BackColor = Color.OliveDrab;
            btnBillingPayment.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnBillingPayment.ForeColor = Color.White;
            btnBillingPayment.Location = new Point(79, 728);
            btnBillingPayment.Name = "btnBillingPayment";
            btnBillingPayment.Size = new Size(364, 82);
            btnBillingPayment.TabIndex = 12;
            btnBillingPayment.Text = "Billing / Payment";
            btnBillingPayment.UseVisualStyleBackColor = false;
            // 
            // btnCheckInCheckOut
            // 
            btnCheckInCheckOut.BackColor = Color.OliveDrab;
            btnCheckInCheckOut.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnCheckInCheckOut.ForeColor = Color.White;
            btnCheckInCheckOut.Location = new Point(79, 624);
            btnCheckInCheckOut.Name = "btnCheckInCheckOut";
            btnCheckInCheckOut.Size = new Size(364, 82);
            btnCheckInCheckOut.TabIndex = 11;
            btnCheckInCheckOut.Text = "Check-In / Check-Out";
            btnCheckInCheckOut.UseVisualStyleBackColor = false;
            // 
            // btnReservationStatus
            // 
            btnReservationStatus.BackColor = Color.OliveDrab;
            btnReservationStatus.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnReservationStatus.ForeColor = Color.White;
            btnReservationStatus.Location = new Point(79, 520);
            btnReservationStatus.Name = "btnReservationStatus";
            btnReservationStatus.Size = new Size(364, 82);
            btnReservationStatus.TabIndex = 10;
            btnReservationStatus.Text = "Manage Reservation";
            btnReservationStatus.UseVisualStyleBackColor = false;
            // 
            // btnReservation
            // 
            btnReservation.BackColor = Color.OliveDrab;
            btnReservation.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnReservation.ForeColor = Color.White;
            btnReservation.Location = new Point(79, 416);
            btnReservation.Name = "btnReservation";
            btnReservation.Size = new Size(364, 82);
            btnReservation.TabIndex = 9;
            btnReservation.Text = "Reservation";
            btnReservation.UseVisualStyleBackColor = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(txtBoxLastName);
            panel1.Controls.Add(label14);
            panel1.Controls.Add(txtEmail);
            panel1.Controls.Add(btnReserveGuest);
            panel1.Controls.Add(txtBoxNumber);
            panel1.Controls.Add(label12);
            panel1.Controls.Add(cmbIdType);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtIdNumber);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(btnClear);
            panel1.Controls.Add(btnDelete);
            panel1.Controls.Add(btnUpdate);
            panel1.Controls.Add(btnAdd);
            panel1.Controls.Add(txtBoxEmergencyContactNumber);
            panel1.Controls.Add(txtBoxEmergencyContact);
            panel1.Controls.Add(dtpDateOfBirth);
            panel1.Controls.Add(cmbGender);
            panel1.Controls.Add(txtBoxMiddleName);
            panel1.Controls.Add(txtBoxAddress);
            panel1.Controls.Add(txtBoxFirstName);
            panel1.Controls.Add(label11);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Location = new Point(467, 103);
            panel1.Name = "panel1";
            panel1.Size = new Size(679, 837);
            panel1.TabIndex = 17;
            panel1.Paint += panel1_Paint;
            // 
            // txtBoxLastName
            // 
            txtBoxLastName.Font = new Font("Segoe UI", 16.2F);
            txtBoxLastName.Location = new Point(235, 145);
            txtBoxLastName.Name = "txtBoxLastName";
            txtBoxLastName.Size = new Size(421, 43);
            txtBoxLastName.TabIndex = 30;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 16.2F);
            label14.Location = new Point(12, 145);
            label14.Name = "label14";
            label14.Size = new Size(153, 38);
            label14.TabIndex = 29;
            label14.Text = "Last Name:";
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 16.2F);
            txtEmail.Location = new Point(235, 373);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(422, 43);
            txtEmail.TabIndex = 28;
            // 
            // btnReserveGuest
            // 
            btnReserveGuest.BackColor = Color.OliveDrab;
            btnReserveGuest.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnReserveGuest.ForeColor = Color.White;
            btnReserveGuest.Location = new Point(12, 797);
            btnReserveGuest.Name = "btnReserveGuest";
            btnReserveGuest.Size = new Size(647, 32);
            btnReserveGuest.TabIndex = 27;
            btnReserveGuest.Text = "R e s e r v e    f o r    t h i s     G u e s t";
            btnReserveGuest.UseVisualStyleBackColor = false;
            // 
            // txtBoxNumber
            // 
            txtBoxNumber.Font = new Font("Segoe UI", 16.2F);
            txtBoxNumber.Location = new Point(235, 313);
            txtBoxNumber.Name = "txtBoxNumber";
            txtBoxNumber.Size = new Size(422, 43);
            txtBoxNumber.TabIndex = 26;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 16.2F);
            label12.Location = new Point(12, 373);
            label12.Name = "label12";
            label12.Size = new Size(89, 38);
            label12.TabIndex = 24;
            label12.Text = "Email:";
            // 
            // cmbIdType
            // 
            cmbIdType.Font = new Font("Segoe UI", 16.2F);
            cmbIdType.FormattingEnabled = true;
            cmbIdType.Location = new Point(235, 493);
            cmbIdType.Name = "cmbIdType";
            cmbIdType.Size = new Size(205, 45);
            cmbIdType.TabIndex = 23;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 16.2F);
            label3.Location = new Point(12, 493);
            label3.Name = "label3";
            label3.Size = new Size(177, 38);
            label3.TabIndex = 22;
            label3.Text = "Valid ID Type";
            // 
            // txtIdNumber
            // 
            txtIdNumber.Font = new Font("Segoe UI", 16.2F);
            txtIdNumber.Location = new Point(235, 553);
            txtIdNumber.Name = "txtIdNumber";
            txtIdNumber.Size = new Size(422, 43);
            txtIdNumber.TabIndex = 21;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 16.2F);
            label2.Location = new Point(12, 553);
            label2.Name = "label2";
            label2.Size = new Size(160, 38);
            label2.TabIndex = 20;
            label2.Text = "ID Number:";
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.OliveDrab;
            btnClear.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(423, 730);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(131, 66);
            btnClear.TabIndex = 19;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.OliveDrab;
            btnDelete.Font = new Font("Segoe UI", 16.2F);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(286, 730);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(131, 66);
            btnDelete.TabIndex = 18;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.OliveDrab;
            btnUpdate.Font = new Font("Segoe UI", 16.2F);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(149, 730);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(131, 66);
            btnUpdate.TabIndex = 17;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.OliveDrab;
            btnAdd.Font = new Font("Segoe UI", 16.2F);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(12, 730);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(131, 66);
            btnAdd.TabIndex = 16;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // txtBoxEmergencyContactNumber
            // 
            txtBoxEmergencyContactNumber.Font = new Font("Segoe UI", 16.2F);
            txtBoxEmergencyContactNumber.Location = new Point(397, 673);
            txtBoxEmergencyContactNumber.Name = "txtBoxEmergencyContactNumber";
            txtBoxEmergencyContactNumber.Size = new Size(262, 43);
            txtBoxEmergencyContactNumber.TabIndex = 15;
            // 
            // txtBoxEmergencyContact
            // 
            txtBoxEmergencyContact.Font = new Font("Segoe UI", 16.2F);
            txtBoxEmergencyContact.Location = new Point(395, 613);
            txtBoxEmergencyContact.Name = "txtBoxEmergencyContact";
            txtBoxEmergencyContact.Size = new Size(264, 43);
            txtBoxEmergencyContact.TabIndex = 14;
            // 
            // dtpDateOfBirth
            // 
            dtpDateOfBirth.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpDateOfBirth.Location = new Point(235, 205);
            dtpDateOfBirth.Name = "dtpDateOfBirth";
            dtpDateOfBirth.Size = new Size(423, 34);
            dtpDateOfBirth.TabIndex = 12;
            // 
            // cmbGender
            // 
            cmbGender.Font = new Font("Segoe UI", 16.2F);
            cmbGender.FormattingEnabled = true;
            cmbGender.Location = new Point(235, 253);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(194, 45);
            cmbGender.TabIndex = 11;
            // 
            // txtBoxMiddleName
            // 
            txtBoxMiddleName.Font = new Font("Segoe UI", 16.2F);
            txtBoxMiddleName.Location = new Point(325, 85);
            txtBoxMiddleName.Name = "txtBoxMiddleName";
            txtBoxMiddleName.Size = new Size(331, 43);
            txtBoxMiddleName.TabIndex = 10;
            // 
            // txtBoxAddress
            // 
            txtBoxAddress.Font = new Font("Segoe UI", 16.2F);
            txtBoxAddress.Location = new Point(235, 433);
            txtBoxAddress.Name = "txtBoxAddress";
            txtBoxAddress.Size = new Size(422, 43);
            txtBoxAddress.TabIndex = 9;
            // 
            // txtBoxFirstName
            // 
            txtBoxFirstName.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBoxFirstName.Location = new Point(235, 25);
            txtBoxFirstName.Name = "txtBoxFirstName";
            txtBoxFirstName.Size = new Size(422, 43);
            txtBoxFirstName.TabIndex = 8;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 16.2F);
            label11.Location = new Point(12, 673);
            label11.Name = "label11";
            label11.Size = new Size(357, 38);
            label11.TabIndex = 7;
            label11.Text = "Emergency Phone Number:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 16.2F);
            label10.Location = new Point(12, 613);
            label10.Name = "label10";
            label10.Size = new Size(344, 38);
            label10.TabIndex = 6;
            label10.Text = "Emergency Contact Name:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 16.2F);
            label9.Location = new Point(12, 433);
            label9.Name = "label9";
            label9.Size = new Size(122, 38);
            label9.TabIndex = 5;
            label9.Text = "Address:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 16.2F);
            label8.Location = new Point(12, 253);
            label8.Name = "label8";
            label8.Size = new Size(114, 38);
            label8.TabIndex = 4;
            label8.Text = "Gender:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 16.2F);
            label7.Location = new Point(12, 313);
            label7.Name = "label7";
            label7.Size = new Size(212, 38);
            label7.TabIndex = 3;
            label7.Text = "Phone Number:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 16.2F);
            label6.Location = new Point(12, 205);
            label6.Name = "label6";
            label6.Size = new Size(180, 38);
            label6.TabIndex = 2;
            label6.Text = "Date of Birth:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 16.2F);
            label5.Location = new Point(12, 85);
            label5.Name = "label5";
            label5.Size = new Size(308, 38);
            label5.TabIndex = 1;
            label5.Text = "Middle Name(optional):";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 16.2F);
            label4.Location = new Point(12, 25);
            label4.Name = "label4";
            label4.Size = new Size(157, 38);
            label4.TabIndex = 0;
            label4.Text = "First Name:";
            // 
            // dgvGuests
            // 
            dgvGuests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGuests.Location = new Point(12, 124);
            dgvGuests.Name = "dgvGuests";
            dgvGuests.RowHeadersWidth = 51;
            dgvGuests.Size = new Size(622, 424);
            dgvGuests.TabIndex = 19;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(lstGuestHistory);
            panel2.Controls.Add(label13);
            panel2.Controls.Add(btnSearch);
            panel2.Controls.Add(txtSearchGuest);
            panel2.Controls.Add(dgvGuests);
            panel2.Location = new Point(1152, 103);
            panel2.Name = "panel2";
            panel2.Size = new Size(647, 800);
            panel2.TabIndex = 20;
            // 
            // lstGuestHistory
            // 
            lstGuestHistory.FormattingEnabled = true;
            lstGuestHistory.Location = new Point(12, 595);
            lstGuestHistory.Name = "lstGuestHistory";
            lstGuestHistory.Size = new Size(622, 184);
            lstGuestHistory.TabIndex = 29;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 13F);
            label13.Location = new Point(12, 562);
            label13.Name = "label13";
            label13.Size = new Size(133, 30);
            label13.TabIndex = 28;
            label13.Text = "Stay History:";
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.OliveDrab;
            btnSearch.Font = new Font("Segoe UI", 16.2F);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(478, 25);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(136, 54);
            btnSearch.TabIndex = 21;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // txtSearchGuest
            // 
            txtSearchGuest.Font = new Font("Segoe UI", 16.2F);
            txtSearchGuest.Location = new Point(34, 31);
            txtSearchGuest.Name = "txtSearchGuest";
            txtSearchGuest.Size = new Size(419, 43);
            txtSearchGuest.TabIndex = 20;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 30F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(1902, 100);
            label1.TabIndex = 21;
            label1.Text = "Hotel Reservation";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.White;
            btnLogout.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLogout.ForeColor = Color.OliveDrab;
            btnLogout.Location = new Point(467, 946);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(88, 28);
            btnLogout.TabIndex = 23;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            // 
            // btnAvailability
            // 
            btnAvailability.BackColor = Color.OliveDrab;
            btnAvailability.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnAvailability.ForeColor = Color.White;
            btnAvailability.Location = new Point(79, 208);
            btnAvailability.Name = "btnAvailability";
            btnAvailability.Size = new Size(364, 82);
            btnAvailability.TabIndex = 24;
            btnAvailability.Text = "Room Availability";
            btnAvailability.UseVisualStyleBackColor = false;
            // 
            // GuestsInformation
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.OliveDrab;
            ClientSize = new Size(1902, 1033);
            Controls.Add(btnAvailability);
            Controls.Add(btnLogout);
            Controls.Add(label1);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(btnBillingPayment);
            Controls.Add(btnCheckInCheckOut);
            Controls.Add(btnReservationStatus);
            Controls.Add(btnReservation);
            Controls.Add(btnGuests);
            ForeColor = SystemColors.ActiveCaptionText;
            Name = "GuestsInformation";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGuests).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnGuests;
        private Button btnBillingPayment;
        private Button btnCheckInCheckOut;
        private Button btnReservationStatus;
        private Button btnReservation;
        private Panel panel1;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private ComboBox cmbGender;
        private TextBox txtBoxMiddleName;
        private TextBox txtBoxAddress;
        private TextBox txtBoxFirstName;
        private TextBox txtBoxEmergencyContactNumber;
        private TextBox txtBoxEmergencyContact;
        private DateTimePicker dtpDateOfBirth;
        private Button btnAdd;
        private Button btnClear;
        private Button btnDelete;
        private Button btnUpdate;
        private DataGridView dgvGuests;
        private Panel panel2;
        private Button btnSearch;
        private TextBox txtSearchGuest;
        private Label label1;
        private Button btnLogout;
        private Button btnAvailability;
        private TextBox txtIdNumber;
        private Label label2;
        private TextBox textBox2;
        private Label label12;
        private ComboBox cmbIdType;
        private Label label3;
        private TextBox txtBoxNumber;
        private Button btnReserveGuest;
        private Label label13;
        private ListBox lstGuestHistory;
        private TextBox txtEmail;
        private Label label14;
        private TextBox txtBoxLastName;
    }
}