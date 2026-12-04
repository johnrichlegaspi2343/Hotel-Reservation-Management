namespace HotelReservation
{
    partial class BillingPayment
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
            panel1 = new Panel();
            lblSelected = new Label();
            btnProcessPayment = new Button();
            cbPaymentMethod = new ComboBox();
            txtPaymentAmount = new TextBox();
            label16 = new Label();
            label15 = new Label();
            lblPaymentInfo = new Label();
            label14 = new Label();
            btnRemoveCharge = new Button();
            btnUseDeposit = new Button();
            txtChargeAmount = new TextBox();
            txtChargeNote = new TextBox();
            cmbChargeType = new ComboBox();
            lstCharges = new ListBox();
            label13 = new Label();
            txtServiceCharges = new TextBox();
            txtAdditionalCharges = new TextBox();
            txtRoomCharges = new TextBox();
            txtNumberOfNights = new TextBox();
            txtRoomRate = new TextBox();
            txtRoom = new TextBox();
            txtGuests = new TextBox();
            txtTotalBill = new TextBox();
            txtRemainingBalance = new TextBox();
            txtAmountPaid = new TextBox();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label3 = new Label();
            label2 = new Label();
            label4 = new Label();
            btnAddCharge = new Button();
            btnClear = new Button();
            btnFindGuest = new Button();
            label5 = new Label();
            label1 = new Label();
            btnAvailability = new Button();
            btnBillingPayment = new Button();
            btnCheckInCheckOut = new Button();
            btnReservationStatus = new Button();
            btnReservation = new Button();
            btnGuests = new Button();
            btnLogout = new Button();
            lblReference = new Label();
            txtReference = new TextBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(txtReference);
            panel1.Controls.Add(lblReference);
            panel1.Controls.Add(lblSelected);
            panel1.Controls.Add(btnProcessPayment);
            panel1.Controls.Add(cbPaymentMethod);
            panel1.Controls.Add(txtPaymentAmount);
            panel1.Controls.Add(label16);
            panel1.Controls.Add(label15);
            panel1.Controls.Add(lblPaymentInfo);
            panel1.Controls.Add(label14);
            panel1.Controls.Add(btnRemoveCharge);
            panel1.Controls.Add(btnUseDeposit);
            panel1.Controls.Add(txtChargeAmount);
            panel1.Controls.Add(txtChargeNote);
            panel1.Controls.Add(cmbChargeType);
            panel1.Controls.Add(lstCharges);
            panel1.Controls.Add(label13);
            panel1.Controls.Add(txtServiceCharges);
            panel1.Controls.Add(txtAdditionalCharges);
            panel1.Controls.Add(txtRoomCharges);
            panel1.Controls.Add(txtNumberOfNights);
            panel1.Controls.Add(txtRoomRate);
            panel1.Controls.Add(txtRoom);
            panel1.Controls.Add(txtGuests);
            panel1.Controls.Add(txtTotalBill);
            panel1.Controls.Add(txtRemainingBalance);
            panel1.Controls.Add(txtAmountPaid);
            panel1.Controls.Add(label12);
            panel1.Controls.Add(label11);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(btnAddCharge);
            panel1.Controls.Add(btnClear);
            panel1.Controls.Add(btnFindGuest);
            panel1.Controls.Add(label5);
            panel1.Location = new Point(467, 136);
            panel1.Name = "panel1";
            panel1.Size = new Size(1319, 800);
            panel1.TabIndex = 9;
            // 
            // lblSelected
            // 
            lblSelected.Location = new Point(251, 24);
            lblSelected.Name = "lblSelected";
            lblSelected.Size = new Size(291, 35);
            lblSelected.TabIndex = 69;
            // 
            // btnProcessPayment
            // 
            btnProcessPayment.BackColor = Color.OliveDrab;
            btnProcessPayment.Font = new Font("Segoe UI", 13.8F);
            btnProcessPayment.ForeColor = SystemColors.ButtonHighlight;
            btnProcessPayment.Location = new Point(758, 603);
            btnProcessPayment.Name = "btnProcessPayment";
            btnProcessPayment.Size = new Size(260, 50);
            btnProcessPayment.TabIndex = 68;
            btnProcessPayment.Text = "Process Payment";
            btnProcessPayment.UseVisualStyleBackColor = false;
            // 
            // cbPaymentMethod
            // 
            cbPaymentMethod.FormattingEnabled = true;
            cbPaymentMethod.Location = new Point(960, 505);
            cbPaymentMethod.Name = "cbPaymentMethod";
            cbPaymentMethod.Size = new Size(301, 28);
            cbPaymentMethod.TabIndex = 67;
            // 
            // txtPaymentAmount
            // 
            txtPaymentAmount.Location = new Point(960, 468);
            txtPaymentAmount.Name = "txtPaymentAmount";
            txtPaymentAmount.Size = new Size(301, 27);
            txtPaymentAmount.TabIndex = 66;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label16.Location = new Point(758, 495);
            label16.Name = "label16";
            label16.Size = new Size(120, 38);
            label16.TabIndex = 65;
            label16.Text = "Method:";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label15.Location = new Point(756, 457);
            label15.Name = "label15";
            label15.Size = new Size(122, 38);
            label15.TabIndex = 64;
            label15.Text = "Amount:";
            // 
            // lblPaymentInfo
            // 
            lblPaymentInfo.Location = new Point(758, 416);
            lblPaymentInfo.Name = "lblPaymentInfo";
            lblPaymentInfo.Size = new Size(503, 25);
            lblPaymentInfo.TabIndex = 63;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.Location = new Point(758, 386);
            label14.Name = "label14";
            label14.Size = new Size(107, 31);
            label14.TabIndex = 62;
            label14.Text = "Payment";
            // 
            // btnRemoveCharge
            // 
            btnRemoveCharge.BackColor = Color.OliveDrab;
            btnRemoveCharge.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRemoveCharge.ForeColor = SystemColors.ButtonHighlight;
            btnRemoveCharge.Location = new Point(1162, 325);
            btnRemoveCharge.Name = "btnRemoveCharge";
            btnRemoveCharge.Size = new Size(130, 44);
            btnRemoveCharge.TabIndex = 61;
            btnRemoveCharge.Text = "Remove";
            btnRemoveCharge.UseVisualStyleBackColor = false;
            // 
            // btnUseDeposit
            // 
            btnUseDeposit.BackColor = Color.OliveDrab;
            btnUseDeposit.Font = new Font("Segoe UI", 13.8F);
            btnUseDeposit.ForeColor = SystemColors.ButtonHighlight;
            btnUseDeposit.Location = new Point(1042, 603);
            btnUseDeposit.Name = "btnUseDeposit";
            btnUseDeposit.Size = new Size(260, 50);
            btnUseDeposit.TabIndex = 60;
            btnUseDeposit.Text = "Use Deposit";
            btnUseDeposit.UseVisualStyleBackColor = false;
            // 
            // txtChargeAmount
            // 
            txtChargeAmount.Location = new Point(1028, 286);
            txtChargeAmount.Name = "txtChargeAmount";
            txtChargeAmount.Size = new Size(120, 27);
            txtChargeAmount.TabIndex = 59;
            // 
            // txtChargeNote
            // 
            txtChargeNote.Location = new Point(758, 334);
            txtChargeNote.Name = "txtChargeNote";
            txtChargeNote.Size = new Size(390, 27);
            txtChargeNote.TabIndex = 58;
            // 
            // cmbChargeType
            // 
            cmbChargeType.FormattingEnabled = true;
            cmbChargeType.Location = new Point(758, 285);
            cmbChargeType.Name = "cmbChargeType";
            cmbChargeType.Size = new Size(260, 28);
            cmbChargeType.TabIndex = 57;
            // 
            // lstCharges
            // 
            lstCharges.FormattingEnabled = true;
            lstCharges.Location = new Point(758, 125);
            lstCharges.Name = "lstCharges";
            lstCharges.Size = new Size(530, 144);
            lstCharges.TabIndex = 56;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.Location = new Point(758, 84);
            label13.Name = "label13";
            label13.Size = new Size(267, 38);
            label13.TabIndex = 55;
            label13.Text = "Additional Charges";
            // 
            // txtServiceCharges
            // 
            txtServiceCharges.Font = new Font("Segoe UI", 16.2F);
            txtServiceCharges.Location = new Point(307, 478);
            txtServiceCharges.Name = "txtServiceCharges";
            txtServiceCharges.Size = new Size(422, 43);
            txtServiceCharges.TabIndex = 54;
            // 
            // txtAdditionalCharges
            // 
            txtAdditionalCharges.Font = new Font("Segoe UI", 16.2F);
            txtAdditionalCharges.Location = new Point(307, 540);
            txtAdditionalCharges.Name = "txtAdditionalCharges";
            txtAdditionalCharges.Size = new Size(422, 43);
            txtAdditionalCharges.TabIndex = 53;
            // 
            // txtRoomCharges
            // 
            txtRoomCharges.Font = new Font("Segoe UI", 16.2F);
            txtRoomCharges.Location = new Point(307, 416);
            txtRoomCharges.Name = "txtRoomCharges";
            txtRoomCharges.Size = new Size(422, 43);
            txtRoomCharges.TabIndex = 52;
            // 
            // txtNumberOfNights
            // 
            txtNumberOfNights.Font = new Font("Segoe UI", 16.2F);
            txtNumberOfNights.Location = new Point(307, 351);
            txtNumberOfNights.Name = "txtNumberOfNights";
            txtNumberOfNights.Size = new Size(422, 43);
            txtNumberOfNights.TabIndex = 51;
            // 
            // txtRoomRate
            // 
            txtRoomRate.Font = new Font("Segoe UI", 16.2F);
            txtRoomRate.Location = new Point(307, 270);
            txtRoomRate.Name = "txtRoomRate";
            txtRoomRate.Size = new Size(422, 43);
            txtRoomRate.TabIndex = 50;
            // 
            // txtRoom
            // 
            txtRoom.Font = new Font("Segoe UI", 16.2F);
            txtRoom.Location = new Point(307, 208);
            txtRoom.Name = "txtRoom";
            txtRoom.Size = new Size(422, 43);
            txtRoom.TabIndex = 49;
            // 
            // txtGuests
            // 
            txtGuests.Font = new Font("Segoe UI", 16.2F);
            txtGuests.Location = new Point(307, 148);
            txtGuests.Name = "txtGuests";
            txtGuests.Size = new Size(422, 43);
            txtGuests.TabIndex = 48;
            // 
            // txtTotalBill
            // 
            txtTotalBill.Font = new Font("Segoe UI", 16.2F);
            txtTotalBill.Location = new Point(307, 603);
            txtTotalBill.Name = "txtTotalBill";
            txtTotalBill.Size = new Size(422, 43);
            txtTotalBill.TabIndex = 47;
            // 
            // txtRemainingBalance
            // 
            txtRemainingBalance.Font = new Font("Segoe UI", 16.2F);
            txtRemainingBalance.Location = new Point(307, 732);
            txtRemainingBalance.Name = "txtRemainingBalance";
            txtRemainingBalance.Size = new Size(422, 43);
            txtRemainingBalance.TabIndex = 46;
            // 
            // txtAmountPaid
            // 
            txtAmountPaid.Font = new Font("Segoe UI", 16.2F);
            txtAmountPaid.Location = new Point(307, 672);
            txtAmountPaid.Name = "txtAmountPaid";
            txtAmountPaid.Size = new Size(422, 43);
            txtAmountPaid.TabIndex = 45;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 16.2F);
            label12.Location = new Point(170, 208);
            label12.Name = "label12";
            label12.Size = new Size(118, 38);
            label12.TabIndex = 36;
            label12.Text = "Room/s:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 16.2F);
            label11.Location = new Point(84, 270);
            label11.Name = "label11";
            label11.Size = new Size(204, 38);
            label11.TabIndex = 35;
            label11.Text = "Rate per Night:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 16.2F);
            label10.Location = new Point(186, 346);
            label10.Name = "label10";
            label10.Size = new Size(104, 38);
            label10.TabIndex = 34;
            label10.Text = "Nights:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 16.2F);
            label9.Location = new Point(90, 412);
            label9.Name = "label9";
            label9.Size = new Size(203, 38);
            label9.TabIndex = 33;
            label9.Text = "Room Charges:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 16.2F);
            label8.Location = new Point(36, 478);
            label8.Name = "label8";
            label8.Size = new Size(263, 38);
            label8.TabIndex = 32;
            label8.Text = "Late Check Out Fee:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 16.2F);
            label7.Location = new Point(41, 543);
            label7.Name = "label7";
            label7.Size = new Size(257, 38);
            label7.TabIndex = 31;
            label7.Text = "Additional Charges:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(158, 606);
            label6.Name = "label6";
            label6.Size = new Size(139, 38);
            label6.TabIndex = 30;
            label6.Text = "Total Bill:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 16.2F);
            label3.Location = new Point(112, 670);
            label3.Name = "label3";
            label3.Size = new Size(182, 38);
            label3.TabIndex = 29;
            label3.Text = "Amount Paid:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(166, 729);
            label2.Name = "label2";
            label2.Size = new Size(126, 38);
            label2.TabIndex = 28;
            label2.Text = "Balance:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 16.2F);
            label4.Location = new Point(193, 148);
            label4.Name = "label4";
            label4.Size = new Size(94, 38);
            label4.TabIndex = 27;
            label4.Text = "Guest:";
            // 
            // btnAddCharge
            // 
            btnAddCharge.BackColor = Color.OliveDrab;
            btnAddCharge.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAddCharge.ForeColor = SystemColors.ButtonHighlight;
            btnAddCharge.Location = new Point(1162, 275);
            btnAddCharge.Name = "btnAddCharge";
            btnAddCharge.Size = new Size(130, 44);
            btnAddCharge.TabIndex = 26;
            btnAddCharge.Text = "Add";
            btnAddCharge.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.OliveDrab;
            btnClear.Font = new Font("Segoe UI", 13.8F);
            btnClear.ForeColor = SystemColors.ButtonHighlight;
            btnClear.Location = new Point(1042, 670);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(260, 50);
            btnClear.TabIndex = 25;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // btnFindGuest
            // 
            btnFindGuest.BackColor = Color.OliveDrab;
            btnFindGuest.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFindGuest.ForeColor = SystemColors.ButtonHighlight;
            btnFindGuest.Location = new Point(36, 13);
            btnFindGuest.Name = "btnFindGuest";
            btnFindGuest.Size = new Size(191, 46);
            btnFindGuest.TabIndex = 14;
            btnFindGuest.Text = "Search Guest";
            btnFindGuest.UseVisualStyleBackColor = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(36, 62);
            label5.Name = "label5";
            label5.Size = new Size(242, 46);
            label5.TabIndex = 10;
            label5.Text = "Billing Details";
            // 
            // label1
            // 
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 30F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(1902, 100);
            label1.TabIndex = 22;
            label1.Text = "Hotel Reservation";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnAvailability
            // 
            btnAvailability.BackColor = Color.OliveDrab;
            btnAvailability.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnAvailability.ForeColor = Color.White;
            btnAvailability.Location = new Point(79, 208);
            btnAvailability.Name = "btnAvailability";
            btnAvailability.Size = new Size(364, 82);
            btnAvailability.TabIndex = 30;
            btnAvailability.Text = "Room Availability";
            btnAvailability.UseVisualStyleBackColor = false;
            // 
            // btnBillingPayment
            // 
            btnBillingPayment.BackColor = Color.DarkOliveGreen;
            btnBillingPayment.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnBillingPayment.ForeColor = Color.White;
            btnBillingPayment.Location = new Point(79, 728);
            btnBillingPayment.Name = "btnBillingPayment";
            btnBillingPayment.Size = new Size(364, 82);
            btnBillingPayment.TabIndex = 29;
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
            btnCheckInCheckOut.TabIndex = 28;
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
            btnReservationStatus.TabIndex = 27;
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
            btnReservation.TabIndex = 26;
            btnReservation.Text = "Reservation";
            btnReservation.UseVisualStyleBackColor = false;
            // 
            // btnGuests
            // 
            btnGuests.BackColor = Color.OliveDrab;
            btnGuests.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnGuests.ForeColor = Color.White;
            btnGuests.Location = new Point(79, 312);
            btnGuests.Name = "btnGuests";
            btnGuests.Size = new Size(364, 82);
            btnGuests.TabIndex = 25;
            btnGuests.Text = "Guest's Information";
            btnGuests.UseVisualStyleBackColor = false;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.White;
            btnLogout.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLogout.ForeColor = Color.OliveDrab;
            btnLogout.Location = new Point(467, 942);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(88, 28);
            btnLogout.TabIndex = 31;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            // 
            // lblReference
            // 
            lblReference.AutoSize = true;
            lblReference.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblReference.Location = new Point(758, 533);
            lblReference.Name = "lblReference";
            lblReference.Size = new Size(200, 38);
            lblReference.TabIndex = 70;
            lblReference.Text = "Cash Received:";
            // 
            // txtReference
            // 
            txtReference.Location = new Point(960, 544);
            txtReference.Name = "txtReference";
            txtReference.Size = new Size(301, 27);
            txtReference.TabIndex = 71;
            // 
            // BillingPayment
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.OliveDrab;
            ClientSize = new Size(1902, 1033);
            Controls.Add(btnLogout);
            Controls.Add(btnAvailability);
            Controls.Add(btnBillingPayment);
            Controls.Add(btnCheckInCheckOut);
            Controls.Add(btnReservationStatus);
            Controls.Add(btnReservation);
            Controls.Add(btnGuests);
            Controls.Add(label1);
            Controls.Add(panel1);
            Name = "BillingPayment";
            Text = "BillingPayment";
            Load += BillingPayment_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Panel panel1;
        private Label label13;
        private Label label5;
      
      
        private Button btnFindGuest;
        private TextBox txtPaymentAmount;
        private Label label16;
        private Label lblPaymentInfo;
        private ComboBox cbPaymentMethod;
        private Button btnAddCharge;
        private Button btnClear;
        private Label label1;
        private Button btnAvailability;
        private Button btnBillingPayment;
        private Button btnCheckInCheckOut;
        private Button btnReservationStatus;
        private Button btnReservation;
        private Button btnGuests;
        private Button btnLogout;
        private Label label12;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label3;
        private Label label2;
        private Label label4;
        private TextBox txtRemainingBalance;
        private TextBox txtAmountPaid;
        private TextBox txtServiceCharges;
        private TextBox txtAdditionalCharges;
        private TextBox txtRoomCharges;
        private TextBox txtNumberOfNights;
        private TextBox txtRoomRate;
        private TextBox txtRoom;
        private TextBox txtGuests;
        private TextBox txtTotalBill;
        private TextBox txtChargeAmount;
        private TextBox txtChargeNote;
        private ComboBox cmbChargeType;
        private ListBox lstCharges;
        private Button btnRemoveCharge;
        private Button btnUseDeposit;
        private Label label14;
        private TextBox textBox2;
  
        private Label label15;
        private Button btnProcessPayment;
        private Label lblSelected;
        private TextBox txtReference;
        private Label lblReference;
    }
    }
     